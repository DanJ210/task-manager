import { defineStore } from 'pinia'
import axios from 'axios'

export const useTasksStore = defineStore('tasks', {
  state: () => ({
    items: [],
    loading: false,
    error: null,
    filters: {
      status: '',
      q: '',
      dueFrom: '',
      dueTo: '',
      priority: ''
    }
  }),
  actions: {
    async load() {
      this.loading = true
      this.error = null
      try {
        const params = {}
        const { status, q, dueFrom, dueTo, priority } = this.filters
        if (status) params.status = status
        if (q) params.q = q
        if (dueFrom) params.dueFrom = dueFrom
        if (dueTo) params.dueTo = dueTo
        if (priority) params.priority = priority
        const { data } = await axios.get('/api/tasks/', { params })
        this.items = data

        console.log('loaded tasks', data)
      } catch (e) {
        this.error = e?.response?.data?.error || e.message
      } finally {
        this.loading = false
        console.log('finished loading tasks')
      }
    },
    async add(payload) {
      this.loading = true
      this.error = null
      try {
        const { data } = await axios.post('/api/tasks/', payload)
        this.items.unshift(data)
      } catch (e) {
        this.error = e?.response?.data?.error || e.message
      } finally {
        this.loading = false
      }
    },
    async update(id, payload) {
      this.loading = true
      this.error = null

      console.log('updating task', id, payload)
      try {
        const { data } = await axios.put(`/api/tasks/${id}`, payload)
        const idx = this.items.findIndex(x => x.id === id)
        if (idx !== -1) this.items[idx] = data
      } catch (e) {
        this.error = e?.response?.data?.error || e.message
      } finally {
        this.loading = false
      }
    },
    async remove(id) {
      this.loading = true
      this.error = null
      try {
        await axios.delete(`/api/tasks/${id}`)
        this.items = this.items.filter(x => x.id !== id)
      } catch (e) {
        this.error = e?.response?.data?.error || e.message
      } finally {
        this.loading = false
      }
    }
  }
})

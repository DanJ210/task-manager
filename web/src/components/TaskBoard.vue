<script setup>
import { ref, onMounted } from 'vue'
import { useTasksStore } from '../store/tasks'

const store = useTasksStore()
const form = ref({ title: '', description: '', dueDate: '', priority: 'Medium' })

function submit() {
  const payload = {
    title: form.value.title,
    description: form.value.description || null,
    dueDate: form.value.dueDate || null,
    priority: form.value.priority || 'Medium'
  }
  store.add(payload)
  form.value = { title: '', description: '', dueDate: '', priority: 'Medium' }
}

function applyFilters() {
  store.load()
}

onMounted(() => {
  store.load()
})
</script>

<template>
  <div class="board app">
    <h1>Task Manager</h1>

    <section class="controls">
      <div class="filters">
        <input v-model="store.filters.q" placeholder="Search tasks" />
        <select v-model="store.filters.status">
          <option value="">All Status</option>
          <option value="todo">Todo</option>
          <option value="inprogress">InProgress</option>
          <option value="done">Done</option>
        </select>
        <select v-model="store.filters.priority">
          <option value="">All Priority</option>
          <option value="low">Low</option>
          <option value="medium">Medium</option>
          <option value="high">High</option>
        </select>
        <input type="date" v-model="store.filters.dueFrom" />
        <input type="date" v-model="store.filters.dueTo" />
        <button @click="applyFilters">Apply Filters</button>
      </div>

      <div class="add-form">
        <input v-model="form.title" placeholder="Task title" />
        <input v-model="form.description" placeholder="Description (optional)" />
        <input type="date" v-model="form.dueDate" />
        <select v-model="form.priority">
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
        </select>
        <button @click="submit">Add Task</button>
      </div>
    </section>

    <section class="list">
      <p v-if="store.loading">Loading...</p>
      <p v-if="store.error" class="error">{{ store.error }}</p>
      <div v-if="!store.loading && !store.error">
        <div v-if="store.items.length === 0">No tasks found.</div>
        <ul>
          <li v-for="t in store.items" :key="t.id" class="card">
            <div class="title">{{ t.title }}</div>
            <div class="meta">
              <span>Priority: {{ t.priority }}</span>
              <span>Status: {{ t.status }}</span>
              <span v-if="t.dueDate">Due: {{ t.dueDate }}</span>
            </div>
            <div class="actions">
              <select v-model="t.status" @change="store.update(t.id, { status: t.status })">
                <option>Todo</option>
                <option>InProgress</option>
                <option>Done</option>
              </select>
              <button @click="store.remove(t.id)">Delete</button>
            </div>
          </li>
        </ul>
      </div>
    </section>
  </div>
</template>

<style scoped>
.controls { display: grid; gap: 1rem; margin-bottom: 1.5rem; }
.filters, .add-form { display: flex; gap: .5rem; flex-wrap: wrap; }
.list ul { list-style: none; padding: 0; }
.card { border: 1px solid #e5e5e5; border-radius: 8px; padding: .75rem; margin-bottom: .5rem; }
.title { font-weight: 600; margin-bottom: .25rem; }
.meta { display: flex; gap: 1rem; font-size: .9rem; color: #666; }
.actions { display: flex; gap: .5rem; margin-top: .5rem; }
.error { color: #c00; }
</style>

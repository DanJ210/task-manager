using System.Collections.Concurrent;
using TaskManager.Api.Models;
using TaskStatus = TaskManager.Api.Models.TaskStatus;

namespace TaskManager.Api.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public InMemoryTaskRepository()
    {
        // Seed with a few items
        Add(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Draft project plan",
            Priority = "High",
            Status = TaskStatus.InProgress,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        Add(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Review PR #12",
            Priority = "Medium",
            Status = TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
    }

    public IEnumerable<TaskItem> Filter(string? status, string? q, DateOnly? dueFrom, DateOnly? dueTo, string? priority)
    {
        var items = _tasks.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var s = status.Trim().ToLowerInvariant();
            items = items.Where(t => t.Status.ToString().ToLowerInvariant() == s);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var query = q.Trim().ToLowerInvariant();
            items = items.Where(t => (t.Title + " " + (t.Description ?? "")).ToLowerInvariant().Contains(query));
        }
        if (dueFrom is not null)
        {
            items = items.Where(t => t.DueDate is not null && t.DueDate.Value >= dueFrom.Value);
        }
        if (dueTo is not null)
        {
            items = items.Where(t => t.DueDate is not null && t.DueDate.Value <= dueTo.Value);
        }
        if (!string.IsNullOrWhiteSpace(priority))
        {
            var p = priority.Trim().ToLowerInvariant();
            items = items.Where(t => t.Priority.ToLowerInvariant() == p);
        }
        return items.OrderByDescending(t => t.UpdatedAt);
    }

    public TaskItem? Get(Guid id) => _tasks.TryGetValue(id, out var item) ? item : null;

    public void Add(TaskItem item)
    {
        _tasks[item.Id] = item;
    }

    public void Update(TaskItem item)
    {
        _tasks[item.Id] = item;
    }

    public bool Remove(Guid id)
    {
        return _tasks.TryRemove(id, out _);
    }
}

using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> Filter(string? status, string? q, DateOnly? dueFrom, DateOnly? dueTo, string? priority);
    TaskItem? Get(Guid id);
    void Add(TaskItem item);
    void Update(TaskItem item);
    bool Remove(Guid id);
}

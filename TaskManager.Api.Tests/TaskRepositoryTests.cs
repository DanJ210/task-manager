using TaskManager.Api.Repositories;
using TaskManager.Api.Models;
using TaskStatus = TaskManager.Api.Models.TaskStatus;
using Xunit;

namespace TaskManager.Api.Tests;

public class TaskRepositoryTests
{
    [Fact]
    public void AddAndGet_ShouldPersistItem()
    {
        var repo = new InMemoryTaskRepository();
        var item = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Write unit tests",
            Priority = "High",
            Status = TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        repo.Add(item);

        var loaded = repo.Get(item.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Write unit tests", loaded!.Title);
        Assert.Equal("High", loaded.Priority);
    }

    [Fact]
    public void Remove_ShouldDeleteItem()
    {
        var repo = new InMemoryTaskRepository();
        var id = Guid.NewGuid();
        repo.Add(new TaskItem { Id = id, Title = "Temp", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        var removed = repo.Remove(id);
        Assert.True(removed);
        Assert.Null(repo.Get(id));
    }

    [Fact]
    public void Filter_ByStatusAndQuery_ShouldReturnMatches()
    {
        var repo = new InMemoryTaskRepository();
        repo.Add(new TaskItem { Id = Guid.NewGuid(), Title = "Fix login bug", Status = TaskStatus.InProgress, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        repo.Add(new TaskItem { Id = Guid.NewGuid(), Title = "Design landing page", Status = TaskStatus.Todo, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        var results = repo.Filter(status: "inprogress", q: "bug", dueFrom: null, dueTo: null, priority: null).ToList();
        Assert.Single(results);
        Assert.Equal("Fix login bug", results[0].Title);
    }
}

using TaskManager.Api.Models;

namespace TaskManager.Api.Models;

public record TaskCreateDto(
    string Title,
    string? Description,
    DateOnly? DueDate,
    string Priority
);

public record TaskUpdateDto(
    string? Title,
    string? Description,
    DateOnly? DueDate,
    string? Priority,
    TaskStatus? Status
);

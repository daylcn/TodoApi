namespace TodoApi.Application.DTOs;

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    int Priority,
    DateTime? DueDate,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime? CompletedAt
);

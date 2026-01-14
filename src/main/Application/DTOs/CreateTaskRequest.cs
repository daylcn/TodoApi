namespace TodoApi.Application.DTOs;

public record CreateTaskRequest(
    string Title,
    string? Description,
    int Priority,
    DateTime? DueDate
);

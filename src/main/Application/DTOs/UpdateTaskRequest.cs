namespace TodoApi.Application.DTOs;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    int Priority,
    DateTime? DueDate
);

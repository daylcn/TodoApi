using Microsoft.Extensions.Logging;
using TodoApi.Application.Common;
using TodoApi.Application.DTOs;
using TodoApi.Application.Interfaces;
using TodoApi.Application.Queries;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Exceptions;
using TodoApi.Domain.Interfaces;

namespace TodoApi.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<TaskResponse> CreateAsync(string userId, CreateTaskRequest request)
    {
        var task = new TaskItem(
            userId,
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate
        );

        await _repository.AddAsync(task);
        _logger.LogInformation("Task '{Title}' created successfully. TaskId: {TaskId}, UserId: {UserId}", 
            request.Title, task.Id, userId);
        return ToResponse(task);
    }

    public async Task<TaskResponse> GetByIdAsync(string userId, Guid id)
    {
        var task = await GetOrThrow(userId, id);
        return ToResponse(task);
    }

    public async Task CompleteAsync(string userId, Guid id)
    {
        var task = await GetOrThrow(userId, id);
        task.Complete();
        await _repository.UpdateAsync(task);
        _logger.LogInformation("Task {TaskId} marked as completed. UserId: {UserId}", id, userId);
    }

    public async Task DeleteAsync(string userId, Guid id)
    {
        var task = await GetOrThrow(userId, id);
        await _repository.DeleteAsync(task);
        _logger.LogInformation("Task {TaskId} deleted successfully. UserId: {UserId}", id, userId);
    }

    private async Task<TaskItem> GetOrThrow(string userId, Guid id)
    {
        var task = await _repository.GetByIdAsync(id, userId);
        if (task == null)
            throw new NotFoundException("Tarefa não encontrada.");

        return task;
    }

    public async Task<TaskResponse> UpdateAsync(
    string userId,
    Guid id,
    UpdateTaskRequest request)
    {
        var task = await GetOrThrow(userId, id);

        task.Update(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate
        );

        await _repository.UpdateAsync(task);
        _logger.LogInformation("Task {TaskId} updated successfully. UserId: {UserId}", id, userId);

        return ToResponse(task);
    }

    public async Task<PagedResult<TaskResponse>> GetAllAsync(
    string userId,
    TaskQuery query)
    {
        ValidateQuery(query);

        var tasksQuery = await _repository.QueryAsync(userId);
        tasksQuery = ApplyFilters(tasksQuery, query);
        tasksQuery = ApplyOrdering(tasksQuery, query);

        return CreatePagedResult(tasksQuery, query);
    }

    private void ValidateQuery(TaskQuery query)
    {
        if (query.PageSize > 50)
            throw new DomainException("PageSize máximo é 50.");
    }

    private IQueryable<TaskItem> ApplyFilters(IQueryable<TaskItem> query, TaskQuery taskQuery)
    {
        query = taskQuery.Status?.ToLower() switch
        {
            QueryConstants.StatusFilters.Completed => query.Where(t => t.IsCompleted),
            QueryConstants.StatusFilters.Pending => query.Where(t => !t.IsCompleted),
            _ => query
        };

        if (taskQuery.Priority.HasValue)
            query = query.Where(t => t.Priority == taskQuery.Priority.Value);

        return query;
    }

    private IQueryable<TaskItem> ApplyOrdering(IQueryable<TaskItem> query, TaskQuery taskQuery)
    {
        var orderBy = taskQuery.OrderBy?.ToLower();
        var direction = taskQuery.Direction?.ToLower();

        return (orderBy, direction) switch
        {
            (QueryConstants.OrderByFields.DueDate, QueryConstants.SortDirections.Asc) => query.OrderBy(t => t.DueDate),
            (QueryConstants.OrderByFields.DueDate, QueryConstants.SortDirections.Desc) => query.OrderByDescending(t => t.DueDate),
            (QueryConstants.OrderByFields.Priority, QueryConstants.SortDirections.Asc) => query.OrderBy(t => t.Priority),
            (QueryConstants.OrderByFields.Priority, QueryConstants.SortDirections.Desc) => query.OrderByDescending(t => t.Priority),
            (QueryConstants.OrderByFields.CreatedAt, QueryConstants.SortDirections.Asc) => query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };
    }

    private PagedResult<TaskResponse> CreatePagedResult(IQueryable<TaskItem> query, TaskQuery taskQuery)
    {
        var totalItems = query.Count();

        var items = query
            .Skip((taskQuery.Page - 1) * taskQuery.PageSize)
            .Take(taskQuery.PageSize)
            .Select(ToResponse)
            .ToList();

        return new PagedResult<TaskResponse>
        {
            Items = items,
            Page = taskQuery.Page,
            PageSize = taskQuery.PageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)taskQuery.PageSize)
        };
    }

    private static TaskResponse ToResponse(TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.DueDate,
            task.IsCompleted,
            task.CreatedAt,
            task.CompletedAt
        );
}

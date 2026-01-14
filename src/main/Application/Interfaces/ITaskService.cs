using TodoApi.Application.Common;
using TodoApi.Application.DTOs;
using TodoApi.Application.Queries;

namespace TodoApi.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(string userId, CreateTaskRequest request);
    Task<TaskResponse> GetByIdAsync(string userId, Guid id);
    Task<PagedResult<TaskResponse>> GetAllAsync(string userId, TaskQuery query);
    Task<TaskResponse> UpdateAsync(string userId, Guid id, UpdateTaskRequest request);
    Task CompleteAsync(string userId, Guid id);
    Task DeleteAsync(string userId, Guid id);
}

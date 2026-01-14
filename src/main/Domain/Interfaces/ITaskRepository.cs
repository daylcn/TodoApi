using TodoApi.Domain.Entities;

namespace TodoApi.Domain.Interfaces;

public interface ITaskRepository
{
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
    Task<TaskItem?> GetByIdAsync(Guid id, string userId);
    Task<IQueryable<TaskItem>> QueryAsync(string userId);
}

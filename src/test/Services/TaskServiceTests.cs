using Microsoft.Extensions.Logging;
using Moq;
using TodoApi.Application.Common;
using TodoApi.Application.DTOs;
using TodoApi.Application.Interfaces;
using TodoApi.Application.Queries;
using TodoApi.Application.Services;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Exceptions;
using TodoApi.Domain.Interfaces;
using Xunit;

namespace TodoApi.Tests.Services;

public class TaskServiceTests : IDisposable
{
    private readonly Mock<ITaskRepository> _repositoryMock;
    private readonly Mock<ILogger<TaskService>> _loggerMock;
    private readonly TaskService _service;

    private const string ValidUserId = "user-123";
    private const string TaskTitle = "Tarefa de Teste";
    private const string TaskDescription = "Descrição da tarefa";
    private const int TaskPriority = 1;
    private const int UpdatedPriority = 3;
    private const string UpdatedTitle = "Título Atualizado";
    private const string UpdatedDescription = "Descrição Atualizada";

    public TaskServiceTests()
    {
        _repositoryMock = new Mock<ITaskRepository>();
        _loggerMock = new Mock<ILogger<TaskService>>();
        _service = new TaskService(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTaskResponse()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);

        // Act
        var result = await _service.CreateAsync(ValidUserId, request);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTaskWithCorrectTitle()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);

        // Act
        var result = await _service.CreateAsync(ValidUserId, request);

        // Assert
        Assert.Equal(TaskTitle, result.Title);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTaskWithCorrectDescription()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);

        // Act
        var result = await _service.CreateAsync(ValidUserId, request);

        // Assert
        Assert.Equal(TaskDescription, result.Description);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTaskNotCompleted()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);

        // Act
        var result = await _service.CreateAsync(ValidUserId, request);

        // Assert
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAddAsync()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);

        // Act
        await _service.CreateAsync(ValidUserId, request);

        // Assert
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnTask()
    {
        // Arrange
        var task = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(task.Id, ValidUserId)).ReturnsAsync(task);

        // Act
        var result = await _service.GetByIdAsync(ValidUserId, task.Id);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnTaskWithCorrectTitle()
    {
        // Arrange
        var task = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(task.Id, ValidUserId)).ReturnsAsync(task);

        // Act
        var result = await _service.GetByIdAsync(ValidUserId, task.Id);

        // Assert
        Assert.Equal(TaskTitle, result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(nonExistentTaskId, ValidUserId)).ReturnsAsync((TaskItem)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(ValidUserId, nonExistentTaskId));
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldReturnUpdatedTask()
    {
        // Arrange
        var existingTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        var updateRequest = new UpdateTaskRequest(UpdatedTitle, UpdatedDescription, UpdatedPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(existingTask.Id, ValidUserId)).ReturnsAsync(existingTask);

        // Act
        var result = await _service.UpdateAsync(ValidUserId, existingTask.Id, updateRequest);

        // Assert
        Assert.Equal(UpdatedTitle, result.Title);
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateDescription()
    {
        // Arrange
        var existingTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        var updateRequest = new UpdateTaskRequest(UpdatedTitle, UpdatedDescription, UpdatedPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(existingTask.Id, ValidUserId)).ReturnsAsync(existingTask);

        // Act
        var result = await _service.UpdateAsync(ValidUserId, existingTask.Id, updateRequest);

        // Assert
        Assert.Equal(UpdatedDescription, result.Description);
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdatePriority()
    {
        // Arrange
        var existingTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        var updateRequest = new UpdateTaskRequest(UpdatedTitle, UpdatedDescription, UpdatedPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(existingTask.Id, ValidUserId)).ReturnsAsync(existingTask);

        // Act
        var result = await _service.UpdateAsync(ValidUserId, existingTask.Id, updateRequest);

        // Assert
        Assert.Equal(UpdatedPriority, result.Priority);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();
        var updateRequest = new UpdateTaskRequest(UpdatedTitle, UpdatedDescription, UpdatedPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(nonExistentTaskId, ValidUserId)).ReturnsAsync((TaskItem)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(ValidUserId, nonExistentTaskId, updateRequest));
    }

    [Fact]
    public async Task CompleteAsync_WithValidId_ShouldMarkTaskAsCompleted()
    {
        // Arrange
        var task = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(task.Id, ValidUserId)).ReturnsAsync(task);

        // Act
        await _service.CompleteAsync(ValidUserId, task.Id);

        // Assert
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public async Task CompleteAsync_WithValidId_ShouldSetCompletedAt()
    {
        // Arrange
        var task = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(task.Id, ValidUserId)).ReturnsAsync(task);

        // Act
        await _service.CompleteAsync(ValidUserId, task.Id);

        // Assert
        Assert.NotNull(task.CompletedAt);
    }

    [Fact]
    public async Task CompleteAsync_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(nonExistentTaskId, ValidUserId)).ReturnsAsync((TaskItem)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CompleteAsync(ValidUserId, nonExistentTaskId));
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldCallRepositoryDeleteAsync()
    {
        // Arrange
        var task = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        _repositoryMock.Setup(x => x.GetByIdAsync(task.Id, ValidUserId)).ReturnsAsync(task);

        // Act
        await _service.DeleteAsync(ValidUserId, task.Id);

        // Assert
        _repositoryMock.Verify(x => x.DeleteAsync(task), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(nonExistentTaskId, ValidUserId)).ReturnsAsync((TaskItem)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(ValidUserId, nonExistentTaskId));
    }

    [Fact]
    public async Task GetAllAsync_WithValidQuery_ShouldReturnPagedResult()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new(ValidUserId, $"{TaskTitle} 1", TaskDescription, TaskPriority, null),
            new(ValidUserId, $"{TaskTitle} 2", TaskDescription, TaskPriority, null),
            new(ValidUserId, $"{TaskTitle} 3", TaskDescription, TaskPriority, null)
        };
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(3, result.TotalItems);
    }

    [Fact]
    public async Task GetAllAsync_WithValidQuery_ShouldReturnItemsInResult()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new(ValidUserId, $"{TaskTitle} 1", TaskDescription, TaskPriority, null),
            new(ValidUserId, $"{TaskTitle} 2", TaskDescription, TaskPriority, null),
            new(ValidUserId, $"{TaskTitle} 3", TaskDescription, TaskPriority, null)
        };
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(3, result.Items.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var tasks = Enumerable.Range(1, 25)
            .Select(i => new TaskItem(ValidUserId, $"{TaskTitle} {i}", TaskDescription, TaskPriority, null))
            .ToList();
        var query = new TaskQuery { Page = 2, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(2, result.Page);
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnCorrectPageSize()
    {
        // Arrange
        var tasks = Enumerable.Range(1, 25)
            .Select(i => new TaskItem(ValidUserId, $"{TaskTitle} {i}", TaskDescription, TaskPriority, null))
            .ToList();
        var query = new TaskQuery { Page = 2, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(10, result.Items.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldCalculateTotalPages()
    {
        // Arrange
        var tasks = Enumerable.Range(1, 25)
            .Select(i => new TaskItem(ValidUserId, $"{TaskTitle} {i}", TaskDescription, TaskPriority, null))
            .ToList();
        var query = new TaskQuery { Page = 2, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task GetAllAsync_WithEmptyResults_ShouldReturnZeroItems()
    {
        // Arrange
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(new List<TaskItem>().AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task GetAllAsync_WithEmptyResults_ShouldReturnZeroTotalItems()
    {
        // Arrange
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(new List<TaskItem>().AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(0, result.TotalItems);
    }

    [Fact]
    public async Task GetAllAsync_WithCompletedStatusFilter_ShouldReturnOnlyCompletedTasks()
    {
        // Arrange
        var completedTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        completedTask.Complete();
        var pendingTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        var tasks = new List<TaskItem> { completedTask, pendingTask };
        var query = new TaskQuery { Page = 1, PageSize = 10, Status = "completed" };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetAllAsync_WithPendingStatusFilter_ShouldReturnOnlyPendingTasks()
    {
        // Arrange
        var completedTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        completedTask.Complete();
        var pendingTask = new TaskItem(ValidUserId, TaskTitle, TaskDescription, TaskPriority, null);
        var tasks = new List<TaskItem> { completedTask, pendingTask };
        var query = new TaskQuery { Page = 1, PageSize = 10, Status = "pending" };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetAllAsync_WithPriorityFilter_ShouldReturnOnlyMatchingPriority()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new(ValidUserId, "Task 1", TaskDescription, 1, null),
            new(ValidUserId, "Task 2", TaskDescription, 2, null),
            new(ValidUserId, "Task 3", TaskDescription, 1, null)
        };
        var query = new TaskQuery { Page = 1, PageSize = 10, Priority = 1 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(tasks.AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.Equal(2, result.Items.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithPageSizeGreaterThan50_ShouldThrowDomainException()
    {
        // Arrange
        var query = new TaskQuery { Page = 1, PageSize = 51 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(new List<TaskItem>().AsQueryable());

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() => _service.GetAllAsync(ValidUserId, query));
    }

    [Fact]
    public async Task GetAllAsync_WithPageSizeEqual50_ShouldNotThrowException()
    {
        // Arrange
        var query = new TaskQuery { Page = 1, PageSize = 50 };
        _repositoryMock.Setup(x => x.QueryAsync(ValidUserId)).ReturnsAsync(new List<TaskItem>().AsQueryable());

        // Act
        var result = await _service.GetAllAsync(ValidUserId, query);

        // Assert
        Assert.NotNull(result);
    }

    public void Dispose()
    {
        _repositoryMock?.Reset();
        _loggerMock?.Reset();
    }
}

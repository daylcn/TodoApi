using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Api.Controllers;
using TodoApi.Application.Common;
using TodoApi.Application.DTOs;
using TodoApi.Application.Interfaces;
using TodoApi.Application.Queries;
using Xunit;

namespace TodoApi.Tests.Controllers;

public class TaskControllerTests
{
    private readonly Mock<ITaskService> _serviceMock;
    private readonly TaskController _controller;
    private const string ValidUserId = "user-123";
    private const string TaskTitle = "Tarefa de Teste";
    private const string TaskDescription = "Descrição da tarefa";
    private const int TaskPriority = 1;

    public TaskControllerTests()
    {
        _serviceMock = new Mock<ITaskService>();
        _controller = new TaskController(_serviceMock.Object);
    }

    [Fact]
    public async Task Create_WithValidRequest_ShouldReturnCreatedAtAction()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);
        var taskResponse = new TaskResponse(
            Guid.NewGuid(),
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.CreateAsync(ValidUserId, request))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.Create(ValidUserId, request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(TaskController.GetById), createdResult.ActionName);
    }

    [Fact]
    public async Task Create_WithValidRequest_ShouldCallServiceCreateAsync()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);
        var taskResponse = new TaskResponse(
            Guid.NewGuid(),
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.CreateAsync(ValidUserId, request))
            .ReturnsAsync(taskResponse);

        // Act
        await _controller.Create(ValidUserId, request);

        // Assert
        _serviceMock.Verify(x => x.CreateAsync(ValidUserId, request), Times.Once);
    }

    [Fact]
    public async Task Create_WithValidRequest_ShouldReturnTaskResponse()
    {
        // Arrange
        var request = new CreateTaskRequest(TaskTitle, TaskDescription, TaskPriority, null);
        var taskResponse = new TaskResponse(
            Guid.NewGuid(),
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.CreateAsync(ValidUserId, request))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.Create(ValidUserId, request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedTask = Assert.IsType<TaskResponse>(createdResult.Value);
        Assert.Equal(taskResponse.Id, returnedTask.Id);
    }

    [Fact]
    public async Task GetAll_WithValidQuery_ShouldReturnOkResult()
    {
        // Arrange
        var userId = ValidUserId;
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        var pagedResult = new PagedResult<TaskResponse>
        {
            Items = new List<TaskResponse>(),
            Page = 1,
            PageSize = 10,
            TotalItems = 0,
            TotalPages = 0
        };
        _serviceMock.Setup(x => x.GetAllAsync(userId, query))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAll(userId, query);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAll_WithValidQuery_ShouldCallServiceGetAllAsync()
    {
        // Arrange
        var userId = ValidUserId;
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        var pagedResult = new PagedResult<TaskResponse>
        {
            Items = new List<TaskResponse>(),
            Page = 1,
            PageSize = 10,
            TotalItems = 0,
            TotalPages = 0
        };
        _serviceMock.Setup(x => x.GetAllAsync(userId, query))
            .ReturnsAsync(pagedResult);

        // Act
        await _controller.GetAll(userId, query);

        // Assert
        _serviceMock.Verify(x => x.GetAllAsync(userId, query), Times.Once);
    }

    [Fact]
    public async Task GetAll_WithValidQuery_ShouldReturnPagedResult()
    {
        // Arrange
        var userId = ValidUserId;
        var query = new TaskQuery { Page = 1, PageSize = 10 };
        var pagedResult = new PagedResult<TaskResponse>
        {
            Items = new List<TaskResponse>(),
            Page = 1,
            PageSize = 10,
            TotalItems = 0,
            TotalPages = 0
        };
        _serviceMock.Setup(x => x.GetAllAsync(userId, query))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAll(userId, query);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedResult = Assert.IsType<PagedResult<TaskResponse>>(okResult.Value);
        Assert.Equal(pagedResult.Page, returnedResult.Page);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldReturnOkResult()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var taskResponse = new TaskResponse(
            taskId,
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.GetByIdAsync(ValidUserId, taskId))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.GetById(taskId, ValidUserId);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldCallServiceGetByIdAsync()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var taskResponse = new TaskResponse(
            taskId,
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.GetByIdAsync(ValidUserId, taskId))
            .ReturnsAsync(taskResponse);

        // Act
        await _controller.GetById(taskId, ValidUserId);

        // Assert
        _serviceMock.Verify(x => x.GetByIdAsync(ValidUserId, taskId), Times.Once);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldReturnTaskResponse()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var taskResponse = new TaskResponse(
            taskId,
            TaskTitle,
            TaskDescription,
            TaskPriority,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.GetByIdAsync(ValidUserId, taskId))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.GetById(taskId, ValidUserId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTask = Assert.IsType<TaskResponse>(okResult.Value);
        Assert.Equal(taskId, returnedTask.Id);
    }

    [Fact]
    public async Task Update_WithValidData_ShouldReturnOkResult()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var updateRequest = new UpdateTaskRequest("Título Atualizado", "Descrição Atualizada", 3, null);
        var taskResponse = new TaskResponse(
            taskId,
            "Título Atualizado",
            "Descrição Atualizada",
            3,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.UpdateAsync(ValidUserId, taskId, updateRequest))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.Update(taskId, ValidUserId, updateRequest);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_WithValidData_ShouldCallServiceUpdateAsync()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var updateRequest = new UpdateTaskRequest("Título Atualizado", "Descrição Atualizada", 3, null);
        var taskResponse = new TaskResponse(
            taskId,
            "Título Atualizado",
            "Descrição Atualizada",
            3,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.UpdateAsync(ValidUserId, taskId, updateRequest))
            .ReturnsAsync(taskResponse);

        // Act
        await _controller.Update(taskId, ValidUserId, updateRequest);

        // Assert
        _serviceMock.Verify(x => x.UpdateAsync(ValidUserId, taskId, updateRequest), Times.Once);
    }

    [Fact]
    public async Task Update_WithValidData_ShouldReturnUpdatedTaskResponse()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var updateRequest = new UpdateTaskRequest("Título Atualizado", "Descrição Atualizada", 3, null);
        var taskResponse = new TaskResponse(
            taskId,
            "Título Atualizado",
            "Descrição Atualizada",
            3,
            null,
            false,
            DateTime.UtcNow,
            null
        );
        _serviceMock.Setup(x => x.UpdateAsync(ValidUserId, taskId, updateRequest))
            .ReturnsAsync(taskResponse);

        // Act
        var result = await _controller.Update(taskId, ValidUserId, updateRequest);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTask = Assert.IsType<TaskResponse>(okResult.Value);
        Assert.Equal("Título Atualizado", returnedTask.Title);
    }

    [Fact]
    public async Task Complete_WithValidId_ShouldReturnOkResult()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.CompleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Complete(taskId, ValidUserId);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Complete_WithValidId_ShouldCallServiceCompleteAsync()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.CompleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        await _controller.Complete(taskId, ValidUserId);

        // Assert
        _serviceMock.Verify(x => x.CompleteAsync(ValidUserId, taskId), Times.Once);
    }

    [Fact]
    public async Task Complete_WithValidId_ShouldReturnSuccessMessage()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.CompleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Complete(taskId, ValidUserId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Delete_WithValidId_ShouldReturnNoContentResult()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.DeleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(taskId, ValidUserId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WithValidId_ShouldCallServiceDeleteAsync()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.DeleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        await _controller.Delete(taskId, ValidUserId);

        // Assert
        _serviceMock.Verify(x => x.DeleteAsync(ValidUserId, taskId), Times.Once);
    }

    [Fact]
    public async Task Delete_WithValidId_ShouldReturnStatusCode204()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(x => x.DeleteAsync(ValidUserId, taskId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(taskId, ValidUserId);

        // Assert
        var noContentResult = Assert.IsType<NoContentResult>(result);
        Assert.Equal(204, noContentResult.StatusCode);
    }
}

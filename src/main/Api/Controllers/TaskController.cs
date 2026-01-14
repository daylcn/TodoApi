using Microsoft.AspNetCore.Mvc;
using TodoApi.Application.DTOs;
using TodoApi.Application.Interfaces;
using TodoApi.Application.Queries;

namespace TodoApi.Api.Controllers;

[ApiController]
[Route("tasks")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;

    public TaskController(ITaskService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromHeader(Name = "X-User-Id")] string userId,
        [FromBody] CreateTaskRequest request)
    {
        var result = await _service.CreateAsync(userId, request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromHeader(Name = "X-User-Id")] string userId,
        [FromQuery] TaskQuery query)
    {
        var result = await _service.GetAllAsync(userId, query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromHeader(Name = "X-User-Id")] string userId)
    {
        var result = await _service.GetByIdAsync(userId, id);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromHeader(Name = "X-User-Id")] string userId,
        [FromBody] UpdateTaskRequest request)
    {
        var result = await _service.UpdateAsync(userId, id, request);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromHeader(Name = "X-User-Id")] string userId)
    {
        await _service.CompleteAsync(userId, id);
        return Ok(new { message = "Task completed successfully." });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromHeader(Name = "X-User-Id")] string userId)
    {
        await _service.DeleteAsync(userId, id);
        return NoContent();
    }
}

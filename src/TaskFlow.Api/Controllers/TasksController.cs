using Microsoft.AspNetCore.Mvc;
using MediatR;
using TaskFlow.Model;
using TaskFlow.Application.Commands;
using TaskFlow.Application.Queries;
using TaskFlow.Application.Service;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly ICurrentUserService _currentUserService;

	public TasksController(IMediator mediator, ICurrentUserService currentUserService)
	{
		_mediator = mediator;
		_currentUserService = currentUserService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAsync()
	{
		var taskList = await _mediator.Send(new GetTaskListQuery());
		return Ok(taskList);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(Guid id)
	{
		var task = await _mediator.Send(new GetTaskQuery(id));

		if (task == null)
		{
			return NotFound();
		}

		return Ok(task);
	}

	[HttpPost("create")]
	public async Task<IActionResult> CreateAsync(CreateTaskDot taskDto)
	{
		var task = await _mediator.Send(new CreateTaskCommand(taskDto.Title, taskDto.Description));

		if (task == null)
		{
			return StatusCode(500, "Unable to create task");
		}

		return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
	}

	[HttpPatch("update")]
	public async Task<IActionResult> UpdateAsync([FromBody] TaskDto taskDto)
	{
		var updatedTaskDto = await _mediator.Send(
			new UpdateTaskCommand(
				taskDto.Id,
				taskDto.Title,
				taskDto.Description
			)
		);

		if (updatedTaskDto == null)
		{
			return StatusCode(500, $"Unable to update task: {taskDto.Id}");
		}

		//return Ok(updatedTaskDto);
		return NoContent();
	}

	[HttpDelete("delete/{taskId}")]
	public async Task<IActionResult> DeleteAsync(Guid taskId)
	{
		var isDeleted = await _mediator.Send(new DeleteTaskCommand(taskId));

		if (isDeleted)
		{
			return NoContent();
		}

		return StatusCode(500, $"Unable to delete task: {taskId}");
	}
}

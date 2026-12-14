using MediatR;
using TaskFlow.Model;
using TaskFlow.Application.Commands;
using TaskFlow.Infrastructure;
using TaskFlow.Domain.Entities;
using TaskFlow.Application.Service;

namespace TaskFlow.Application.Handlers;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
	private readonly AppDbContext _dbContext;
	private readonly ICurrentUserService _currentUserService;

	public CreateTaskCommandHandler(AppDbContext dbContext, ICurrentUserService currentUserService)
	{
		_dbContext = dbContext;
		_currentUserService = currentUserService;
	}

	public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
	{
		var task = new TaskEntity
		{
			Id = Guid.NewGuid(),
			Title = request.Title,
			Description = request.Description,
			CreatedBy = _currentUserService.User.Id,
			CreatedAt = DateTimeOffset.UtcNow,
		};

		await _dbContext.Tasks.AddAsync(task);
		await _dbContext.SaveChangesAsync();

		var taskDto = new TaskDto
		{
			Id = task.Id,
			Title = task.Title,
			Description = task.Description,
			CreatedBy = task.CreatedBy,
			CreatedAt = task.CreatedAt,
		};

		return taskDto;
	}
}

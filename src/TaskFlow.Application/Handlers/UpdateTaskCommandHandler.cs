using MediatR;
using TaskFlow.Application.Service;
using TaskFlow.Application.Commands;
using TaskFlow.Infrastructure;
using TaskFlow.Model;
using TaskFlow.Domain.Entities;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
{
	private readonly AppDbContext _context;
	private readonly ICurrentUserService _currentUserService;

	public UpdateTaskCommandHandler(AppDbContext context, ICurrentUserService currentUserService)
	{
		_context = context;
		_currentUserService = currentUserService;
	}

	public async Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
	{
		var storedTask = _context.Tasks.Where(t => t.Id == request.Id).FirstOrDefault();

		if (storedTask == null)
		{
			throw new Exception("Invalid request: Task not found.");
		}

		storedTask.Title = request.Title;
		storedTask.Description = request.Description;
		storedTask.UpdatedBy = _currentUserService.User.Id;
		storedTask.UpdatedAt = DateTimeOffset.UtcNow;

		await _context.SaveChangesAsync();

		return new TaskDto
		{
			Id = storedTask.Id,
			Title = storedTask.Title,
			Description = storedTask.Description,
			CreatedBy = storedTask.CreatedBy,
			CreatedAt = storedTask.CreatedAt,
			UpdatedBy = storedTask.UpdatedBy,
			UpdatedAt = storedTask.UpdatedAt
		};
	}
}

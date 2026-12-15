using MediatR;
using TaskFlow.Model;
using TaskFlow.Infrastructure;
using TaskFlow.Application.Commands;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Service;

namespace TaskFlow.Application.Behavior;

public class UpdateTaskValidateBehavior : IPipelineBehavior<UpdateTaskCommand, TaskDto>
{
	private readonly AppDbContext _context;
	private readonly ICurrentUserService _currentUserService;

	public UpdateTaskValidateBehavior(AppDbContext context, ICurrentUserService currentUserService)
	{
		_context = context;
		_currentUserService = currentUserService;
	}

	public async Task<TaskDto> Handle(
				UpdateTaskCommand request,
				RequestHandlerDelegate<TaskDto> next,
				CancellationToken cancellationToken
	)
	{
		// check task is exist
		var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

		if (task == null)
		{
			throw new Exception("Invalid request: Task not found.");
		}


		// check current user is admin or own by current user
		var user = await _context.Users
			.FirstOrDefaultAsync(u => u.Id == _currentUserService.User.Id);

		var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == "admin");

		if (
			task.CreatedBy != _currentUserService.User.Id ||
			user.Role.Id != adminRole.Id
		)
		{

			throw new Exception("Operation not permitted");
		}

		return await next();
	}
}

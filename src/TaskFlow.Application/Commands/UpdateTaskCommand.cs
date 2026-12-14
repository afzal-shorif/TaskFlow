using MediatR;
using TaskFlow.Model;

public record UpdateTaskCommand(
	Guid Id,
	string Title,
	string? Description
) : IRequest<TaskDto>;

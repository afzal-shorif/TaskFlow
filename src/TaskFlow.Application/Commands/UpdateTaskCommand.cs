using MediatR;
using TaskFlow.Model;

namespace TaskFlow.Application.Commands;

public record UpdateTaskCommand(
	Guid Id,
	string Title,
	string? Description
) : IRequest<TaskDto>;

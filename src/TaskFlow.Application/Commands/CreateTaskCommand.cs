using MediatR;
using TaskFlow.Model;

namespace TaskFlow.Application.Commands;

public record CreateTaskCommand(
	string Title,
	string? Description
) : IRequest<TaskDto>;

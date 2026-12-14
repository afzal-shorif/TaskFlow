using MediatR;

public record DeleteTaskCommand(Guid taskId) : IRequest<bool>;

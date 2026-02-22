using MediatR;

namespace TaskManagerCQRS.Application.Commands;

public record DeleteTaskCommand(Guid Id) : IRequest<bool>;

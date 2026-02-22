using MediatR;

namespace TaskManagerCQRS.Application.Commands;

public record MarkTaskCompletedCommand(Guid Id) : IRequest<bool>;

using MediatR;

namespace TaskManagerCQRS.Application.Commands;

public record CreateTaskCommand(
    string Title,
    string Description
) : IRequest<Guid>;

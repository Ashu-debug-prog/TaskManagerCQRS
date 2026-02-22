using MediatR;
using TaskManagerCQRS.Domain.Entities;

namespace TaskManagerCQRS.Application.Queries;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskItem?>;

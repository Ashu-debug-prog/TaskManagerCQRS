using MediatR;
using TaskManagerCQRS.Domain.Entities;

namespace TaskManagerCQRS.Application.Queries;

public record GetAllTasksQuery() : IRequest<List<TaskItem>>;

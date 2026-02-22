using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagerCQRS.Domain.Entities;
using TaskManagerCQRS.Infrastructure.Data;

namespace TaskManagerCQRS.Application.Queries;

public class GetAllTasksQueryHandler
    : IRequestHandler<GetAllTasksQuery, List<TaskItem>>
{
    private readonly AppDbContext _context;

    public GetAllTasksQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> Handle(
        GetAllTasksQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Tasks.ToListAsync(cancellationToken);
    }
}

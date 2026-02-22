using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagerCQRS.Infrastructure.Data;

namespace TaskManagerCQRS.Application.Commands;

public class DeleteTaskCommandHandler
    : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteTaskCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (task == null)
            return false;

        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

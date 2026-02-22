using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagerCQRS.Infrastructure.Data;

namespace TaskManagerCQRS.Application.Commands;

public class MarkTaskCompletedCommandHandler
    : IRequestHandler<MarkTaskCompletedCommand, bool>
{
    private readonly AppDbContext _context;

    public MarkTaskCompletedCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        MarkTaskCompletedCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (task == null)
            return false;

        task.IsCompleted = true;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

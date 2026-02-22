using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagerCQRS.Application.Queries;
using TaskManagerCQRS.Application.Commands;


namespace TaskManagerCQRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTasksQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> MarkComplete(Guid id)
    {
        var result = await _mediator.Send(new MarkTaskCompletedCommand(id));

        if (!result)
            return NotFound();

        return Ok("Task marked as completed");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTaskCommand(id));

        if (!result)
            return NotFound();

        return Ok("Task deleted successfully");
    }





}

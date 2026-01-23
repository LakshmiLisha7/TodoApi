using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Todos.Commands;
using TodoApp.Application.Todos.Queries;

namespace TodoApp.Presentation.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/todos")]
public class TodosController : ControllerBase
{
    private readonly IMediator _mediator;

    public TodosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/v1/todos
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var todos = await _mediator.Send(new GetTodosQuery());
        return Ok(todos);
    }

    // POST: api/v1/todos
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoCommand command)
    {
        var todo = await _mediator.Send(command);

        return CreatedAtAction(
            nameof(Get),
            new { id = todo.Id },
            todo
        );
    }
}

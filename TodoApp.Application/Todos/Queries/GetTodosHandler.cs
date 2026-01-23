using MediatR;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Todos.Queries;

public class GetTodosHandler : IRequestHandler<GetTodosQuery, IEnumerable<TodoItem>>
{
    private readonly ITodoRepository _repository;

    public GetTodosHandler(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoItem>> Handle(
        GetTodosQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync();
    }
}

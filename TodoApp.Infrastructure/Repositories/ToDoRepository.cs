using Dapper;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public TodoRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        using var connection = _connectionFactory.Create();

        const string sql = """
            SELECT id, title, iscompleted AS IsCompleted, createdat AS CreatedAt
            FROM todos
            ORDER BY createdat DESC
        """;

        return await connection.QueryAsync<TodoItem>(sql);
    }

    public async Task AddAsync(TodoItem todo)
    {
        using var connection = _connectionFactory.Create();
        const string sql = @"INSERT INTO todos (id, title, iscompleted, createdat)
                             Values (@Id, @Title, @IsCompleted, @CreatedAt)";
        await connection.ExecuteAsync(sql, todo);                     
    }
}    
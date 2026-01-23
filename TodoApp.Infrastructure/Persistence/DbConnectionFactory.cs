using Npgsql;
using System.Data;

namespace TodoApp.Infrastructure.Persistence;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection Create()
        => new NpgsqlConnection(_connectionString);
}

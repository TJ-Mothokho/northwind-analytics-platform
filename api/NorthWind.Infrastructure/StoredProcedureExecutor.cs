using System.Data;
using Dapper;
using NorthWind.Application.Interfaces;

namespace NorthWind.Infrastructure;

internal sealed class StoredProcedureExecutor
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StoredProcedureExecutor(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<TEntity>> QueryAsync<TEntity>(
        string procedureName,
        object? parameters,
        CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            procedureName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<TEntity>(command);
        return rows.ToList();
    }

    public async Task<TEntity?> QuerySingleOrDefaultAsync<TEntity>(
        string procedureName,
        object? parameters,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            procedureName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<TEntity>(command);
    }

    public async Task ExecuteAsync(
        string procedureName,
        object? parameters,
        CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            procedureName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task<bool> ExecuteForChangesAsync(
        string procedureName,
        object? parameters,
        CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            procedureName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }
}

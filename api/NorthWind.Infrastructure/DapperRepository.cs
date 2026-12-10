using System.Reflection;
using System.Text.RegularExpressions;
using Dapper;
using NorthWind.Application.Interfaces;

namespace NorthWind.Infrastructure;

public sealed class DapperRepository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : class
{
    private static readonly Regex IdentifierRegex = new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly string _tableName;
    private readonly string _keyName;
    private readonly PropertyInfo _keyProperty;

    public DapperRepository(
        IDbConnectionFactory connectionFactory,
        string tableName,
        string? keyName = null)
    {
        _connectionFactory = connectionFactory;
        _tableName = ValidateIdentifier(tableName, nameof(tableName));
        _keyName = ValidateIdentifier(keyName ?? $"{typeof(TEntity).Name}ID", nameof(keyName));

        _keyProperty = typeof(TEntity).GetProperty(_keyName)
            ?? typeof(TEntity).GetProperty("Id")
            ?? throw new InvalidOperationException(
                $"Entity {typeof(TEntity).Name} has no '{_keyName}' or 'Id' property.");
    }

    public async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            $"SELECT * FROM dbo.[{_tableName}] WHERE [{_keyName}] = @{nameof(id)}",
            new { id },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<TEntity>(command);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            $"SELECT * FROM dbo.[{_tableName}]",
            cancellationToken: cancellationToken);

        var entities = await connection.QueryAsync<TEntity>(command);
        return entities.ToList();
    }

    public async Task<TId> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var properties = GetWritableProperties();
        var insertColumns = string.Join(", ", properties.Select(property => $"[{property.Name}]"));
        var insertParameters = string.Join(", ", properties.Select(property => $"@{property.Name}"));

        using var connection = _connectionFactory.CreateConnection();

        if (typeof(TId) == typeof(int))
        {
            var command = new CommandDefinition(
                $"INSERT INTO dbo.[{_tableName}] ({insertColumns}) OUTPUT INSERTED.[{_keyName}] VALUES ({insertParameters})",
                entity,
                cancellationToken: cancellationToken);

            return (TId)(object)await connection.ExecuteScalarAsync<int>(command);
        }

        var insertCommand = new CommandDefinition(
            $"INSERT INTO dbo.[{_tableName}] ({insertColumns}) VALUES ({insertParameters})",
            entity,
            cancellationToken: cancellationToken);
        await connection.ExecuteAsync(insertCommand);

        var keyValue = _keyProperty.GetValue(entity);
        return keyValue is null
            ? throw new InvalidOperationException($"The entity key '{_keyName}' was not populated.")
            : (TId)keyValue;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var properties = GetWritableProperties();
        var assignments = string.Join(", ", properties.Select(property => $"[{property.Name}] = @{property.Name}"));
        var keyParameter = _keyProperty.Name;

        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            $"UPDATE dbo.[{_tableName}] SET {assignments} WHERE [{_keyName}] = @{keyParameter}",
            entity,
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            $"DELETE FROM dbo.[{_tableName}] WHERE [{_keyName}] = @{nameof(id)}",
            new { id },
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    private PropertyInfo[] GetWritableProperties()
    {
        return typeof(TEntity)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property =>
                property.CanRead &&
                property.CanWrite &&
                property != _keyProperty &&
                IsScalarProperty(property.PropertyType))
            .ToArray();
    }

    private static bool IsScalarProperty(Type propertyType)
    {
        var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        return underlyingType.IsPrimitive ||
               underlyingType.IsEnum ||
               underlyingType == typeof(string) ||
               underlyingType == typeof(decimal) ||
               underlyingType == typeof(DateTime) ||
               underlyingType == typeof(DateTimeOffset) ||
               underlyingType == typeof(TimeSpan) ||
               underlyingType == typeof(Guid) ||
               underlyingType == typeof(byte[]);
    }

    private static string ValidateIdentifier(string identifier, string parameterName)
    {
        if (!IdentifierRegex.IsMatch(identifier))
        {
            throw new ArgumentException("Identifiers may contain only letters, numbers, and underscores.", parameterName);
        }

        return identifier;
    }
}

using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using Dapper;
using NorthWind.Application.Interfaces;

namespace NorthWind.Infrastructure;

/// <summary>
/// Generic repository that talks to the database exclusively through stored procedures.
/// </summary>
/// <remarks>
/// Stored procedure naming pattern, where {Table} is the table name:
/// <list type="bullet">
/// <item><description><c>dbo.SP_Get{Table}ById</c> - parameter <c>@{KeyName}</c>; returns the matching row (or none).</description></item>
/// <item><description><c>dbo.SP_GetAll{Table}</c> - no parameters; returns all rows.</description></item>
/// <item><description><c>dbo.SP_Add{Table}</c> - one parameter per writable column (plus <c>@{KeyName}</c> when the key is not an <c>int</c>); for <c>int</c> keys it must return the new key as a single scalar, e.g. <c>SELECT CAST(SCOPE_IDENTITY() AS int);</c>.</description></item>
/// <item><description><c>dbo.SP_Update{Table}</c> - one parameter per writable column plus <c>@{KeyName}</c>; must return the affected row count as a single scalar, e.g. <c>SELECT @@ROWCOUNT;</c>.</description></item>
/// <item><description><c>dbo.SP_Delete{Table}</c> - parameter <c>@{KeyName}</c>; must return the affected row count as a single scalar, e.g. <c>SELECT @@ROWCOUNT;</c>.</description></item>
/// </list>
/// Parameter names match the entity property names (and the key name, which defaults to <c>{EntityName}ID</c>).
/// </remarks>
public sealed class Repository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : class
{
    private const string Schema = "dbo";
    private const string ProcedurePrefix = "SP_";

    private static readonly Dictionary<Type, DbType> DbTypes = new()
    {
        [typeof(bool)] = DbType.Boolean,
        [typeof(byte)] = DbType.Byte,
        [typeof(sbyte)] = DbType.SByte,
        [typeof(short)] = DbType.Int16,
        [typeof(ushort)] = DbType.UInt16,
        [typeof(int)] = DbType.Int32,
        [typeof(uint)] = DbType.UInt32,
        [typeof(long)] = DbType.Int64,
        [typeof(ulong)] = DbType.UInt64,
        [typeof(float)] = DbType.Single,
        [typeof(double)] = DbType.Double,
        [typeof(decimal)] = DbType.Decimal,
        [typeof(char)] = DbType.StringFixedLength,
        [typeof(string)] = DbType.String,
        [typeof(DateTime)] = DbType.DateTime,
        [typeof(DateTimeOffset)] = DbType.DateTimeOffset,
        [typeof(TimeSpan)] = DbType.Time,
        [typeof(Guid)] = DbType.Guid,
        [typeof(byte[])] = DbType.Binary,
    };

    private static readonly Regex IdentifierRegex = new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly string _tableName;
    private readonly string _keyName;
    private readonly PropertyInfo _keyProperty;
    private readonly PropertyInfo[] _writableProperties;

    private readonly string _getByIdProcedure;
    private readonly string _getAllProcedure;
    private readonly string _addProcedure;
    private readonly string _updateProcedure;
    private readonly string _deleteProcedure;

    /// <summary>
    /// Creates a repository for the table that matches the entity by naming convention.
    /// This is the constructor the dependency injection container uses.
    /// </summary>
    public Repository(IDbConnectionFactory connectionFactory)
        : this(connectionFactory, TableNameConvention.For(typeof(TEntity)))
    {
    }

    public Repository(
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

        _writableProperties = GetWritableProperties();

        _getByIdProcedure = $"{Schema}.{ProcedurePrefix}Get{_tableName}ById";
        _getAllProcedure = $"{Schema}.{ProcedurePrefix}GetAll{_tableName}";
        _addProcedure = $"{Schema}.{ProcedurePrefix}Add{_tableName}";
        _updateProcedure = $"{Schema}.{ProcedurePrefix}Update{_tableName}";
        _deleteProcedure = $"{Schema}.{ProcedurePrefix}Delete{_tableName}";
    }

    public async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            _getByIdProcedure,
            CreateKeyParameters(id),
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<TEntity>(command);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            _getAllProcedure,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var entities = await connection.QueryAsync<TEntity>(command);
        return entities.ToList();
    }

    public async Task<TId> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            _addProcedure,
            // Identity (int) keys are generated by the database; any other key type is supplied by the caller.
            CreateEntityParameters(entity, includeKey: typeof(TId) != typeof(int)),
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        if (typeof(TId) == typeof(int))
        {
            return (TId)(object)await connection.ExecuteScalarAsync<int>(command);
        }

        await connection.ExecuteAsync(command);

        var keyValue = _keyProperty.GetValue(entity);
        return keyValue is null
            ? throw new InvalidOperationException($"The entity key '{_keyName}' was not populated.")
            : (TId)keyValue;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            _updateProcedure,
            CreateEntityParameters(entity, includeKey: true),
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }

    public async Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            _deleteProcedure,
            CreateKeyParameters(id),
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }

    private DynamicParameters CreateKeyParameters(TId id)
    {
        var parameters = new DynamicParameters();
        parameters.Add(_keyName, id);
        return parameters;
    }

    private DynamicParameters CreateEntityParameters(TEntity entity, bool includeKey)
    {
        var parameters = new DynamicParameters();

        foreach (var property in _writableProperties)
        {
            // Passing the DbType explicitly keeps null values correctly typed (e.g. a null byte[] stays binary).
            parameters.Add(property.Name, property.GetValue(entity), ToDbType(property.PropertyType));
        }

        if (includeKey)
        {
            parameters.Add(_keyName, _keyProperty.GetValue(entity));
        }

        return parameters;
    }

    private static DbType? ToDbType(Type propertyType)
    {
        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (type.IsEnum)
        {
            type = Enum.GetUnderlyingType(type);
        }

        return DbTypes.TryGetValue(type, out var dbType) ? dbType : null;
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

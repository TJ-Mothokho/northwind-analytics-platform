using Microsoft.Data.SqlClient;

namespace NorthWind.ML.Training.Data;

public class DatabaseConnectionTester
{
    public async Task TestConnectionAsync()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("NORTHWIND_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "NORTHWIND_CONNECTION_STRING environment variable is missing.");
        }

        await using var connection = new SqlConnection(connectionString);

        await connection.OpenAsync();

        Console.WriteLine("Successfully connected to Northwind Azure SQL!");

        await using var command = new SqlCommand(
            "SELECT DB_NAME()",
            connection);

        var databaseName = await command.ExecuteScalarAsync();

        Console.WriteLine($"Connected database: {databaseName}");
    }
}
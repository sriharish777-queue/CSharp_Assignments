using Microsoft.Data.SqlClient;
using System.Data;
using orderManagementApp.Data;

namespace orderManagementApp.Demos;

public class SqlInjectionDemo
{
    private readonly DbConnectionFactory _connectionFactory;

    public SqlInjectionDemo(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // QUESTION 3: Vulnerable concatenated query
    private async Task<int> RunUnsafeQueryAsync(
        string customerName, CancellationToken cancellationToken)
    {
        string sql =
            "SELECT OrderId FROM dbo.Orders WHERE CustomerName = '" +
            customerName + "';";

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        int count = 0;
        while (await reader.ReadAsync(cancellationToken))
            count++;

        return count;
    }

    // QUESTION 3: Safe parameterized query
    private async Task<int> RunSafeQueryAsync(
        string customerName, CancellationToken cancellationToken)
    {
        const string sql =
            "SELECT OrderId FROM dbo.Orders WHERE CustomerName = @CustomerName;";

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100)
            .Value = customerName;

        await using SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        int count = 0;
        while (await reader.ReadAsync(cancellationToken))
            count++;

        return count;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("\n--- SQL INJECTION DEMONSTRATION ---");
        Console.Write("Enter customer name (press Enter for test payload): ");
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
            input = "' OR 1=1 --";

        Console.WriteLine($"\nInput: {input}");

        int unsafeCount = await RunUnsafeQueryAsync(input, cancellationToken);
        int safeCount = await RunSafeQueryAsync(input, cancellationToken);

        Console.WriteLine($"Rows returned by concatenated query: {unsafeCount}");
        Console.WriteLine($"Rows returned by parameterized query: {safeCount}");
        Console.WriteLine("The parameterized query treats the input as data, not SQL code.");
    }
}

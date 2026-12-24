using System.Data;
using Microsoft.Data.SqlClient;
using orderManagementApp.Data;

namespace orderManagementApp.Demos;

public class OrderSummaryDemo
{
    private readonly DbConnectionFactory _connectionFactory;

    public OrderSummaryDemo(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // QUESTION 4: Stream rows using SqlDataReader
    private async Task StreamWithDataReaderAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT OrderId, CustomerName, ProductName, Quantity, UnitPrice,
                   TotalAmount, OrderDate
            FROM dbo.vw_OrderSummary
            ORDER BY OrderDate DESC;
            """;

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        Console.WriteLine("\n--- SqlDataReader: streaming rows ---");

        while (await reader.ReadAsync(cancellationToken))
        {
            Console.WriteLine(
                $"Order: {reader["OrderId"]}, " +
                $"Customer: {reader["CustomerName"]}, " +
                $"Product: {reader["ProductName"]}, " +
                $"Qty: {reader["Quantity"]}, " +
                $"Total: {reader["TotalAmount"]:C}");
        }
    }

    // QUESTION 4: Load all rows into a DataTable using SqlDataAdapter
    private void ReadWithDataAdapter()
    {
        const string sql = """
            SELECT OrderId, CustomerName, ProductName, Quantity, UnitPrice,
                   TotalAmount, OrderDate
            FROM dbo.vw_OrderSummary
            ORDER BY OrderDate DESC;
            """;

        using SqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using var adapter = new SqlDataAdapter(sql, connection);
        var table = new DataTable();

        adapter.Fill(table);

        Console.WriteLine("\n--- SqlDataAdapter + DataTable: disconnected data ---");
        Console.WriteLine($"Rows loaded into memory: {table.Rows.Count}");

        foreach (DataRow row in table.Rows)
        {
            Console.WriteLine(
                $"Order: {row["OrderId"]}, " +
                $"Customer: {row["CustomerName"]}, " +
                $"Product: {row["ProductName"]}, " +
                $"Total: {Convert.ToDecimal(row["TotalAmount"]):C}");
        }
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await StreamWithDataReaderAsync(cancellationToken);
        ReadWithDataAdapter();
    }
}

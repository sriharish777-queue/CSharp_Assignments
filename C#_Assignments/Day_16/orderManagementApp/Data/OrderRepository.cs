using System.Data;
using Microsoft.Data.SqlClient;
using orderManagementApp.Models;

namespace orderManagementApp.Data;

public class OrderRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public OrderRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // QUESTION 1: CREATE
    public async Task<int> CreateAsync(Order order, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.Orders
                (CustomerName, ProductId, Quantity, UnitPrice, OrderDate)
            OUTPUT INSERTED.OrderId
            VALUES
                (@CustomerName, @ProductId, @Quantity, @UnitPrice, @OrderDate);
            """;

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddOrderParameters(command, order);

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    // QUESTION 1: READ ONE
    public async Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT OrderId, CustomerName, ProductId, Quantity, UnitPrice, OrderDate
            FROM dbo.Orders
            WHERE OrderId = @OrderId;
            """;

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

        await using SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return MapOrder(reader);
    }

    // QUESTION 1: READ ALL
    public async Task<List<Order>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT OrderId, CustomerName, ProductId, Quantity, UnitPrice, OrderDate
            FROM dbo.Orders
            ORDER BY OrderId;
            """;

        var orders = new List<Order>();

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
            orders.Add(MapOrder(reader));

        return orders;
    }

    // QUESTION 1: UPDATE
    public async Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET CustomerName = @CustomerName,
                ProductId = @ProductId,
                Quantity = @Quantity,
                UnitPrice = @UnitPrice
            WHERE OrderId = @OrderId;
            """;

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddOrderParameters(command, order);
        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = order.OrderId;

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    // QUESTION 1: DELETE
    public async Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM dbo.Orders WHERE OrderId = @OrderId;";

        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    private static void AddOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100)
            .Value = order.CustomerName;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = order.ProductId;
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = order.Quantity;
        command.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = order.UnitPrice;
        command.Parameters["@UnitPrice"].Precision = 10;
        command.Parameters["@UnitPrice"].Scale = 2;
        command.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value = order.OrderDate;
    }

    private static Order MapOrder(SqlDataReader reader)
    {
        return new Order
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
            UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
            OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"))
        };
    }
}


using Microsoft.Data.SqlClient;
using System.Data;
using orderManagementApp.Data;

namespace orderManagementApp.Services;

public class OrderService
{
    private readonly DbConnectionFactory _connectionFactory;

    public OrderService(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // QUESTION 2: Stored procedure + OUTPUT parameter + transaction
    public async Task<int> PlaceOrderAsync(
        string customerName,
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using SqlTransaction transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            await using var command = new SqlCommand("dbo.usp_PlaceOrder", connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100)
                .Value = customerName;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

            SqlParameter outputOrderId =
                command.Parameters.Add("@OrderId", SqlDbType.Int);
            outputOrderId.Direction = ParameterDirection.Output;

            await command.ExecuteNonQueryAsync(cancellationToken);

            int orderId = Convert.ToInt32(outputOrderId.Value);

            await transaction.CommitAsync(cancellationToken);
            Console.WriteLine("Transaction committed.");
            return orderId;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            Console.WriteLine("Transaction rolled back. No partial order was saved.");
            throw;
        }
}

}
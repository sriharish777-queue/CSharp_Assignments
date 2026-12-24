using Microsoft.Extensions.Configuration;
using orderManagementApp.Data;
using orderManagementApp.Demos;
using orderManagementApp.Models;
using orderManagementApp.Services;

namespace orderManagementApp;

internal class Program
{
    private static async Task Main()
    {
        using var cancellationTokenSource = new CancellationTokenSource();

        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
            Console.WriteLine("\nCancellation requested...");
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionFactory = new DbConnectionFactory(configuration);
        var repository = new OrderRepository(connectionFactory);
        var orderService = new OrderService(connectionFactory);
        var injectionDemo = new SqlInjectionDemo(connectionFactory);
        var summaryDemo = new OrderSummaryDemo(connectionFactory);

        while (!cancellationTokenSource.IsCancellationRequested)
        {
            Console.WriteLine("\n========== ORDER MANAGEMENT ==========");
            Console.WriteLine("1. Create an order (CRUD - Create)");
            Console.WriteLine("2. View an order (CRUD - Read)");
            Console.WriteLine("3. Update an order (CRUD - Update)");
            Console.WriteLine("4. Delete an order (CRUD - Delete)");
            Console.WriteLine("5. Place an order using stored procedure");
            Console.WriteLine("6. Demonstrate SQL injection");
            Console.WriteLine("7. Read order summary (DataReader and DataTable)");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                    {
                        var order = ReadOrderDetails();
                        int id = await repository.CreateAsync(order, cancellationTokenSource.Token);
                        Console.WriteLine($"Order created successfully. Order ID: {id}");
                        break;
                    }
                    case "2":
                    {
                        Console.Write("Enter Order ID: ");
                        int id = ReadInt();
                        Order? order = await repository.GetByIdAsync(id, cancellationTokenSource.Token);

                        if (order is null)
                            Console.WriteLine("Order not found.");
                        else
                            DisplayOrder(order);
                        break;
                    }
                    case "3":
                    {
                        Console.Write("Enter Order ID to update: ");
                        int id = ReadInt();
                        var order = ReadOrderDetails();
                        order.OrderId = id;

                        bool updated = await repository.UpdateAsync(order, cancellationTokenSource.Token);
                        Console.WriteLine(updated ? "Order updated." : "Order not found.");
                        break;
                    }
                    case "4":
                    {
                        Console.Write("Enter Order ID to delete: ");
                        int id = ReadInt();
                        bool deleted = await repository.DeleteAsync(id, cancellationTokenSource.Token);
                        Console.WriteLine(deleted ? "Order deleted." : "Order not found.");
                        break;
                    }
                    case "5":
                    {
                        Console.Write("Customer name: ");
                        string customer = Console.ReadLine() ?? "";
                        Console.Write("Product ID: ");
                        int productId = ReadInt();
                        Console.Write("Quantity: ");
                        int quantity = ReadInt();

                        int orderId = await orderService.PlaceOrderAsync(
                            customer, productId, quantity, cancellationTokenSource.Token);

                        Console.WriteLine($"Order placed successfully. New Order ID: {orderId}");
                        break;
                    }
                    case "6":
                        await injectionDemo.RunAsync(cancellationTokenSource.Token);
                        break;

                    case "7":
                        await summaryDemo.RunAsync(cancellationTokenSource.Token);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation was cancelled.");
                if (cancellationTokenSource.IsCancellationRequested)
                    return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static Order ReadOrderDetails()
    {
        Console.Write("Customer name: ");
        string customer = Console.ReadLine() ?? "";

        Console.Write("Product ID: ");
        int productId = ReadInt();

        Console.Write("Quantity: ");
        int quantity = ReadInt();

        Console.Write("Unit price: ");
        decimal price = ReadDecimal();

        return new Order
        {
            CustomerName = customer,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = price,
            OrderDate = DateTime.Now
        };
    }

    private static int ReadInt()
    {
        int value;
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Enter a valid whole number: ");
        return value;
    }

    private static decimal ReadDecimal()
    {
        decimal value;
        while (!decimal.TryParse(Console.ReadLine(), out value))
            Console.Write("Enter a valid amount: ");
        return value;
    }

    private static void DisplayOrder(Order order)
    {
        Console.WriteLine($"\nOrder ID     : {order.OrderId}");
        Console.WriteLine($"Customer     : {order.CustomerName}");
        Console.WriteLine($"Product ID   : {order.ProductId}");
        Console.WriteLine($"Quantity     : {order.Quantity}");
        Console.WriteLine($"Unit Price   : {order.UnitPrice:C}");
        Console.WriteLine($"Order Date   : {order.OrderDate}");
    }
}

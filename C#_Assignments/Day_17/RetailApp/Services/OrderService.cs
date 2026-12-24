using RetailApp.Models;
using RetailApp.Extensions;

namespace RetailApp.Services;

public class OrderService
{
    public void UpdateCustomerAddress(
        Customer? customer, Address address)
    {
        // C# 14 null-conditional assignment
        customer?.Address = address;
    }

    public void UpdateCustomerCity(
        Customer? customer, string city)
    {
        // Replaces nested null checks
        customer?.Address?.City = city;
    }

    public void PrintOrder(Order order)
    {
        Console.WriteLine("===== RETAIL ORDER =====");

        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Customer: {order.Customer?.Name}");
        Console.WriteLine($"Email: {order.Customer?.Email}");
        Console.WriteLine($"City: {order.Customer?.Address?.City}");

        Console.WriteLine("\nProducts:");

        foreach (var product in order.Products)
        {
            Console.WriteLine(
                $"{product.Name} x {product.Quantity} " +
                $"= Rs.{product.Price * product.Quantity:F2}");
        }

        decimal discount = order.CalculateDiscount(10);
        decimal finalAmount = order.CalculateFinalAmount(10);

        Console.WriteLine("----------------------------");
        Console.WriteLine($"Total: Rs.{order.TotalAmount:F2}");
        Console.WriteLine($"Discount (10%): Rs.{discount:F2}");
        Console.WriteLine($"Final Amount: Rs.{finalAmount:F2}");
        Console.WriteLine("============================");
    }
}
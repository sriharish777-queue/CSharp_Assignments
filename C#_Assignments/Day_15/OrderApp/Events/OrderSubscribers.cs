using System;

namespace OrderApp.Events;

public class OrderSubscribers
{
        // First subscriber
        public void SendConfirmationEmail(
            object? sender,
            OrderEventArgs e)
        {
            Console.WriteLine(
                $"Email sent for order amount: {e.Order.Amount}"
            );
        }

        // Second subscriber
        public void UpdateOrderLog(
            object? sender,
            OrderEventArgs e)
        {
            Console.WriteLine(
                $"Order log updated for: {e.Order.Pincode}"
            );
        }
}

using System;
using OrderApp.Models;

namespace OrderApp.Events;

public class OrderService
{
         // Declare event
        public event EventHandler<OrderEventArgs>? OrderConfirmed;

        // Method to raise event
        public void ConfirmOrder(Order order)
        {
            Console.WriteLine("Order is being confirmed...");

            OrderConfirmed?.Invoke(
                this,
                new OrderEventArgs(order)
            );
        }
}

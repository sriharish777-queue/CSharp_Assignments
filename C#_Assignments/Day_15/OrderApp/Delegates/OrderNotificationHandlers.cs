using System;
using OrderApp.Models;

namespace OrderApp.Delegates{

public class OrderNotificationHandlers
   {
        // Logging handler
        public static void LogOrder(Order order)
        {
            Console.WriteLine("Order logged successfully.");
            Console.WriteLine($"Order Amount: {order.Amount}");
        }

        // Email handler
        public static void SendEmail(Order order)
        {
            Console.WriteLine("Email notification sent.");
        }

        // SMS handler
        public static void SendSMS(Order order)
        {
            Console.WriteLine("SMS notification sent.");
        }
    }

}

using OrderApp.Models;
using OrderApp.Validation;
using OrderApp.Delegates;
using OrderApp.Events;
using OrderApp.Closures;

Console.WriteLine("QUESTION 1 - ORDER VALIDATION");
Console.WriteLine("-----------------------------");

Order order = new Order 
{
    Amount = 2500,
    Pincode = "641001",
    IsStockAvailable = true,
    IsCouponExpired = false,
    PaymentMode = "UPI"
};

Predicate<Order> validator = OrderValidator.GetValidator();

if (validator(order))
{
    Console.WriteLine("Order Validation Successful!");
}
else
{
    Console.WriteLine("Order Validation Failed!");
}


OrderNotification notification =
    OrderNotificationHandlers.LogOrder;

notification += OrderNotificationHandlers.SendEmail;

notification += OrderNotificationHandlers.SendSMS;

notification(order);


Console.WriteLine("ORDER CONFIRMED EVENT");
Console.WriteLine("---------------------");

// Create order
Order order1 = new Order
{
    Amount = 2500,
    Pincode = "641001",
    IsStockAvailable = true,
    IsCouponExpired = false,
    PaymentMode = "UPI"
};

// Create publisher
OrderService service = new OrderService();

// Create subscriber
OrderSubscribers subscribers = new OrderSubscribers();

// Subscribe first handler
service.OrderConfirmed += subscribers.SendConfirmationEmail;

// Subscribe second handler
service.OrderConfirmed += subscribers.UpdateOrderLog;

// Raise event
service.ConfirmOrder(order);

// Unsubscribe handlers
service.OrderConfirmed -= subscribers.SendConfirmationEmail;

service.OrderConfirmed -= subscribers.UpdateOrderLog;

Console.WriteLine("Subscribers unsubscribed successfully.");

Console.WriteLine("CLOSURE CAPTURE DEMONSTRATION");
Console.WriteLine("-----------------------------");

// Call the closure demonstration method
ClosureDemo.ShowClosureProblem();


Console.WriteLine("DISCOUNT PIPELINE");
Console.WriteLine("-----------------");

// Original amount
decimal originalAmount = 1000;

// Create discount operations using Func
List<Func<decimal, decimal>> discounts =
    new List<Func<decimal, decimal>>
    {
        amount => amount * 0.90m,  // 10% discount

        amount => amount - 100    // Rs.100 discount
    };

// Create logger using Action
Action<string> logger = message =>
{
    Console.WriteLine(message);
};

// Apply discounts
decimal finalAmount = DiscountPipeline.ApplyDiscount(
    originalAmount,
    discounts,
    logger
);

// Display final result
Console.WriteLine($"\nOriginal Amount: {originalAmount:C}");

Console.WriteLine($"Final Amount: {finalAmount:C}");
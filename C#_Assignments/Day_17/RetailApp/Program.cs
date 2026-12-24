using RetailApp.Models;
using RetailApp.Services;

Customer customer = new()
{
    Id = 101,
    Name = "  Arun Kumar  ",
    Email = "ARUN@GMAIL.COM"
};

Order order = new()
{
    OrderId = 1001,
    Customer = customer,

    // Collection expression
    Products =
    [
        new Product
        {
            Id = 1,
            Name = "Rice",
            Price = 60,
            Quantity = 2
        },
        new Product
        {
            Id = 2,
            Name = "Milk",
            Price = 30,
            Quantity = 3
        },
        new Product
        {
            Id = 3,
            Name = "Bread",
            Price = 40,
            Quantity = 2
        }
    ]
};

OrderService service = new();

service.UpdateCustomerAddress(customer, new Address
{
    Street = "Gandhi Road",
    City = "Chennai",
    PinCode = "641001"
});

service.UpdateCustomerCity(customer, "Coimbatore");

service.PrintOrder(order);
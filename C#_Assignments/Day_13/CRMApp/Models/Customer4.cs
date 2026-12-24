using System;

namespace CRMApp;

public class Customer4
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public Customer4(int customerId, string name, string email)
    {
        CustomerId = customerId;
        Name = name;
        Email = email;
    }
}

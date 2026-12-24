using System;

namespace CRMApp;

public class Customer1
{
    public String Name { get; set; }
    public String Email { get; set; }
    public string PhoneNumber { get; set; }

    public Customer1(string name, string email, string phoneNumber)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
    }

}

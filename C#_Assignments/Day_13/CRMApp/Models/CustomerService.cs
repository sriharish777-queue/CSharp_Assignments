using System;

namespace CRMApp;

public class CustomerService
{
    public void RemoveDuplicates()
    {
        // Customer records received from three channels
        Customer[] customers =
        {
            new Customer(101, "Hari", "hari@gmail.com"),
            new Customer(102, "Arun", "arun@gmail.com"),

            // Duplicate
            new Customer(101, "Hari", "hari@gmail.com"),
        };

        Console.WriteLine("CUSTOMER RECORDS");
        Console.WriteLine("----------------");

        foreach (var customer in customers)
        {
            Console.WriteLine(customer);
        }

        HashSet<Customer> uniqueCustomers = new HashSet<Customer>(customers);

        Console.WriteLine("\nUNIQUE CUSTOMERS");
        Console.WriteLine("----------------");

        foreach (var customer in uniqueCustomers)
        {
            Console.WriteLine(customer);
        }

        Console.WriteLine($"\nTotal Records: {customers.Length}");
        Console.WriteLine($"Unique Records: {uniqueCustomers.Count}");

        //Using with-expression to create a modified copy
        Customer updatedCustomer = customers[0] with
        {
            Email = "hari.new@gmail.com"
        };

        Console.WriteLine("\nUPDATED CUSTOMER");
        Console.WriteLine("----------------");
        Console.WriteLine(updatedCustomer);

        // Original customer remains unchanged
        Console.WriteLine("\nORIGINAL CUSTOMER");
        Console.WriteLine(customers[0]);
    }


}

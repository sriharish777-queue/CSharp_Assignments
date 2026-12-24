using System;

namespace CRMApp;

public class CustomerService4
{
    private readonly List<Customer> customers = new();

    public void AddCustomer(Customer customer)
    {
        // Guard clause
        ArgumentNullException.ThrowIfNull(customer);

        try
        {
            // Validate customer name
            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                throw new ArgumentException("Customer name cannot be empty.");
            }

            // Validate email
            if (string.IsNullOrWhiteSpace(customer.Email) ||
                !customer.Email.Contains('@'))
            {
                throw new FormatException("Invalid customer email.");
            }

            // Check duplicate customer ID
            if (customers.Any(c => c.CustomerId == customer.CustomerId))
            {
                throw new DuplicateCustomerException(
                    $"Customer ID {customer.CustomerId} already exists.");
            }

            customers.Add(customer);

            Console.WriteLine($"Customer {customer.Name} added successfully.");
        }
        catch (ArgumentException ex) when (ex is not ArgumentNullException)
        {
            throw new InvalidCustomerException(
                "Customer validation failed.", ex);
        }
        catch (FormatException ex)
        {
            throw new InvalidCustomerException(
                "Customer email validation failed.", ex);
        }
    }

    public void DisplayCustomers()
    {
        Console.WriteLine("\nCUSTOMER LIST");
        Console.WriteLine("-------------");

        foreach (var customer in customers)
        {
            Console.WriteLine(
                $"ID: {customer.CustomerId}, Name: {customer.Name}, Email: {customer.Email}");
        }
}

}
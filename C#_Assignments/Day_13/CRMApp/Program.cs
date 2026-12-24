using CRMApp;

Console.WriteLine("CRM CUSTOMER DUPLICATE REMOVAL");
Console.WriteLine("==============================\n");

CustomerService service = new CustomerService();

service.RemoveDuplicates();

Console.WriteLine("CUSTOMER EXTENSION METHODS");
Console.WriteLine("==========================\n");

Console.WriteLine("CUSTOMER EXTENSION METHODS");
Console.WriteLine("==========================\n");

// Creating customer object
Customer1 customer = new Customer1(
    "Ravi",
    "  ravikumar@gmail.com  ",
    "9876543210"
);

// Normalize email
string normalizedEmail = customer.Email.NormalizeEmail();

// Mask phone number
string maskedPhone = customer.PhoneNumber.MaskPhone();

// C# 14 extension property
bool isValid = normalizedEmail.IsValidEmail;

// Display results
Console.WriteLine("CUSTOMER DETAILS");
Console.WriteLine("----------------");

Console.WriteLine($"Name             : {customer.Name}");
Console.WriteLine($"Original Email   : {customer.Email}");
Console.WriteLine($"Normalized Email : {normalizedEmail}");
Console.WriteLine($"Original Phone   : {customer.PhoneNumber}");
Console.WriteLine($"Masked Phone     : {maskedPhone}");
Console.WriteLine($"Valid Email      : {isValid}");

Console.WriteLine("CRM CUSTOM EXCEPTION DEMO");
Console.WriteLine("=========================\n");

CustomerService4 service1 = new CustomerService4();

// 1. Valid customer
try
{
    Customer customer1 = new Customer(
        101, "Hari", "hari@gmail.com");

    service1.AddCustomer(customer1);
}
catch (CRMException ex)
{
    Console.WriteLine($"CRM Error: {ex.Message}");
}

// 2. Duplicate customer
try
{
    Customer customer2 = new Customer(
        101, "Arun", "arun@gmail.com");

    service1.AddCustomer(customer2);
}
catch (DuplicateCustomerException ex)
{
    Console.WriteLine($"\nDuplicate Error: {ex.Message}");
}

// 3. Invalid customer
try
{
    Customer customer3 = new Customer(
        102, "", "invalidemail");

    service1.AddCustomer(customer3);
}
catch (InvalidCustomerException ex)
{
    Console.WriteLine($"\nInvalid Customer Error: {ex.Message}");

    Console.WriteLine($"Original Error: {ex.InnerException?.Message}");
}

// 4. Null customer
try
{
    service1.AddCustomer(null!);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"\nNull Error: {ex.Message}");
}

// Display registered customers
service1.DisplayCustomers();
// ==========================================

CustomerService5 service2 = new CustomerService5();

// ==========================================
// 1. DEMONSTRATE throw;
// ==========================================

Console.WriteLine("DEMONSTRATION 1: THROW");
Console.WriteLine("======================");

try
{
    service2.DemonstrateThrow();
}
catch (Exception ex)
{
    Console.WriteLine("\nStack Trace:");
    Console.WriteLine(ex.StackTrace);
}

// ==========================================
// 2. DEMONSTRATE throw ex;
// ==========================================

Console.WriteLine("\n\nDEMONSTRATION 2: THROW EX");
Console.WriteLine("=========================");

try
{
    service2.DemonstrateThrowEx();
}
catch (Exception ex)
{
    Console.WriteLine("\nStack Trace:");
    Console.WriteLine(ex.StackTrace);
}

Console.WriteLine("\n\nDEMONSTRATION 3: EXCEPTION FILTER");
Console.WriteLine("=================================");

// Matching exception filter
service2.DemonstrateExceptionFilter("DUPLICATE");

// Non-matching filter, so general catch executes
service2.DemonstrateExceptionFilter("INVALID");
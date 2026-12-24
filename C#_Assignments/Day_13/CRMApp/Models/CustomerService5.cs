
namespace CRMApp;

public class CustomerService5
{

    // ==========================================
    // 1. DEMONSTRATE throw
    // ==========================================

    public void DemonstrateThrow()
    {
        try
        {
            CreateCustomer();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nException caught using throw;");
            Console.WriteLine(ex.Message);

            // Rethrows the exception without resetting stack trace
            throw;
        }
    }

    // ==========================================
    // 2. DEMONSTRATE throw ex
    // ==========================================

    public void DemonstrateThrowEx()
    {
        try
        {
            CreateCustomer();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nException caught using throw ex;");
            Console.WriteLine(ex.Message);

            // Rethrows and resets the stack trace origin
            throw ex;
        }
    }

    // ==========================================
    // 3. ORIGINAL EXCEPTION LOCATION
    // ==========================================

    private void CreateCustomer()
    {
        ValidateCustomer();
    }

    private void ValidateCustomer()
    {
        SaveCustomer();
    }

    private void SaveCustomer()
    {
        throw new InvalidOperationException(
            "Customer registration failed.");
    }

    // ==========================================
    // 4. EXCEPTION FILTER USING when
    // ==========================================

    public void DemonstrateExceptionFilter(string errorType)
    {
        try
        {
            if (errorType == "DUPLICATE")
            {
                throw new InvalidOperationException(
                    "DUPLICATE: Customer already exists.");
            }
            else
            {
                throw new InvalidOperationException(
                    "INVALID: Customer details are incorrect.");
            }
        }
        catch (InvalidOperationException ex)
            when (ex.Message.StartsWith(
                "DUPLICATE",
                StringComparison.Ordinal))
        {
            Console.WriteLine(
                "Duplicate Exception Filter: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "General Exception Handler: " + ex.Message);
        }
}
}

using System;

namespace CRMApp;

public class DuplicateCustomerException:CRMException
{

    public DuplicateCustomerException(string message)
        : base(message)
    {
    }

    public DuplicateCustomerException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

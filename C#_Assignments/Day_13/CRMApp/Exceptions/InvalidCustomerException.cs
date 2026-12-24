using System;

namespace CRMApp;

public class InvalidCustomerException : CRMException
{

    public InvalidCustomerException(string message)
        : base(message)
    {
    }

    public InvalidCustomerException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

using System;

namespace CRMApp;

public class CRMException:Exception
{
    public CRMException(string message)
        : base(message)
    {
    }

    public CRMException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

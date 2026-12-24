using System;

namespace CRMApp;

public static class CustomerExtension
{
    // Traditional extension methods
    public static string NormalizeEmail(this string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    public static string MaskPhone(this string phone)
    {
        string digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.Length < 4)
        {
            return "Invalid Phone Number";
        }

        return new string('*', digits.Length - 4)
               + digits.Substring(digits.Length - 4);
    }

    // C# 14 Extension Members
    extension(string email)
    {
        public bool IsValidEmail
        {
            get
            {
                return email.Contains('@') &&
                       email.Contains('.') &&
                       !email.Contains(' ');
            }
        }
    }
}

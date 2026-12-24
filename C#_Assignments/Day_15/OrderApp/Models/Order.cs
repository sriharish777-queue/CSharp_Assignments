using System;

namespace OrderApp.Models;

public class Order
{
    public decimal Amount { get; set; }

    public string Pincode { get; set; } = string.Empty;

    public bool IsStockAvailable { get; set; }

    public bool IsCouponExpired { get; set; }

    public string PaymentMode { get; set; } = string.Empty;
}

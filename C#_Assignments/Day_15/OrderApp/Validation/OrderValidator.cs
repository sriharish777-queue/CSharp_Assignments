using System;
using OrderApp.Models;
namespace OrderApp.Validation;

public class OrderValidator
{
    
    public static Predicate<Order> ValidAmount = order =>order.Amount>0;

    public static Predicate<Order> ValidPincode = order => order.Pincode.Length ==6 && order.Pincode.All(char.IsDigit);

    
    public static Predicate<Order> StockAvailable = order => order.IsStockAvailable;
    
    public static Predicate<Order> CouponNotExpired = order => !order.IsCouponExpired;

    public static Predicate<Order> ValidPaymentMode = order => order.PaymentMode == "UPI" || 
                                                               order.PaymentMode == "CARD" || 
                                                               order.PaymentMode == "NETBANKING";   

    // Helper Method to combine predicates
    public static Predicate<T> And<T> (Predicate<T> first, Predicate<T> second)
    {
        return x => first(x) && second(x);
    }

// Combine the validation rules 

    public static Predicate<Order> GetValidator()
    {
        return And(
                And(
                    And(
                        And(ValidAmount, ValidPincode),
                        StockAvailable
                    ),
                    CouponNotExpired
                ),
            ValidPaymentMode
        );
    }




}

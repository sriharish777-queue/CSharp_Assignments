using System;

namespace OrderApp.Models;

public class DiscountPipeline
{
    public static decimal ApplyDiscount(
            decimal amount,
            List<Func<decimal, decimal>> discounts,
            Action<string> logger)
        {
            foreach (Func<decimal, decimal> discount in discounts)
            {
                decimal previousAmount = amount;

                amount = discount(amount);

                logger(
                    $"Discount applied: {previousAmount:C} -> {amount:C}"
                );
            }

            return amount;
        }
        
}

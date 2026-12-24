using RetailApp.Models;

namespace RetailApp.Extensions;

public static class OrderExtensions
{
    extension(Order order)
    {
        public decimal TotalAmount
        {
            get => order.Products.Sum(
                p => p.Price * p.Quantity);
        }

        public decimal CalculateDiscount(decimal percentage)
        {
            return order.TotalAmount * percentage / 100;
        }

        public decimal CalculateFinalAmount(decimal percentage)
        {
            return order.TotalAmount -
                   order.CalculateDiscount(percentage);
        }
    }
}
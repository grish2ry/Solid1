using System.Diagnostics.CodeAnalysis;

public class DiscountService
{
    public decimal CalculateTotalDiscount(Order order) =>
    order.GetSubtotal() switch
    {
        > 10m when order.GetItems.Count > 2 => 0.3m,
        > 5m when order.GetItems.Count > 3 => 0.2m,
        <= 5m when order.GetItems.Count > 4 => 0.1m,
        _ => 0m
    };
    
}
public enum DrinkSize
{
    Small,
    Medium,
    Large
}
public static class DrinkSizePricing
{
    public static decimal GetExtraCost(DrinkSize size) =>
    size switch
    {
        DrinkSize.Small => 0.0m,
        DrinkSize.Medium => 1.0m,
        DrinkSize.Large => 2.0m,
        _ => throw new ArgumentException("incorrect size", nameof(size))

    };
}
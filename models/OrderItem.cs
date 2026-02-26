public class OrderItem
{
    public Drink _drink;

    public DrinkSize _size;

    public OrderItem(Drink drink, DrinkSize size)
    {
        _drink = drink;
        _size = size;
    }

    public decimal GetItemCost()
    {
        return _drink.GetCost() + DrinkSizePricing.GetExtraCost(_size);
    }
}
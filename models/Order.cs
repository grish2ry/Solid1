public class Order
{
    private List<OrderItem> _items = new List<OrderItem>();

    public void AddItem(OrderItem item)
    {
        _items.Add(item);
    }

    public List<OrderItem> GetItems => _items;

    public decimal GetSubtotal() => _items.Sum(item => item.GetItemCost());
}
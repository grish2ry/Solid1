public class InvoiceGenerator
{
    public string GenerateInvoice(Order order, decimal finalPrice, decimal discount)
    {   string Invoice = "Наименование  |  Цена  |  Допы\n";
        foreach(var item in order.GetItems)
        {
            Invoice += $"{item._drink.Name}  {item._size}\n";
            if(item._drink.Options.Count == 0 )
                Invoice += "no dops";
            foreach(var dop in item._drink.Options)
            {
                Invoice += $"{dop.Name}  {dop.Cost} ";
            }
            Invoice += "\n";
        }
        Invoice += $"Стоимость: {finalPrice}  Скидка: {discount}";
        return Invoice;
    }

}
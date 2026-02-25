

public class Drink
{
    public string Name { get; set; }
    public decimal Cost { get; set; }

    private List<Option> _options;

    public Drink()
    {
        _options = new List<Option>();
    }

    public void AddOption(Option option)
    {
        _options.Add(option);
    }

    public List<Option> Options => _options;

    public decimal GetCost() => Cost + _options.Sum(option => option.Cost);
}


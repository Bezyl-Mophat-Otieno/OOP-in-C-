public class Order
{
    private readonly List<OrderItem> _items = new();

    public IReadOnlyList<OrderItem> OrderItems => _items.AsReadOnly();

    public void AddItem(OrderItem orderItem)
    {
        if (orderItem.TotalAmount < 0)
            throw new ArgumentException("Item amount cannot be negative.");
        _items.Add(orderItem);
    }

    public bool RemoveItem(Guid id)
    {
        return _items.RemoveAll(item => item.Id == id) > 0;
    }

    public double GetTotalAmount() => _items.Sum(item => item.TotalAmount);
}

public record OrderItem(Guid Id, string ProductName, double TotalAmount);
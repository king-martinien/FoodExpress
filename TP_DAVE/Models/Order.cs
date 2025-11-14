namespace TP_DAVE.Models;

public class Order
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty; // "pending", "preparing", "ready", "delivered", "cancelled"
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public string FoodName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Total => Quantity * Price;
}


namespace TP_DAVE.Models;

public class FoodItem
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Weight { get; set; } = string.Empty;
    public bool IsNew { get; set; }
    public bool IsFavorite { get; set; }
}


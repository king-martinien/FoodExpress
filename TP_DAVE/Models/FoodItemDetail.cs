namespace TP_DAVE.Models;

public class FoodItemDetail : FoodItem
{
    public string Description { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; } = new();
    public int Calories { get; set; }
    public int PreparationTime { get; set; } // in minutes
}


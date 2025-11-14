using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class FoodDetailViewModel : BaseViewModel
{
    public FoodItemDetail FoodItem { get; set; } = null!;

    public FoodDetailViewModel(FoodItem foodItem)
    {
        LoadFoodDetail(foodItem);
    }

    private void LoadFoodDetail(FoodItem foodItem)
    {
        // Convert FoodItem to FoodItemDetail with additional details
        FoodItem = new FoodItemDetail
        {
            Name = foodItem.Name,
            Price = foodItem.Price,
            Weight = foodItem.Weight,
            IsNew = foodItem.IsNew,
            IsFavorite = foodItem.IsFavorite,
            Description = GetDescription(foodItem.Name),
            Ingredients = GetIngredients(foodItem.Name),
            Calories = GetCalories(foodItem.Name),
            PreparationTime = GetPreparationTime(foodItem.Name)
        };
    }

    private string GetDescription(string name)
    {
        return name switch
        {
            "Grilled Salmon Steak" => "Fresh Atlantic salmon, perfectly grilled to perfection with a crispy skin and tender, flaky interior. Served with lemon butter sauce.",
            "Caesar with Chicken 200g" => "Classic Caesar salad with grilled chicken breast, romaine lettuce, parmesan cheese, croutons, and our signature Caesar dressing.",
            "Creamy Chicken Alf" => "Tender chicken breast in a rich and creamy Alfredo sauce with fettuccine pasta, topped with parmesan cheese.",
            "Beef Burger Deluxe" => "Premium beef patty with cheddar cheese, lettuce, tomato, pickles, and our special sauce on a toasted brioche bun.",
            "Margherita Pizza" => "Traditional Italian pizza with fresh mozzarella, tomato sauce, and basil leaves on a thin, crispy crust.",
            "Spicy Thai Noodles" => "Stir-fried rice noodles with vegetables, tofu, and a spicy Thai sauce with hints of lime and peanuts.",
            "Truffle Pasta" => "Luxurious pasta dish with black truffle, cream, and parmesan cheese. A gourmet experience.",
            "Chocolate Lava Cake" => "Warm chocolate cake with a molten chocolate center, served with vanilla ice cream.",
            _ => "Delicious and carefully prepared dish made with fresh ingredients and traditional recipes."
        };
    }

    private List<string> GetIngredients(string name)
    {
        return name switch
        {
            "Grilled Salmon Steak" => new List<string> { "Atlantic Salmon", "Lemon", "Butter", "Herbs", "Olive Oil" },
            "Caesar with Chicken 200g" => new List<string> { "Romaine Lettuce", "Grilled Chicken", "Parmesan", "Croutons", "Caesar Dressing" },
            "Creamy Chicken Alf" => new List<string> { "Chicken Breast", "Fettuccine", "Cream", "Parmesan", "Butter", "Garlic" },
            "Beef Burger Deluxe" => new List<string> { "Beef Patty", "Cheddar Cheese", "Lettuce", "Tomato", "Pickles", "Brioche Bun" },
            "Margherita Pizza" => new List<string> { "Mozzarella", "Tomato Sauce", "Basil", "Pizza Dough", "Olive Oil" },
            "Spicy Thai Noodles" => new List<string> { "Rice Noodles", "Tofu", "Vegetables", "Thai Sauce", "Lime", "Peanuts" },
            "Truffle Pasta" => new List<string> { "Pasta", "Black Truffle", "Cream", "Parmesan", "Butter" },
            "Chocolate Lava Cake" => new List<string> { "Dark Chocolate", "Butter", "Eggs", "Sugar", "Flour", "Vanilla Ice Cream" },
            _ => new List<string> { "Fresh Ingredients", "Herbs", "Spices" }
        };
    }

    private int GetCalories(string name)
    {
        return name switch
        {
            "Grilled Salmon Steak" => 350,
            "Caesar with Chicken 200g" => 280,
            "Creamy Chicken Alf" => 520,
            "Beef Burger Deluxe" => 650,
            "Margherita Pizza" => 320,
            "Spicy Thai Noodles" => 420,
            "Truffle Pasta" => 580,
            "Chocolate Lava Cake" => 450,
            _ => 400
        };
    }

    private int GetPreparationTime(string name)
    {
        return name switch
        {
            "Grilled Salmon Steak" => 20,
            "Caesar with Chicken 200g" => 15,
            "Creamy Chicken Alf" => 25,
            "Beef Burger Deluxe" => 15,
            "Margherita Pizza" => 20,
            "Spicy Thai Noodles" => 18,
            "Truffle Pasta" => 22,
            "Chocolate Lava Cake" => 10,
            _ => 20
        };
    }
}


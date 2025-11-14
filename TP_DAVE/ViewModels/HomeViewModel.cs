using System.Collections.ObjectModel;
using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class HomeViewModel : BaseViewModel
{
    public string UserName { get; set; } = "Jordan Hebert";
    public decimal WalletBalance { get; set; } = 0;
    
    public string PromoTitle { get; set; } = "Order Salmon Steak Today";
    public string PromoSubtitle { get; set; } = "And Save Up To";
    public int PromoDiscount { get; set; } = 35;
    
    public ObservableCollection<Category> Categories { get; set; } = new();
    public ObservableCollection<FoodItem> RecommendedItems { get; set; } = new();
    public ObservableCollection<Review> Reviews { get; set; } = new();

    public HomeViewModel()
    {
        LoadCategories();
        LoadRecommendedItems();
        LoadReviews();
    }

    private void LoadCategories()
    {
        Categories.Add(new Category { Name = "Meat" });
        Categories.Add(new Category { Name = "Salads" });
        Categories.Add(new Category { Name = "Pasta" });
        Categories.Add(new Category { Name = "Fish" });
        Categories.Add(new Category { Name = "Desserts" });
        Categories.Add(new Category { Name = "Beverages" });
        Categories.Add(new Category { Name = "Soups" });
        Categories.Add(new Category { Name = "Pizza" });
    }

    private void LoadRecommendedItems()
    {
        RecommendedItems.Add(new FoodItem
        {
            Name = "Caesar with Chicken 200g",
            Price = 10.99m,
            Weight = "200g",
            IsNew = false,
            IsFavorite = false
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Creamy Chicken Alf",
            Price = 13.49m,
            Weight = "200g",
            IsNew = true,
            IsFavorite = false
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Grilled Salmon Steak",
            Price = 15.99m,
            Weight = "250g",
            IsNew = false,
            IsFavorite = true
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Beef Burger Deluxe",
            Price = 12.99m,
            Weight = "300g",
            IsNew = true,
            IsFavorite = false
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Margherita Pizza",
            Price = 11.99m,
            Weight = "400g",
            IsNew = false,
            IsFavorite = true
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Chocolate Lava Cake",
            Price = 8.99m,
            Weight = "150g",
            IsNew = false,
            IsFavorite = false
        });
        
        RecommendedItems.Add(new FoodItem
        {
            Name = "Spicy Thai Noodles",
            Price = 14.99m,
            Weight = "350g",
            IsNew = true,
            IsFavorite = false
        });
    }

    private void LoadReviews()
    {
        Reviews.Add(new Review
        {
            CustomerName = "Sarah Johnson",
            Rating = 5,
            Comment = "Absolutely loved the food! The flavors were so vibrant and the presentation was top-notch. Can't wait to order again!",
            Date = new DateTime(2023, 8, 23)
        });
        
        Reviews.Add(new Review
        {
            CustomerName = "Michael Chen",
            Rating = 5,
            Comment = "Excellent service and delicious meals. Highly recommend!",
            Date = new DateTime(2023, 8, 20)
        });
        
        Reviews.Add(new Review
        {
            CustomerName = "Emily Rodriguez",
            Rating = 4,
            Comment = "Great food quality and fast delivery. The portions are generous and the taste is amazing!",
            Date = new DateTime(2023, 8, 18)
        });
        
        Reviews.Add(new Review
        {
            CustomerName = "David Thompson",
            Rating = 5,
            Comment = "Best restaurant app I've used! The ordering process is smooth and the food always arrives hot and fresh.",
            Date = new DateTime(2023, 8, 15)
        });
    }
}


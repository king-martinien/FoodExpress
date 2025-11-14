using System.Collections.ObjectModel;
using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class FavoritesViewModel : BaseViewModel
{
    public ObservableCollection<FoodItem> FavoriteItems { get; set; } = new();

    public FavoritesViewModel()
    {
        LoadFavorites();
    }

    private void LoadFavorites()
    {
        FavoriteItems.Add(new FoodItem
        {
            Name = "Grilled Salmon Steak",
            Price = 15.99m,
            Weight = "250g",
            IsNew = false,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Margherita Pizza",
            Price = 11.99m,
            Weight = "400g",
            IsNew = false,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Caesar with Chicken 200g",
            Price = 10.99m,
            Weight = "200g",
            IsNew = false,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Beef Burger Deluxe",
            Price = 12.99m,
            Weight = "300g",
            IsNew = true,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Spicy Thai Noodles",
            Price = 14.99m,
            Weight = "350g",
            IsNew = false,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Truffle Pasta",
            Price = 16.99m,
            Weight = "300g",
            IsNew = false,
            IsFavorite = true
        });

        FavoriteItems.Add(new FoodItem
        {
            Name = "Chocolate Lava Cake",
            Price = 8.99m,
            Weight = "150g",
            IsNew = false,
            IsFavorite = true
        });
    }
}


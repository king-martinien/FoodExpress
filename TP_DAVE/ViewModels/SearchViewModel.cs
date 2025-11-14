using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using TP_DAVE.Models;

namespace TP_DAVE.ViewModels;

public class SearchViewModel : BaseViewModel
{
    private ObservableCollection<FoodItem> _allItems = new();
    private string _searchText = string.Empty;

    public ObservableCollection<FoodItem> AllItems { get; set; } = new();
    public ObservableCollection<Category> Categories { get; set; } = new();
    
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                FilterItems();
            }
        }
    }

    public SearchViewModel()
    {
        LoadCategories();
        LoadAllItems();
    }

    private void LoadCategories()
    {
        Categories.Add(new Category { Name = "All" });
        Categories.Add(new Category { Name = "Meat" });
        Categories.Add(new Category { Name = "Salads" });
        Categories.Add(new Category { Name = "Pasta" });
        Categories.Add(new Category { Name = "Fish" });
        Categories.Add(new Category { Name = "Desserts" });
        Categories.Add(new Category { Name = "Beverages" });
    }

    private void LoadAllItems()
    {
        // Meat
        AllItems.Add(new FoodItem { Name = "Grilled Beef Steak", Price = 18.99m, Weight = "300g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Beef Burger Deluxe", Price = 12.99m, Weight = "300g", IsNew = true, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "BBQ Ribs", Price = 16.99m, Weight = "400g", IsNew = false, IsFavorite = false });
        
        // Salads
        AllItems.Add(new FoodItem { Name = "Caesar with Chicken 200g", Price = 10.99m, Weight = "200g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Greek Salad", Price = 9.99m, Weight = "250g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Quinoa Salad", Price = 11.99m, Weight = "220g", IsNew = true, IsFavorite = false });
        
        // Pasta
        AllItems.Add(new FoodItem { Name = "Creamy Chicken Alf", Price = 13.49m, Weight = "200g", IsNew = true, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Spicy Thai Noodles", Price = 14.99m, Weight = "350g", IsNew = true, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Truffle Pasta", Price = 16.99m, Weight = "300g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Carbonara", Price = 12.99m, Weight = "280g", IsNew = false, IsFavorite = false });
        
        // Fish
        AllItems.Add(new FoodItem { Name = "Grilled Salmon Steak", Price = 15.99m, Weight = "250g", IsNew = false, IsFavorite = true });
        AllItems.Add(new FoodItem { Name = "Fish & Chips", Price = 11.99m, Weight = "300g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Tuna Salad", Price = 10.49m, Weight = "200g", IsNew = false, IsFavorite = false });
        
        // Pizza
        AllItems.Add(new FoodItem { Name = "Margherita Pizza", Price = 11.99m, Weight = "400g", IsNew = false, IsFavorite = true });
        AllItems.Add(new FoodItem { Name = "Pepperoni Pizza", Price = 13.99m, Weight = "450g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Hawaiian Pizza", Price = 12.99m, Weight = "420g", IsNew = false, IsFavorite = false });
        
        // Desserts
        AllItems.Add(new FoodItem { Name = "Chocolate Lava Cake", Price = 8.99m, Weight = "150g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Cheesecake", Price = 7.99m, Weight = "180g", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Tiramisu", Price = 9.99m, Weight = "200g", IsNew = true, IsFavorite = false });
        
        // Beverages
        AllItems.Add(new FoodItem { Name = "Fresh Orange Juice", Price = 4.99m, Weight = "300ml", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Iced Coffee", Price = 5.99m, Weight = "350ml", IsNew = false, IsFavorite = false });
        AllItems.Add(new FoodItem { Name = "Smoothie Bowl", Price = 6.99m, Weight = "400ml", IsNew = true, IsFavorite = false });
        
        // Copy to _allItems for filtering
        foreach (var item in AllItems)
        {
            _allItems.Add(item);
        }
    }

    private void FilterItems()
    {
        AllItems.Clear();
        
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            foreach (var item in _allItems)
            {
                AllItems.Add(item);
            }
        }
        else
        {
            var searchLower = SearchText.ToLower();
            foreach (var item in _allItems)
            {
                if (item.Name.ToLower().Contains(searchLower))
                {
                    AllItems.Add(item);
                }
            }
        }
    }
}


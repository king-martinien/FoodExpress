using TP_DAVE.ViewModels;
using TP_DAVE.Pages;
using MauiIcons.Core;

namespace TP_DAVE;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new HomeViewModel();
        // Temporary Workaround for url styled namespace in xaml
        _ = new MauiIcon();
    }

    private async void OnHomeTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async void OnSearchTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SearchPage");
    }

    private async void OnOrderTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//OrderPage");
    }

    private async void OnNotificationsTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//NotificationsPage");
    }

    private async void OnFavoritesTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//FavoritesPage");
    }
}

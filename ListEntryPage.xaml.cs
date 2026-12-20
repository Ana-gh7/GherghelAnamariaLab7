
using GherghelAnamariaLab7.Data;
using GherghelAnamariaLab7.Models;

namespace GherghelAnamariaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;

        refreshView.Command = new Command(async () =>
        {
            await LoadShopListsAsync();
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync();
    }

    private async Task LoadShopListsAsync()
    {
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Eroare",
                "Nu se poate conecta la server. Verificați dacă ShoppingListAPI rulează.",
                "OK");

            collectionView.ItemsSource = new List<ShopList>();
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                collectionView.ItemsSource = await service.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource =
                    await service.SearchShopListsAsync(e.NewTextValue);
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Eroare",
                "Nu se poate conecta la server.",
                "OK");
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}

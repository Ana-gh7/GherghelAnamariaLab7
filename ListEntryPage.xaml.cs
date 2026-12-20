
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
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu se poate conecta la server. Verificați dacă ShoppingListAPI rulează.",
                "OK");

            collectionView.ItemsSource = new List<ShopList>();
        }
    }

    async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            var lists = await service.GetShopListsAsync();

            if (!string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                lists = lists
                    .Where(s => s.Description.Contains(
                        e.NewTextValue,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            collectionView.ItemsSource = lists;
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu se poate conecta la server.",
                "OK");
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}

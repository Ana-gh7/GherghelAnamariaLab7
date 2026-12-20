
using GherghelAnamariaLab7.Data;
using GherghelAnamariaLab7.Models;

namespace GherghelAnamariaLab7;

public partial class ListEntryPage : ContentPage
{
    async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        collectionView.ItemsSource =
            await database.SearchShopListsAsync(e.NewTextValue ?? string.Empty);
    }
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.GetShopListsAsync();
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

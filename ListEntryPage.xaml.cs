using MaiereanLorenaLab7.Data;
using MaiereanLorenaLab7.Models;

namespace MaiereanLorenaLab7;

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

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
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
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                collectionView.ItemsSource =
                    await service.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource =
                    await service.SearchShopListsAsync(e.NewTextValue);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            await DisplayAlertAsync("Eroare",
                $"Căutarea nu a putut fi efectuată: {ex.Message}", "OK");
        }
    }
    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchBar.Text))
            {
                collectionView.ItemsSource =
                    await service.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource =
                    await service.SearchShopListsAsync(searchBar.Text);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException
                                   or OperationCanceledException)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}
using SQLite;
using MaiereanLorenaLab7.Data;
using MaiereanLorenaLab7.Models;

namespace MaiereanLorenaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");

            return;
        }

        // Validarea bugetului
        if (!decimal.TryParse(budgetEntry.Text, out decimal budget)
            || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introduceți un buget mai mare decât 0.",
                "OK");

            return;
        }

        slist.Budget = budget;
        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
                "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{slist.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}

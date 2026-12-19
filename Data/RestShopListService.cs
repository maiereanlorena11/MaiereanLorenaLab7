using System.Net.Http.Json;
using MaiereanLorenaLab7.Models;

namespace MaiereanLorenaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
            ?? [];
    }

    // POST sau PUT
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            throw new HttpRequestException(
                "Există deja o listă cu această descriere.");
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response =
            await client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={Uri.EscapeDataString(text)}")
            ?? [];
    }
}
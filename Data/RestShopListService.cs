
using System.Net.Http.Json;
using GherghelAnamariaLab7.Models;

namespace GherghelAnamariaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET - Afisam toate listele
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
            ?? [];
    }

    // GET - Cautam liste dupa descriere
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={Uri.EscapeDataString(text)}")
            ?? [];
    }

    // POST sau PUT - Salvam lista
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        response.EnsureSuccessStatusCode();
    }

    // DELETE - Stergem lista
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response =
            await client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }
}

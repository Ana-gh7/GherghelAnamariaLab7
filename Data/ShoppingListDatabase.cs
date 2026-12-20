
using SQLite;
using GherghelAnamariaLab7.Models;

namespace GherghelAnamariaLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    // Creează conexiunea și tabelul la prima utilizare.
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(
            Constants.DatabasePath,
            Constants.Flags);

        await database.CreateTableAsync<ShopList>();

        return database;
    }

    // Returnează toate listele, ordonate descrescător după dată.
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    // Returnează o listă după ID.
    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    // Salvează o listă nouă sau actualizează una existentă.
    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    // Șterge o listă.
    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        return await db.DeleteAsync(slist);
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();

        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }
}

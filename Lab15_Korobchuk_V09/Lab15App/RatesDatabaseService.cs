using Microsoft.EntityFrameworkCore;

namespace Lab15App;

public sealed class RatesDatabaseService
{
    private readonly string _databasePath;

    public RatesDatabaseService(string databasePath)
    {
        _databasePath = databasePath;
    }

    private AppDbContext CreateContext()
    {
        return new AppDbContext(_databasePath);
    }

    public async Task InitializeAsync()
    {
        await using AppDbContext db = CreateContext();
        await db.Database.EnsureCreatedAsync();
    }

    public async Task<int> AddAsync(SavedExchangeRate item)
    {
        await using AppDbContext db = CreateContext();

        db.ExchangeRates.Add(item);
        await db.SaveChangesAsync();

        return item.Id;
    }

    public async Task<List<SavedExchangeRate>> GetAllAsync()
    {
        await using AppDbContext db = CreateContext();

        return await db.ExchangeRates
            .AsNoTracking()
            .OrderByDescending(item => item.SavedAtUtc)
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(int id, string notes, bool isFavorite)
    {
        await using AppDbContext db = CreateContext();

        SavedExchangeRate? item = await db.ExchangeRates.FindAsync(id);

        if (item is null)
        {
            return false;
        }

        item.Notes = notes.Trim();
        item.IsFavorite = isFavorite;
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using AppDbContext db = CreateContext();

        SavedExchangeRate? item = await db.ExchangeRates.FindAsync(id);

        if (item is null)
        {
            return false;
        }

        db.ExchangeRates.Remove(item);
        await db.SaveChangesAsync();

        return true;
    }

    //13. Завдання для вищої оцінки. Варіант Б. Захист від дублікатів
    public async Task<bool> ExistsAsync(string code, string exchangeDate)
    {
        await using AppDbContext db = CreateContext();

        return await db.ExchangeRates
            .AnyAsync(item => item.Code == code && item.ExchangeDate == exchangeDate);
    }
}

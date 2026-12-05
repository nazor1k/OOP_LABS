using Microsoft.EntityFrameworkCore;

namespace Lab15App;

public sealed class AppDbContext : DbContext
{
    private readonly string _databasePath;

    public DbSet<SavedExchangeRate> ExchangeRates => Set<SavedExchangeRate>();

    public AppDbContext(string databasePath)
    {
        _databasePath = databasePath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavedExchangeRate>()
            .Property(item => item.Code)
            .HasMaxLength(10)
            .IsRequired();

        modelBuilder.Entity<SavedExchangeRate>()
            .Property(item => item.Notes)
            .HasMaxLength(500);
    }
}

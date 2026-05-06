using ForexService.Models;
using Microsoft.EntityFrameworkCore;

namespace ForexService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Currency> Currencies => Set<Currency>();
        public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<RecipientDetails> RecipientDetails => Set<RecipientDetails>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ExchangeRate>()
                .HasOne(e => e.FromCurrency)
                .WithMany(c => c.RatesFrom)
                .HasForeignKey(e => e.FromCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRate>()
                .HasOne(e => e.ToCurrency)
                .WithMany(c => c.RatesTo)
                .HasForeignKey(e => e.ToCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRate>()
                .HasIndex(e => new { e.FromCurrencyId, e.ToCurrencyId, e.Date })
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.RecipientDetails)
                .WithOne(r => r.Transaction)
                .HasForeignKey<RecipientDetails>(r => r.Id);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed currencies
            modelBuilder.Entity<Currency>().HasData(
                new Currency { Id = 1, Code = "USD", Name = "US Dollar",        Symbol = "$",  FlagEmoji = "🇺🇸" },
                new Currency { Id = 2, Code = "EUR", Name = "Euro",             Symbol = "€",  FlagEmoji = "🇪🇺" },
                new Currency { Id = 3, Code = "GBP", Name = "British Pound",    Symbol = "£",  FlagEmoji = "🇬🇧" },
                new Currency { Id = 4, Code = "JPY", Name = "Japanese Yen",     Symbol = "¥",  FlagEmoji = "🇯🇵" },
                new Currency { Id = 5, Code = "INR", Name = "Indian Rupee",     Symbol = "₹",  FlagEmoji = "🇮🇳" },
                new Currency { Id = 6, Code = "AUD", Name = "Australian Dollar",Symbol = "A$", FlagEmoji = "🇦🇺" },
                new Currency { Id = 7, Code = "CAD", Name = "Canadian Dollar",  Symbol = "C$", FlagEmoji = "🇨🇦" }
            );
        }
    }
}

namespace FinanceChallenge.API.Finance.Infrastructure.Currencies;

using FinanceChallenge.API.Finance.Domain.Currencies;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FavoriteCurrencyConfiguration : IEntityTypeConfiguration<FavoriteUserCurrency>
{
    public void Configure(EntityTypeBuilder<FavoriteUserCurrency> builder)
    {
        builder.HasKey(f => new {f.UserId, f.CurrencyId});
        builder.Property(f => f.UserId).IsRequired();
        builder.Property(f => f.CurrencyId).IsRequired();
        builder
            .Property(e => e.UserId)
            .HasConversion(
                v => v.ToString(),
                v => Ulid.Parse(v));
    }
}
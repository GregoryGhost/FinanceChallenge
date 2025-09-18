namespace FinanceChallenge.API.Finance.Infrastructure.Currencies;

using FinanceChallenge.API.Finance.Domain.Currencies;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.ExternalId)
               .IsRequired()
               .HasMaxLength(26)
               .HasConversion(
                   v => v.ToString(),
                   v => Ulid.Parse(v));
        builder.Property(c => c.Name).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Rate).IsRequired();
    }
}
namespace FinanceChallenge.API.Auth.Infrastructure.Authorization;

using FinanceChallenge.API.Auth.Domain.Authorization;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ExternalId)
               .IsRequired()
               .HasMaxLength(26)
               .HasConversion(
                   v => v.ToString(),
                   v => Ulid.Parse(v));
        builder.Property(x => x.PasswordHash).IsRequired().HasMaxLength(100);
    }
}

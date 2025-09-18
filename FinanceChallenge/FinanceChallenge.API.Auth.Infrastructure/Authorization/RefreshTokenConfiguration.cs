namespace FinanceChallenge.API.Auth.Infrastructure.Authorization;

using FinanceChallenge.API.Auth.Domain.Authorization;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Token).IsRequired().HasMaxLength(100);
        builder.Property(x => x.UserId).IsRequired();
    }
}
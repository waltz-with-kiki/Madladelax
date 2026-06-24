
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Authentication;

public sealed class GmailLoginConfiguration : IEntityTypeConfiguration<GmailLogin>
{
    public void Configure(EntityTypeBuilder<GmailLogin> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");

        builder.HasIndex(entity => entity.Email).IsUnique();

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<GmailLogin>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(entity => entity.Email).HasMaxLength(255);
    }
}

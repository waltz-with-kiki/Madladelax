
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login.Phone;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Authentication;

public sealed class PhoneLoginConfiguration : IEntityTypeConfiguration<PhoneLogin>
{
    public void Configure(EntityTypeBuilder<PhoneLogin> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");

        builder.HasIndex(entity => entity.PhoneNumber).IsUnique();

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<PhoneLogin>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(entity => entity.PhoneNumber).HasMaxLength(18);
    }
}

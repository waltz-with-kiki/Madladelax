
using Madladelax.Domain.Authentication.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Authentication;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ConfigureBaseEntity();

        builder.Property(x => x.Role).ConfigureSmartEnumerationAsEnum();
        builder.Property(x => x.Nick).HasMaxLength(24);
    }
}

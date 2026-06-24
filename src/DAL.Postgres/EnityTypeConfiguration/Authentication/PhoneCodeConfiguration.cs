
using Madladelax.Domain.Authentication.PhoneCode;
using Madladelax.Domain.Authentication.Users.Login.Phone;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Authentication;

public sealed class PhoneCodeConfiguration : IEntityTypeConfiguration<PhoneCode>
{
    public void Configure(EntityTypeBuilder<PhoneCode> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasOne<PhoneLogin>()
            .WithMany()
            .HasForeignKey(entity => entity.PhoneLoginId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

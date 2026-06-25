
using Madladelax.Domain.Catalogs.Skins;
using Madladelax.Domain.Catalogs.Skins.Prices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Catalogs;

internal sealed class SkinConfiguration : IEntityTypeConfiguration<Skin>
{
    public void Configure(EntityTypeBuilder<Skin> builder)
    {
        builder.HasIndex(x => new { x.Name, x.Discipline }).IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Tag)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.Discipline).ConfigureSmartEnumerationAsEnum();

        builder.HasOne<Price>()
            .WithOne()
            .HasForeignKey<Price>(p => p.SkinId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

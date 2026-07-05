using Detecno.Bitacora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Detecno.Bitacora.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de EF Core para la entidad <see cref="SupportRequest"/>.
/// </summary>
public class SupportRequestConfiguration : IEntityTypeConfiguration<SupportRequest>
{
    public void Configure(EntityTypeBuilder<SupportRequest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Folio)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => x.Folio)
            .IsUnique();

        builder.Property(x => x.Requester)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Category)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }
}

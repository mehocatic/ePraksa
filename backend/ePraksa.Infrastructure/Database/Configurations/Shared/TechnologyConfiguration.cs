// Shared/TechnologyConfiguration.cs
using ePraksa.Domain.Entities.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Shared;

public class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    public void Configure(EntityTypeBuilder<Technology> b)
    {
        b.ToTable("technology");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("technology_id");
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(100);

        b.HasIndex(x => x.Name).IsUnique();
    }
}

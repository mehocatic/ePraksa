// Shared/CityConfiguration.cs
using ePraksa.Domain.Entities.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Shared;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> b)
    {
        b.ToTable("city");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("city_id");
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(100);

        b.HasIndex(x => x.Name).IsUnique();
    }
}

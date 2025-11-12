// Internships/CompanyProfileConfiguration.cs
using ePraksa.Domain.Entities.Companies;
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class CompanyProfileConfiguration : IEntityTypeConfiguration<CompanyProfile>
{
    public void Configure(EntityTypeBuilder<CompanyProfile> b)
    {
        b.ToTable("company_profile");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("profile_id");
        b.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(150);
        b.Property(x => x.Description).HasColumnName("description");
        b.Property(x => x.Website).HasColumnName("website").HasMaxLength(150);
        b.Property(x => x.CityId).HasColumnName("city_id");

        b.HasOne(x => x.User).WithOne()
            .HasForeignKey<CompanyProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.City).WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => x.UserId).IsUnique();
    }
}

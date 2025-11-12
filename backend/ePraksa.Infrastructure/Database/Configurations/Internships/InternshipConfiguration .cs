// Internships/InternshipConfiguration.cs
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class InternshipConfiguration : IEntityTypeConfiguration<Internship>
{
    public void Configure(EntityTypeBuilder<Internship> b)
    {
        b.ToTable("internship");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("internship_id");
        b.Property(x => x.CompanyId).HasColumnName("company_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(150);
        b.Property(x => x.Description).HasColumnName("description");
        b.Property(x => x.DurationMonths).HasColumnName("duration_months");
        b.Property(x => x.Location).HasColumnName("location").HasMaxLength(100);
        b.Property(x => x.DatePosted).HasColumnName("date_posted").HasDefaultValueSql("GETDATE()");
        b.Property(x => x.DateEnd).HasColumnName("date_end");
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);

        b.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

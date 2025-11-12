// Internships/InternshipTechnologyConfiguration.cs
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class InternshipTechnologyConfiguration : IEntityTypeConfiguration<InternshipTechnology>
{
    public void Configure(EntityTypeBuilder<InternshipTechnology> b)
    {
        b.ToTable("internship_technology");
        b.HasKey(x => new { x.InternshipId, x.TechnologyId });

        b.Property(x => x.InternshipId).HasColumnName("internship_id");
        b.Property(x => x.TechnologyId).HasColumnName("technology_id");

        b.HasOne(x => x.Internship).WithMany()
            .HasForeignKey(x => x.InternshipId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Technology).WithMany()
            .HasForeignKey(x => x.TechnologyId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

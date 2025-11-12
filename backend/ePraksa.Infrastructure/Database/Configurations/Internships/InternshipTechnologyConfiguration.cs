using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class InternshipTechnologyConfiguration : IEntityTypeConfiguration<InternshipTechnology>
{
    public void Configure(EntityTypeBuilder<InternshipTechnology> b)
    {
        b.ToTable("internship_technology");
        b.HasKey(x => x.Id);

        b.Property(x => x.InternshipId).HasColumnName("internship_id").IsRequired();
        b.Property(x => x.TechnologyId).HasColumnName("technology_id").IsRequired();

        b.HasOne(x => x.Internship)
            .WithMany(i => i.InternshipTechnologies)
            .HasForeignKey(x => x.InternshipId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Technology)
            .WithMany(t => t.InternshipTechnologies) 
            .HasForeignKey(x => x.TechnologyId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => new { x.InternshipId, x.TechnologyId }).IsUnique();
    }
}

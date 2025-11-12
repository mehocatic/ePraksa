// Students/StudentTechnologyConfiguration.cs
using ePraksa.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Students;

public class StudentTechnologyConfiguration : IEntityTypeConfiguration<StudentTechnology>
{
    public void Configure(EntityTypeBuilder<StudentTechnology> b)
    {
        b.ToTable("student_technology");
        b.HasKey(x => new { x.ProfileId, x.TechnologyId });

        b.Property(x => x.ProfileId).HasColumnName("profile_id");
        b.Property(x => x.TechnologyId).HasColumnName("technology_id");

        b.HasOne(x => x.Profile).WithMany()
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Technology).WithMany()
            .HasForeignKey(x => x.TechnologyId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

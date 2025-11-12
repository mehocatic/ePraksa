using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class StudentInternshipConfiguration : IEntityTypeConfiguration<StudentInternship>
{
    public void Configure(EntityTypeBuilder<StudentInternship> b)
    {
        b.ToTable("student_internship");
        b.HasKey(x => x.Id);

        b.Property(x => x.ProfileId).HasColumnName("profile_id").IsRequired();
        b.Property(x => x.InternshipId).HasColumnName("internship_id").IsRequired();
        b.Property(x => x.StatusId).HasColumnName("status_id");
        b.Property(x => x.ApplicationDate).HasColumnName("application_date")
            .HasDefaultValueSql("GETDATE()");
        b.Property(x => x.MotivationLetter).HasColumnName("motivation_letter");

        b.HasOne(x => x.Profile).WithMany()
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Internship)
            .WithMany(i => i.StudentInternships)
            .HasForeignKey(x => x.InternshipId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Status).WithMany()
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => new { x.ProfileId, x.InternshipId }).IsUnique();
    }
}

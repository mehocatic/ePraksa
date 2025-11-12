// Students/StudentEducationConfiguration.cs
using ePraksa.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Students;

public class StudentEducationConfiguration : IEntityTypeConfiguration<StudentEducation>
{
    public void Configure(EntityTypeBuilder<StudentEducation> b)
    {
        b.ToTable("student_education");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("education_id");
        b.Property(x => x.ProfileId).HasColumnName("profile_id").IsRequired();
        b.Property(x => x.Institution).HasColumnName("institution").IsRequired().HasMaxLength(150);
        b.Property(x => x.StudyProgram).HasColumnName("study_program").HasMaxLength(100);
        b.Property(x => x.StudyLevel).HasColumnName("study_level").HasMaxLength(50);
        b.Property(x => x.StartYear).HasColumnName("start_year");
        b.Property(x => x.EndYear).HasColumnName("end_year");

        b.HasOne(x => x.Profile).WithMany()
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

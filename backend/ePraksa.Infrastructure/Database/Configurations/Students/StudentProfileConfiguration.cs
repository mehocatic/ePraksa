// Students/StudentProfileConfiguration.cs
using ePraksa.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Students;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> b)
    {
        b.ToTable("student_profile");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("profile_id");
        b.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        b.Property(x => x.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(100);
        b.Property(x => x.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(100);
        b.Property(x => x.BirthDate).HasColumnName("birth_date");
        b.Property(x => x.Faculty).HasColumnName("faculty").HasMaxLength(150);
        b.Property(x => x.CityId).HasColumnName("city_id");

        b.HasOne(x => x.User).WithOne()
            .HasForeignKey<StudentProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.City).WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => x.UserId).IsUnique();
    }
}

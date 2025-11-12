// Internships/ReviewConfiguration.cs
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> b)
    {
        b.ToTable("review");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("review_id");
        b.Property(x => x.StudentInternshipId).HasColumnName("student_internship_id").IsRequired();
        b.Property(x => x.Rating).HasColumnName("rating").IsRequired();
        b.Property(x => x.Comment).HasColumnName("comment");
        b.Property(x => x.Date).HasColumnName("date").HasDefaultValueSql("GETDATE()");

        b.HasOne(x => x.StudentInternship).WithMany()
            .HasForeignKey(x => x.StudentInternshipId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

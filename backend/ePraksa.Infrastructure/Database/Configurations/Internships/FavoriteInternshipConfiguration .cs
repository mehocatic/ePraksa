// Internships/FavoriteInternshipConfiguration.cs
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class FavoriteInternshipConfiguration : IEntityTypeConfiguration<FavoriteInternship>
{
    public void Configure(EntityTypeBuilder<FavoriteInternship> b)
    {
        b.ToTable("favorite_internship");
        //b.HasKey(x => new { x.ProfileId, x.InternshipId });
        b.HasKey(x => x.Id); //primary key from Basentity

        b.Property(x => x.ProfileId).HasColumnName("profile_id");
        b.Property(x => x.InternshipId).HasColumnName("internship_id");
        b.Property(x => x.DateAdded).HasColumnName("date_added").HasDefaultValueSql("GETDATE()");

        b.HasOne(x => x.Profile).WithMany()
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Internship)
             .WithMany(i => i.FavoriteInternships)
            .HasForeignKey(x => x.InternshipId)
            .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => new { x.ProfileId, x.InternshipId }).IsUnique();
    }
}

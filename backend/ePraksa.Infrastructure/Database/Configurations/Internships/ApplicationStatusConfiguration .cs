// Internships/ApplicationStatusConfiguration.cs
using ePraksa.Domain.Entities.Internships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Internships;

public class ApplicationStatusConfiguration : IEntityTypeConfiguration<ApplicationStatus>
{
    public void Configure(EntityTypeBuilder<ApplicationStatus> b)
    {
        b.ToTable("application_status");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("status_id");
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(50);
    }
}

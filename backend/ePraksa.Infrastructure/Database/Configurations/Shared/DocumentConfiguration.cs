// Shared/DocumentConfiguration.cs
using ePraksa.Domain.Entities.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Shared;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> b)
    {
        b.ToTable("document");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("document_id");
        b.Property(x => x.ProfileId).HasColumnName("profile_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(150);
        b.Property(x => x.Path).HasColumnName("path").IsRequired().HasMaxLength(255);
        b.Property(x => x.UploadDate).HasColumnName("upload_date").HasDefaultValueSql("GETDATE()");

        b.HasOne(x => x.Profile).WithMany() // ako nemaš Profile.Documents kolekciju
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

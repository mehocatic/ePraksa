// Identity/UserConfiguration.cs
using ePraksa.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Identity;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("user"); 
        b.HasKey(x => x.Id);

        b.Property(x => x.Id).HasColumnName("user_id");
        b.Property(x => x.Email).HasColumnName("email").IsRequired().HasMaxLength(100);
        b.Property(x => x.PasswordHash).HasColumnName("password:hash").IsRequired();
        b.Property(x => x.RegistrationDate).HasColumnName("registration_date").HasDefaultValueSql("GETDATE()");
        b.Property(x => x.UserType).HasColumnName("user_type").IsRequired().HasMaxLength(20);
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);

        b.HasIndex(x => x.Email).IsUnique();
    }
}

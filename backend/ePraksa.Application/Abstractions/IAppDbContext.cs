using ePraksa.Domain.Entities.Companies;
using ePraksa.Domain.Entities.Shared;
using ePraksa.Domain.Entities.Students;

namespace ePraksa.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<User> Users { get; }
    DbSet<City> Cities { get; }
    DbSet<StudentProfile> StudentProfiles { get; }
    DbSet<StudentTechnology> StudentTechnologies { get; }
    DbSet<CompanyProfile> companyProfiles{ get; }
    DbSet<Document> Documents { get; }

    DbSet<StudentEducation> StudentEducations { get; }
    DbSet<Technology> Technologies { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
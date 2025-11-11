using ePraksa.Domain.Entities.Communication;
using ePraksa.Domain.Entities.Companies;
using ePraksa.Domain.Entities.Internships;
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
    DbSet<Document> Documents { get; }


    DbSet<StudentEducation> StudentEducations { get; }
    DbSet<Technology> Technologies { get; }
    DbSet<CompanyProfile> CompanyProfiles{ get; }
    DbSet<Internship> Internships { get; }
    DbSet<InternshipTechnology> InternshipTechnologies { get; }
    DbSet<ApplicationStatus> ApplicationStatuses { get; }
    DbSet<StudentInternship> StudentInternships{ get; }
    DbSet<FavoriteInternship> FavoriteInternships{ get; }
    DbSet<Review> Reviews{ get; }
    DbSet<ChatMessage> ChatMessages{ get; }
    DbSet<Notification> Notifications{ get; }


    Task<int> SaveChangesAsync(CancellationToken ct);
}
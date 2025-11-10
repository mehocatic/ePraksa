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
    DbSet<CompanyProfile> companyProfiles{ get; }
    DbSet<Internship> Internships { get; }
    DbSet<InternshipTechnology> internshipTechnologies { get; }
    DbSet<ApplicationStatus> applicationStatuses { get; }
    DbSet<StudentInternship> studentInternships{ get; }
    DbSet<FavoriteInternship> favoriteInternships{ get; }
    DbSet<Review> reviews{ get; }
    DbSet<ChatMessage> chatMessages{ get; }
    DbSet<Notification> notifications{ get; }


    Task<int> SaveChangesAsync(CancellationToken ct);
}
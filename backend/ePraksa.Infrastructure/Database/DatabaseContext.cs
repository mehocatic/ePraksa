using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Communication;
using ePraksa.Domain.Entities.Companies;
using ePraksa.Domain.Entities.Internships;
using ePraksa.Domain.Entities.Shared;
using ePraksa.Domain.Entities.Students;

namespace ePraksa.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<StudentEducation> StudentEducations => Set<StudentEducation>();
    public DbSet<StudentTechnology> StudentTechnologies => Set<StudentTechnology>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Technology> Technologies => Set<Technology>();

    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<Internship> Internships => Set<Internship>();
    public DbSet<InternshipTechnology> InternshipTechnologies => Set<InternshipTechnology>();
    public DbSet<ApplicationStatus> ApplicationStatuses => Set<ApplicationStatus>();
    public DbSet<StudentInternship> StudentInternships=> Set<StudentInternship>();
    public DbSet<FavoriteInternship> FavoriteInternships=> Set<FavoriteInternship>();
    public DbSet<Review> Reviews=> Set<Review>();
    public DbSet<ChatMessage> ChatMessages=> Set<ChatMessage>();
    public DbSet<Notification> Notifications=> Set<Notification>();
    

    
    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
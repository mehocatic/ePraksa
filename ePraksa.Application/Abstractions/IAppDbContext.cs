using ePraksa.Domain.Entities.Shared;

namespace ePraksa.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<User> Users { get; }
    DbSet<City> Cities { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
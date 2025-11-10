namespace ePraksa.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
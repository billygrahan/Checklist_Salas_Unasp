using Microsoft.EntityFrameworkCore;
using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Persistence;

public interface IAppDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<Room> Rooms { get; }
    DbSet<DailyChecklist> Checklists { get; }
    DbSet<RevokedToken> RevokedTokens { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

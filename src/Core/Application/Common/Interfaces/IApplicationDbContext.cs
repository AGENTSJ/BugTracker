using System.Threading;
using System.Threading.Tasks;
using BugTracker.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Core.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Bug> Bugs { get; }
    DbSet<Comment> Comments { get; }
    DbSet<BugStatusHistory> BugStatusHistories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

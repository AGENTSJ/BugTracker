using System.Reflection;
using BugTracker.Core.Application.Common.Interfaces;
using BugTracker.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Bug> Bugs => Set<Bug>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<BugStatusHistory> BugStatusHistories => Set<BugStatusHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BugTracker.Core.Application.Common.Interfaces;
using BugTracker.Core.Application.Common.Repositories;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Infrastructure.Persistence.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;

    public BaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

public class BugRepository : BaseRepository<Bug>, IBugRepository
{
    public BugRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Bug>> GetBugsAsync(BugStatus? status, BugPriority? priority, Guid? assignedTo)
    {
        var query = _context.Bugs
            .Include(b => b.AssignedUser)
            .Include(b => b.CreatedByUser)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(b => b.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(b => b.Priority == priority.Value);

        if (assignedTo.HasValue)
            query = query.Where(b => b.AssignedUserId == assignedTo.Value);

        return await query.ToListAsync();
    }
}

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}

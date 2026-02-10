using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;

namespace BugTracker.Core.Application.Common.Repositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}

public interface IBugRepository : IBaseRepository<Bug>
{
    Task<IEnumerable<Bug>> GetBugsAsync(BugStatus? status, BugPriority? priority, Guid? assignedTo);
}

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

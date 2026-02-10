using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;

namespace BugTracker.Core.Application.Common.Services;

public interface IAuthService
{
    Task<(string Token, User User)> RegisterAsync(string username, string email, string password, UserRole role);
    Task<(string Token, User User)> LoginAsync(string email, string password);
}

public interface IBugService
{
    Task<Bug> CreateBugAsync(string title, string description, BugPriority priority, Guid createdByUserId);
    Task UpdateBugStatusAsync(Guid bugId, BugStatus newStatus, Guid changedByUserId);
    Task AssignBugAsync(Guid bugId, Guid assignedToUserId, Guid assignedByUserId);
    Task<IEnumerable<Bug>> GetBugsAsync(BugStatus? status, BugPriority? priority, Guid? assignedTo);
    Task<Bug?> GetBugByIdAsync(Guid id);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
}

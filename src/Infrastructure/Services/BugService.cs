using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BugTracker.Core.Application.Common.Repositories;
using BugTracker.Core.Application.Common.Services;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;

namespace BugTracker.Infrastructure.Services;

public class BugService : IBugService
{
    private readonly IBugRepository _bugRepository;
    private readonly IBaseRepository<BugStatusHistory> _historyRepository;

    public BugService(IBugRepository bugRepository, IBaseRepository<BugStatusHistory> historyRepository)
    {
        _bugRepository = bugRepository;
        _historyRepository = historyRepository;
    }

    public async Task<Bug> CreateBugAsync(string title, string description, BugPriority priority, Guid createdByUserId)
    {
        var bug = new Bug
        {
            Title = title,
            Description = description,
            Priority = priority,
            Status = BugStatus.Open,
            CreatedByUserId = createdByUserId
        };

        return await _bugRepository.AddAsync(bug);
    }

    public async Task UpdateBugStatusAsync(Guid bugId, BugStatus newStatus, Guid changedByUserId)
    {
        var bug = await _bugRepository.GetByIdAsync(bugId);
        if (bug == null) throw new Exception("Bug not found");

        if (!IsValidStatusTransition(bug.Status, newStatus))
            throw new Exception($"Invalid status transition from {bug.Status} to {newStatus}");

        var oldStatus = bug.Status;
        bug.Status = newStatus;
        bug.UpdatedAt = DateTime.UtcNow;

        await _bugRepository.UpdateAsync(bug);

        // Record History
        var history = new BugStatusHistory
        {
            BugId = bug.Id,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            CreatedAt = DateTime.UtcNow
        };
        await _historyRepository.AddAsync(history);
    }

    public async Task AssignBugAsync(Guid bugId, Guid assignedToUserId, Guid assignedByUserId)
    {
        var bug = await _bugRepository.GetByIdAsync(bugId);
        if (bug == null) throw new Exception("Bug not found");

        bug.AssignedUserId = assignedToUserId;
        bug.UpdatedAt = DateTime.UtcNow;

        await _bugRepository.UpdateAsync(bug);
    }

    public async Task<IEnumerable<Bug>> GetBugsAsync(BugStatus? status, BugPriority? priority, Guid? assignedTo)
    {
        return await _bugRepository.GetBugsAsync(status, priority, assignedTo);
    }

    public async Task<Bug?> GetBugByIdAsync(Guid id)
    {
        return await _bugRepository.GetByIdAsync(id);
    }

    private bool IsValidStatusTransition(BugStatus current, BugStatus next)
    {
        if (current == next) return true;

        return (current, next) switch
        {
            (BugStatus.Open, BugStatus.InProgress) => true,
            (BugStatus.InProgress, BugStatus.InReview) => true,
            (BugStatus.InReview, BugStatus.Resolved) => true,
            (BugStatus.InReview, BugStatus.InProgress) => true, // Rejected, back to work
            (BugStatus.Resolved, BugStatus.Closed) => true,
            (BugStatus.Resolved, BugStatus.Reopened) => true,
            (BugStatus.Closed, BugStatus.Reopened) => true,
            _ => false
        };
    }
}

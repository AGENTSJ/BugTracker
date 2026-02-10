using System;
using System.Collections.Generic;
using BugTracker.Core.Domain.Enums;

namespace BugTracker.Core.Domain.Entities;

public class Bug : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BugPriority Priority { get; set; }
    public BugStatus Status { get; set; }

    public Guid? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<BugStatusHistory> StatusHistory { get; set; } = new List<BugStatusHistory>();
}

public class Comment : BaseEntity
{
    public Guid BugId { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public User? User { get; set; }
}

public class BugStatusHistory : BaseEntity
{
    public Guid BugId { get; set; }
    public BugStatus OldStatus { get; set; }
    public BugStatus NewStatus { get; set; }
    public Guid ChangedByUserId { get; set; }
    public User? ChangedByUser { get; set; }
}

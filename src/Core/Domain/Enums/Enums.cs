using System;

namespace BugTracker.Core.Domain.Enums;

public enum UserRole
{
    Admin,
    Developer,
    Reporter
}

public enum BugPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum BugStatus
{
    Open,
    InProgress,
    InReview,
    Resolved,
    Closed,
    Reopened
}

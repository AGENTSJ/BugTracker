using System;
using System.Collections.Generic;
using BugTracker.Core.Domain.Enums;

namespace BugTracker.Core.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    // Navigation properties can be added here if needed for EF Core, 
    // but often kept minimal to avoid circular references in serialization unless carefully managed.
    // However, for Domain purity, we can have collections.
}

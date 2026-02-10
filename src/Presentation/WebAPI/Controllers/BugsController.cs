using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BugTracker.Core.Application.Common.Services;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Presentation.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BugsController : ControllerBase
{
    private readonly IBugService _bugService;

    public BugsController(IBugService bugService)
    {
        _bugService = bugService;
    }

    [HttpGet]
    public async Task<IActionResult> GetBugs([FromQuery] BugStatus? status, [FromQuery] BugPriority? priority, [FromQuery] Guid? assignedTo)
    {
        var bugs = await _bugService.GetBugsAsync(status, priority, assignedTo);
        return Ok(bugs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBug(Guid id)
    {
        var bug = await _bugService.GetBugByIdAsync(id);
        if (bug == null) return NotFound();
        return Ok(bug);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBug(CreateBugRequest request)
    {
        // In real app, get UserId from Claims
        // For simplicity reusing a quick guid or implementing ICurrentUserService
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        
        // If guid is empty (e.g. testing without proper claim setup), fallback or throw. 
        // Assuming strict auth here.

        var bug = await _bugService.CreateBugAsync(request.Title, request.Description, request.Priority, userId);
        return CreatedAtAction(nameof(GetBug), new { id = bug.Id }, bug);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
            await _bugService.UpdateBugStatusAsync(id, request.Status, userId);
            return NoContent();
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/assign")]
    public async Task<IActionResult> AssignBug(Guid id, AssignBugRequest request)
    {
        // Check role here or via [Authorize(Roles = "Admin,Developer")]
        try
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
            await _bugService.AssignBugAsync(id, request.AssignedToUserId, userId);
            return NoContent();
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record CreateBugRequest(string Title, string Description, BugPriority Priority);
public record UpdateStatusRequest(BugStatus Status);
public record AssignBugRequest(Guid AssignedToUserId);

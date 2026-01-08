using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nadra.API.Models;
using Nadra.API.Models.Data;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Create Citizen
    [HttpPost("citizen")]
    public async Task<IActionResult> CreateCitizen(Citizen citizen)
    {
        if (_context.Citizens.Any(c => c.CNIC == citizen.CNIC))
            return BadRequest("CNIC already exists");

        citizen.CreatedDate = DateTime.Now;
        _context.Citizens.Add(citizen);
        await _context.SaveChangesAsync();

        return Ok(citizen);
    }

    // View All Citizens
    [HttpGet("citizens")]
    public async Task<IActionResult> GetCitizens()
    {
        return Ok(await _context.Citizens.ToListAsync());
    }

    // View Update Requests
    [HttpGet("update-requests")]
    public async Task<IActionResult> GetUpdateRequests()
    {
        return Ok(await _context.CitizenUpdateRequests.ToListAsync());
    }

    // Approve Update Request
    [HttpPut("approve-request/{id}")]
    public async Task<IActionResult> ApproveRequest(int id)
    {
        var request = await _context.CitizenUpdateRequests.FindAsync(id);
        if (request == null) return NotFound();

        var citizen = await _context.Citizens.FindAsync(request.CitizenId);
        if (citizen == null) return NotFound();

        // Apply approved update (simple reflection)
        var property = citizen.GetType().GetProperty(request.RequestedField);
        if (property != null)
            property.SetValue(citizen, request.NewValue);

        request.Status = "Approved";
        await _context.SaveChangesAsync();

        return Ok("Request approved");
    }

    // Reject Update Request
    [HttpPut("reject-request/{id}")]
    public async Task<IActionResult> RejectRequest(int id)
    {
        var request = await _context.CitizenUpdateRequests.FindAsync(id);
        if (request == null) return NotFound();

        request.Status = "Rejected";
        await _context.SaveChangesAsync();

        return Ok("Request rejected");
    }
}

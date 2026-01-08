using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nadra.API.Models;
using Nadra.API.Models.Data;

[Authorize(Roles = "DepartmentOfficer")]
[ApiController]
[Route("api/department")]
public class DepartmentController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DepartmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Verify Citizen by CNIC
    [HttpGet("verify/{cnic}")]
    public async Task<IActionResult> VerifyCitizen(string cnic)
    {
        var citizen = await _context.Citizens
            .FirstOrDefaultAsync(c => c.CNIC == cnic);

        if (citizen == null)
            return NotFound("Citizen not found");

        return Ok(citizen);
    }

    // Submit Update Request
    [HttpPost("update-request")]
    public async Task<IActionResult> SubmitUpdateRequest(CitizenUpdateRequest request)
    {
        request.Status = "Pending";
        request.RequestedDate = DateTime.Now;

        _context.CitizenUpdateRequests.Add(request);
        await _context.SaveChangesAsync();

        return Ok("Update request submitted");
    }

    // Track Update Requests
    [HttpGet("my-requests/{departmentId}")]
    public async Task<IActionResult> MyRequests(int departmentId)
    {
        var requests = await _context.CitizenUpdateRequests
            .Where(r => r.RequestedByDepartmentId == departmentId)
            .ToListAsync();

        return Ok(requests);
    }
}

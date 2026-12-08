using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.AspNetCore.Authorization;

namespace EngagementCitoyen.Backend.Controllers;

[Authorize(Policy = "AdministrationComplete")]
[ApiController]
[Route("api/audit")]
[Route("api/auditlogs")]
[Route("api/logsaudit")]
public class LogsAuditController : ControllerBase
{
    private readonly AppDbContext _context;

    public LogsAuditController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/audit (ou api/auditlogs / api/logsaudit)
    // Section 5 : Consultation des logs d'audit des actions critiques
    [HttpGet]
    [ProducesResponseType(typeof(List<LogAudit>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _context.LogsAudit
            .AsNoTracking()
            .OrderByDescending(l => l.DateAction)
            .Take(100)
            .ToListAsync();

        return Ok(logs);
    }
}

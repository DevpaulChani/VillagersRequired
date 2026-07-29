using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VillagersRequired.Data;

namespace VillagersRequired.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CivilizationController : ControllerBase
{
    private VillagersRequiredDbContext _dbContext;

    public CivilizationController(VillagersRequiredDbContext context)
    {
        _dbContext = context;
    }

    // Id order, not alphabetical — keeps Generic first, matching the client's civ constants.
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_dbContext.Civilizations.OrderBy(c => c.Id).ToList());
    }
}

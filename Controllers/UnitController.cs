using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VillagersRequired.Data;

namespace VillagersRequired.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UnitController : ControllerBase
{
    private VillagersRequiredDbContext _dbContext;

    public UnitController(VillagersRequiredDbContext context)
    {
        _dbContext = context;
    }

    // No Include on UnitCategory — each unit carries UnitCategoryId and the
    // client groups against /api/unitcategory. Keeps the payload flat.
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_dbContext.Units.OrderBy(u => u.Id).ToList());
    }
}

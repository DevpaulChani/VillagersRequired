using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VillagersRequired.Data;

namespace VillagersRequired.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UnitCategoryController : ControllerBase
{
    private VillagersRequiredDbContext _dbContext;

    public UnitCategoryController(VillagersRequiredDbContext context)
    {
        _dbContext = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_dbContext.UnitCategories.OrderBy(uc => uc.Id).ToList());
    }
}

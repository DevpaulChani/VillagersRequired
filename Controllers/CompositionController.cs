using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillagersRequired.Data;
using VillagersRequired.Models;
using VillagersRequired.Models.DTOs;

namespace VillagersRequired.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompositionController : ControllerBase
{
    private VillagersRequiredDbContext _dbContext;

    // The MVP has no building counts, but the column is non-nullable, so saves
    // write this fixed value. Restoring the feature means taking it off the DTO.
    private const int DefaultBuildingCount = 1;

    public CompositionController(VillagersRequiredDbContext context)
    {
        _dbContext = context;
    }

    // claims -> IdentityUserId -> UserProfile.Id
    private int? CurrentUserProfileId()
    {
        string identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return _dbContext.UserProfiles
            .Where(up => up.IdentityUserId == identityUserId)
            .Select(up => (int?)up.Id)
            .SingleOrDefault();
    }

    // Without this an unknown id reaches the database and comes back as an FK
    // violation, which surfaces to the client as a 500 rather than a 400.
    private bool CivilizationExists(int civilizationId)
    {
        return _dbContext.Civilizations.Any(c => c.Id == civilizationId);
    }

    private Composition GetOwned(int id, int profileId)
    {
        return _dbContext.Compositions
            .Include(c => c.Civilization)
            .Include(c => c.CompositionUnits)
                .ThenInclude(cu => cu.Unit)
            .SingleOrDefault(c => c.Id == id && c.UserProfileId == profileId);
    }

    [HttpGet]
    public IActionResult Get()
    {
        int? profileId = CurrentUserProfileId();
        if (profileId == null)
        {
            return Unauthorized();
        }

        return Ok(_dbContext.Compositions
            .Include(c => c.Civilization)
            .Include(c => c.CompositionUnits)
                .ThenInclude(cu => cu.Unit)
            .Where(c => c.UserProfileId == profileId)
            .OrderBy(c => c.Name)
            .ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        int? profileId = CurrentUserProfileId();
        if (profileId == null)
        {
            return Unauthorized();
        }

        Composition composition = GetOwned(id, (int)profileId);
        // 404 rather than 403 for someone else's comp — don't confirm it exists
        if (composition == null)
        {
            return NotFound();
        }

        return Ok(composition);
    }

    [HttpPost]
    public IActionResult Post(CompositionSaveDTO dto)
    {
        int? profileId = CurrentUserProfileId();
        if (profileId == null)
        {
            return Unauthorized();
        }

        if (!CivilizationExists(dto.CivilizationId))
        {
            return BadRequest("Unknown civilization.");
        }

        Composition composition = new Composition
        {
            Name = dto.Name,
            CivilizationId = dto.CivilizationId,
            UserProfileId = (int)profileId,
            CompositionUnits = (dto.CompositionUnits ?? [])
                .Select(cu => new CompositionUnit
                {
                    UnitId = cu.UnitId,
                    BuildingCount = DefaultBuildingCount
                })
                .ToList()
        };

        _dbContext.Compositions.Add(composition);
        _dbContext.SaveChanges();

        // re-query so Civilization and Unit navigations come back populated
        return Created(
            $"/api/composition/{composition.Id}",
            GetOwned(composition.Id, (int)profileId));
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, CompositionSaveDTO dto)
    {
        int? profileId = CurrentUserProfileId();
        if (profileId == null)
        {
            return Unauthorized();
        }

        if (!CivilizationExists(dto.CivilizationId))
        {
            return BadRequest("Unknown civilization.");
        }

        Composition composition = _dbContext.Compositions
            .Include(c => c.CompositionUnits)
            .SingleOrDefault(c => c.Id == id && c.UserProfileId == profileId);

        if (composition == null)
        {
            return NotFound();
        }

        composition.Name = dto.Name;
        composition.CivilizationId = dto.CivilizationId;

        // replace the unit rows wholesale rather than diffing them
        _dbContext.CompositionUnits.RemoveRange(composition.CompositionUnits);
        foreach (CompositionUnitSaveDTO cu in dto.CompositionUnits ?? [])
        {
            _dbContext.CompositionUnits.Add(new CompositionUnit
            {
                CompositionId = id,
                UnitId = cu.UnitId,
                BuildingCount = DefaultBuildingCount
            });
        }

        _dbContext.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        int? profileId = CurrentUserProfileId();
        if (profileId == null)
        {
            return Unauthorized();
        }

        Composition composition = _dbContext.Compositions
            .SingleOrDefault(c => c.Id == id && c.UserProfileId == profileId);

        if (composition == null)
        {
            return NotFound();
        }

        // CompositionUnit rows go with it — the FK is ON DELETE CASCADE
        _dbContext.Compositions.Remove(composition);
        _dbContext.SaveChanges();

        return NoContent();
    }
}

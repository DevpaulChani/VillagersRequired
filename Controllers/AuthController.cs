using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VillagersRequired.Data;
using VillagersRequired.Models;
using VillagersRequired.Models.DTOs;

namespace VillagersRequired.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private VillagersRequiredDbContext _dbContext;
    private UserManager<IdentityUser> _userManager;

    public AuthController(VillagersRequiredDbContext context, UserManager<IdentityUser> userManager)
    {
        _dbContext = context;
        _userManager = userManager;
    }

[HttpPost("login")]
public async Task<IActionResult> Login([FromHeader(Name = "Authorization")] string authHeader)
    {
        try
        {
            string encodedCreds = authHeader.Substring(6).Trim();
            string creds = Encoding
                .GetEncoding("iso-8859-1")
                .GetString(Convert.FromBase64String(encodedCreds));

            int separator = creds.IndexOf(':');
            string email = creds.Substring(0, separator);
            string password = creds.Substring(separator + 1);

            // FindByEmailAsync matches on NormalizedEmail. Querying Users by the
            // raw Email column instead is case-sensitive on Postgres, so a
            // capitalised first letter reads as a wrong password.
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Unauthorized();
            }

            var hasher = new PasswordHasher<IdentityUser>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized();
            }

            var identity = new ClaimsIdentity(IdentityConstants.ApplicationScheme);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));
            identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));

            var userRoles = _dbContext.UserRoles.Where(ur => ur.UserId == user.Id).ToList();
            foreach (var userRole in userRoles)
            {
                var role = _dbContext.Roles.FirstOrDefault(r => r.Id == userRole.RoleId);
                identity.AddClaim(new Claim(ClaimTypes.Role, role.Name));
            }

await HttpContext.SignInAsync(
    IdentityConstants.ApplicationScheme,
    new ClaimsPrincipal(identity));

            return Ok();
        }
        catch (Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpGet("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        return Ok();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegistrationDTO registration)
    {
        var user = new IdentityUser
        {
            UserName = registration.UserName,
            Email = registration.Email
        };

        IdentityResult passwordResult = await _userManager.CreateAsync(user, registration.Password);
        if (!passwordResult.Succeeded)
        {
            return BadRequest(passwordResult.Errors);
        }

        _dbContext.UserProfiles.Add(new UserProfile
        {
            FirstName = registration.FirstName,
            LastName = registration.LastName,
            IdentityUserId = user.Id
        });
        _dbContext.SaveChanges();

        var identity = new ClaimsIdentity(IdentityConstants.ApplicationScheme);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));
        identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));

        await HttpContext.SignInAsync(
            IdentityConstants.ApplicationScheme,
            new ClaimsPrincipal(identity));

        return Ok();
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var profile = _dbContext.UserProfiles.SingleOrDefault(up => up.IdentityUserId == identityUserId);
        if (profile == null)
        {
            return NotFound();
        }

        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new
        {
            profile.Id,
            profile.FirstName,
            profile.LastName,
            profile.IdentityUserId,
            Email = User.FindFirstValue(ClaimTypes.Email),
            Roles = roles
        });
    }
}

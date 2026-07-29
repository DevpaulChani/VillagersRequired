using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VillagersRequired.Models;

namespace VillagersRequired.Data;

public class VillagersRequiredDbContext : IdentityDbContext<IdentityUser>
{
    private readonly IConfiguration _configuration;

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Civilization> Civilizations { get; set; }
    public DbSet<UnitCategory> UnitCategories { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<Composition> Compositions { get; set; }
    public DbSet<CompositionUnit> CompositionUnits { get; set; }

    public VillagersRequiredDbContext(
        DbContextOptions<VillagersRequiredDbContext> context,
        IConfiguration config) : base(context)
    {
        _configuration = config;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Id = "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
            Name = "Admin",
            // must be upper-case — RoleManager uppercases its input and matches
            // this column exactly, so a lower-case value is never found
            NormalizedName = "ADMIN"
        });

        modelBuilder.Entity<IdentityUser>().HasData(new IdentityUser
        {
            Id = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
            UserName = "Administrator",
            NormalizedUserName = "ADMINISTRATOR",
            Email = "admina@strator.comx",
            NormalizedEmail = "ADMINA@STRATOR.COMX",
            EmailConfirmed = true,
            SecurityStamp = "6f9619ff-8b86-d011-b42d-00c04fc964ff",
            ConcurrencyStamp = "9b4d2c7e-1f3a-4e5b-8c6d-2a1b3c4d5e6f",
            PasswordHash = new PasswordHasher<IdentityUser>()
                .HashPassword(null, _configuration["AdminPassword"])
        });

        modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
        {
            RoleId = "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
            UserId = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f"
        });

        modelBuilder.Entity<UserProfile>().HasData(new UserProfile
        {
            Id = 1,
            IdentityUserId = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
            FirstName = "Admina",
            LastName = "Strator"
        });

        modelBuilder.Entity<UnitCategory>().HasData(GameDataSeed.UnitCategories);
        modelBuilder.Entity<Civilization>().HasData(GameDataSeed.Civilizations);
        modelBuilder.Entity<Unit>().HasData(GameDataSeed.Units);
    }
}
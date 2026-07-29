using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VillagersRequired.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// serializer can't handle Composition -> CompositionUnit -> Composition cycles.
// This has to hang off AddControllers: ConfigureHttpJsonOptions only reaches
// minimal-API results, not what ControllerBase.Ok() serializes with.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddNpgsql<VillagersRequiredDbContext>(
    builder.Configuration["VillagersRequiredDbConnectionString"]);

builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<VillagersRequiredDbContext>()
    .AddSignInManager();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
    .AddIdentityCookies();
// API client, not a server-rendered app — status codes, not redirects
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// The Vite dev proxy talks to the API over plain http on 5199. If the https
// launch profile is running, this middleware answers those requests with a 307
// to 7091 — which the proxy hands back to the browser as a cross-origin call
// against an untrusted dev certificate. Skipping it in development keeps the
// proxy working whichever profile is used.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

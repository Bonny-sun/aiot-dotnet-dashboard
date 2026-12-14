using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using AiotDashboard.Api.Data;
using AiotDashboard.Api.Services;
using AiotDashboard.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// Database — read-only connection to esp32_1's existing Supabase/Postgres.
// Connection string comes ONLY from the environment (ConnectionStrings__Default),
// never from a committed appsettings file. Use the `powerbi_reader` role
// (esp32_1's sql/14_powerbi_reporting_role.sql) — a plain member of
// `anon` with no privileges of its own, same least-privilege pattern the
// esp32_1 project already uses for external BI tools.
// ---------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Missing ConnectionStrings:Default. Set the ConnectionStrings__Default " +
        "environment variable (see README.md) — this API refuses to start without it " +
        "rather than silently falling back to some default.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
           .UseSnakeCaseNamingConvention());

// ---------------------------------------------------------------------
// Services (Controller -> Service -> DbContext; controllers never touch
// EF Core directly, so adding new endpoints later doesn't mean touching
// existing ones).
// ---------------------------------------------------------------------
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<ITelemetryService, TelemetryService>();
builder.Services.AddScoped<IAnomalyService, AnomalyService>();

// ---------------------------------------------------------------------
// CORS — explicit allow-list only, read from the environment
// (comma-separated ALLOWED_ORIGINS). No wildcard "*": this API serves
// one specific Vue frontend, not the public web.
// ---------------------------------------------------------------------
const string CorsPolicyName = "FrontendOnly";
var allowedOrigins = (Environment.GetEnvironmentVariable("ALLOWED_ORIGINS") ?? "http://localhost:5173")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .WithMethods("GET"));
});

// ---------------------------------------------------------------------
// Rate limiting — this is a public read-only demo endpoint with no auth
// in front of it; a fixed per-IP window keeps one client from hammering
// the (shared, free-tier) database behind it.
// ---------------------------------------------------------------------
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 60,
                Window = TimeSpan.FromMinutes(1),
            }));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------------------------------------------------------------------
// Error handling — in Development, show the real exception (useful while
// building); in Production, return a generic message so a stack trace
// (file paths, query text, etc.) never reaches a client.
// ---------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { message = "Internal server error." });
        });
    });
}

app.UseCors(CorsPolicyName);
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();

// ---------------------------------------------------------------------
// Serve the built Vue app from wwwroot (see Dockerfile) and fall back to
// index.html for any route that isn't an API route, so Vue Router's
// history-mode client-side routing works on a hard refresh / deep link.
// ---------------------------------------------------------------------
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();

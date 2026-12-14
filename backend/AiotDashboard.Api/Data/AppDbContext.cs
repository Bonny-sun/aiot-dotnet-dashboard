using Microsoft.EntityFrameworkCore;
using AiotDashboard.Api.Models;

namespace AiotDashboard.Api.Data;

/// <summary>
/// Read-only view onto esp32_1's existing Supabase/Postgres database.
/// This project never writes here — it connects as the `powerbi_reader`
/// role (sql/14_powerbi_reporting_role.sql in esp32_1), which is a plain
/// member of `anon` with no privileges of its own, so it can see exactly
/// what the public dashboard's anon key can see and nothing more. A bug
/// in this API can leak data it's not supposed to read; it can't corrupt
/// anything, because the role it connects as has no write grants at all.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Telemetry> Telemetry => Set<Telemetry>();
    public DbSet<Anomaly> Anomalies => Set<Anomaly>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(e =>
        {
            e.ToTable("aqua_devices");
            e.HasKey(d => d.DeviceId);
        });

        modelBuilder.Entity<Telemetry>(e =>
        {
            e.ToTable("aqua_telemetry");
            e.HasKey(t => t.Id);
        });

        modelBuilder.Entity<Anomaly>(e =>
        {
            e.ToTable("aqua_anomalies");
            e.HasKey(a => a.Id);
        });
    }
}

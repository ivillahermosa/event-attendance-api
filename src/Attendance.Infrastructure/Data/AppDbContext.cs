using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> dbOptions)
    : BaseDbContext<AppDbContext>(dbOptions)
{
    public DbSet<Domain.Entities.Attendance.Attendance> Attendance { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}

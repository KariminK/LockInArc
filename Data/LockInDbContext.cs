using Microsoft.EntityFrameworkCore;

class LockInDbContext : DbContext
{
    public LockInDbContext(DbContextOptions<LockInDbContext> options) : base(options) { }

    public DbSet<TrainingPlan> TrainingPlans { get; set; }
}
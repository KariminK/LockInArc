using Microsoft.EntityFrameworkCore;

class LockInDbContext : DbContext
{
    public LockInDbContext(DbContextOptions<LockInDbContext> options) : base(options) { }
}
using Microsoft.EntityFrameworkCore;

namespace DbTest.Infrastructure.EfCore.Context;

public class DbTestContext(DbContextOptions<DbTestContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DbTestContext).Assembly);
    }
}
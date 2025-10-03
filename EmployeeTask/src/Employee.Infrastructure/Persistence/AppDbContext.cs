using Employee.Domain.Entities;
using Employee.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Employee.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<EmployeeItem> Employees { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EmployeeConfigurations());
    }
}
using Microsoft.EntityFrameworkCore;
using RestaurantTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantTask.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Restaurant> Restaurants { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    base.OnModelCreating(modelBuilder);
    //    modelBuilder.ApplyConfiguration(new EmployeeConfigurations());
    //}
}

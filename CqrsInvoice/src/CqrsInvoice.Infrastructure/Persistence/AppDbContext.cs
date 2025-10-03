using CqrsInvoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsInvoice.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Invoice> Invoices { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
}
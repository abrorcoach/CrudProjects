using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee.Infrastructure.Persistence.Configurations;

public class EmployeeConfigurations : IEntityTypeConfiguration<EmployeeItem>
{
    public void Configure(EntityTypeBuilder<EmployeeItem> builder)
    {
        builder.ToTable("Employee");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FirstName).IsRequired();
        builder.Property(e => e.LastName).IsRequired();
        builder.Property(e => e.Position).IsRequired();
        builder.Property(e => e.Department).IsRequired();
        builder.Property(e => e.Salary).IsRequired();
        builder.Property(e => e.HireDate).IsRequired();
        builder.Property(e => e.Email).IsRequired();
        builder.Property(e => e.PhoneNumber).IsRequired();
        builder.Property(e => e.IsActive).IsRequired();

    }
}


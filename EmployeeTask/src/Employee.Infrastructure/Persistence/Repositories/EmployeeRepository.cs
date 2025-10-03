using Employee.Application.Interfaces;
using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.Infrastructure.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _appDbContext;

    public EmployeeRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public void Delete(EmployeeItem employee)
    {
       _appDbContext.Employees.Remove(employee);
    }

    public async Task InsertAsync(EmployeeItem employee)
    {
       await _appDbContext.Employees.AddAsync(employee);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _appDbContext.SaveChangesAsync();
    }

    public async Task<ICollection<EmployeeItem>> SelectAllAsync()
    {
        var emp = await _appDbContext.Employees.ToListAsync();
        return emp;
    }

    public async Task<EmployeeItem?> SelectByIdAsync(long employeeId)
    {
        var employee = await _appDbContext.Employees
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        return employee;
    }

    public void Update(EmployeeItem employee)
    {
        _appDbContext.Employees.Update(employee);
    }
}

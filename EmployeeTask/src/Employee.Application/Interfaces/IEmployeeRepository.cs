
using Employee.Domain.Entities;

namespace Employee.Application.Interfaces;

public interface IEmployeeRepository
{
    Task InsertAsync(EmployeeItem employee);
    void Update(EmployeeItem employee);
    void Delete(EmployeeItem employee);
    Task<EmployeeItem?> SelectByIdAsync(long employeeId);
    Task<ICollection<EmployeeItem>> SelectAllAsync();
    Task<int> SaveChangesAsync();

}

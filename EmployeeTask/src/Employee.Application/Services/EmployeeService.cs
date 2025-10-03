using Employee.Application.Dtos;
using Employee.Application.Interfaces;
using Employee.Domain.Entities;

namespace Employee.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<int> AddAsync(EmployeeCreateDto employeeCreateDto)
    {
        var employee = new EmployeeItem
        {
            FirstName = employeeCreateDto.FirstName,
            LastName = employeeCreateDto.LastName,
            Position = employeeCreateDto.Position,
            Department = employeeCreateDto.Department,
            Salary = employeeCreateDto.Salary,
            HireDate = DateTime.UtcNow,
            Email = employeeCreateDto.Email,
            PhoneNumber = employeeCreateDto.PhoneNumber,
        };

        await _employeeRepository.InsertAsync(employee);
        await _employeeRepository.SaveChangesAsync();
        return employee.Id; 
    }

    public async Task DeleteAsync(int employeeId)
    {
        var employee = await _employeeRepository.SelectByIdAsync(employeeId);
        if(employee == null)
        {
            throw new Exception($"Employee with ID {employeeId} not found to delete.");
        }

        _employeeRepository.Delete(employee);
        await _employeeRepository.SaveChangesAsync();
    }

    public async Task<ICollection<EmployeeGetDto>> GetAllAsync()
    {
        var employee = await _employeeRepository.SelectAllAsync();
        var employeeDtos = employee.Select(e => new EmployeeGetDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Position= e.Position,
            Department = e.Department,
            Salary = e.Salary,
            HireDate = e.HireDate,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            IsActive = e.IsActive,
        }).ToList();

        return employeeDtos;
    }

    public async Task<EmployeeGetDto> GetByIdAsync(int employeeId)
    {
        var employee = await _employeeRepository.SelectByIdAsync(employeeId);
        if(employee == null)
        {
            throw new Exception($"Employee with ID {employeeId} not found.");
        }

        var employeeDto = new EmployeeGetDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Position = employee.Position,
            Department = employee.Department,
            Salary = employee.Salary,
            HireDate = employee.HireDate,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            IsActive = employee.IsActive,
        };

        return employeeDto;
    }

    public async Task UpdateAsync(int employeeId, EmployeeUpdateDto employeeUpdateDto)
    {
        var employee = await _employeeRepository.SelectByIdAsync(employeeId);
        if(employee == null)
        {
            throw new Exception($"Employee with ID {employeeId} not found to update");
        }

        employee.FirstName = employeeUpdateDto.FirstName;
        employee.LastName = employeeUpdateDto.LastName;
        employee.Position = employeeUpdateDto.Position;
        employee.Department = employeeUpdateDto.Department;
        employee.Salary = employeeUpdateDto.Salary;
        employee.Email = employeeUpdateDto.Email;
        employee.PhoneNumber = employeeUpdateDto.PhoneNumber;
        employee.IsActive = employeeUpdateDto.IsActive;

        _employeeRepository.Update(employee);
        await _employeeRepository.SaveChangesAsync();   

    }
}

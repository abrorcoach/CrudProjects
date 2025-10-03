namespace Employee.Application.Dtos;

public class EmployeeCreateDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }
    public DateTime HireDate { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
}

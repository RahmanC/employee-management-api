namespace EmployeeManagementAPI.DTOs;

public class CreateEmployeeDto
{
    public string FullName { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }
}
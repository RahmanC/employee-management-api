using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Interfaces;

public interface IEmployeeService
{
    List<Employee> GetAllEmployees();

    Employee GetEmployeeById(int id);

    List<Employee> GetEmployeesByDepartment(string department);
    
    List<Employee> GetEmployeesBySalaryAboveAnAmount(double amount);

    int GetEmployeeCount();
    
    Employee CreateEmployee(CreateEmployeeDto request);
    
    Employee UpdateEmployee(int id, CreateEmployeeDto request);
    
    bool DeleteEmployee(int id);
}
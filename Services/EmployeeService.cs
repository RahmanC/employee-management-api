using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services;

public class EmployeeService : IEmployeeService
{
    public List<Employee> GetAllEmployees()
    {
        return EmployeeData.Employees;
    }

    public Employee GetEmployeeById(int id)
    {
        var employee = EmployeeData.Employees.FirstOrDefault(x => x.Id == id);
        return employee;
    }

    public List<Employee> GetEmployeesByDepartment(string department)
    {
        var employees = EmployeeData.Employees.FindAll(x => x.Department.ToLower() == department.ToLower());
        return employees;
    }

    public List<Employee> GetEmployeesBySalaryAboveAnAmount(double amount)
    {
        var employees = EmployeeData.Employees.FindAll(x => x.Salary > amount);
        return employees;
    }

    public int GetEmployeeCount()
    {
        return EmployeeData.Employees.Count;
    }


    public Employee CreateEmployee(CreateEmployeeDto request)
    {
        var newEmployee = new Employee
        {
            Id = EmployeeData.Employees.Count + 1,
            FullName = request.FullName,
            Salary = request.Salary,
            Department = request.Department
        };
        EmployeeData.Employees.Add(newEmployee);
        return newEmployee;
    }

    public Employee UpdateEmployee(int id, CreateEmployeeDto request)
    {
        var employee = EmployeeData.Employees.FirstOrDefault(x => x.Id == id);
        if (employee == null)
        {
            return null;
        }
        employee.FullName = request.FullName;
        employee.Department = request.Department;
        employee.Salary = request.Salary;
        
        return employee;
    }

    public bool DeleteEmployee(int id)
    {
        var employee = EmployeeData.Employees.FirstOrDefault(x => x.Id == id);
        
        if (employee == null)
        {
            return false;
        }

        EmployeeData.Employees.Remove(employee);
        return true;
    }
}
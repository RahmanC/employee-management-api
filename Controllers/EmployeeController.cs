using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    // IEmployeeService abstracts the implementation — controller doesn't
    // need to know HOW the service works, just what it can do
    private readonly IEmployeeService _employeeService;

    // EmployeeService is injected by DI container at runtime
    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }
    
    // Get All Employees
    [HttpGet("get-all-employees")]
    public IActionResult Get()
    {
        var employees = _employeeService.GetAllEmployees();
        return Ok(employees);
    }
    
    // Get Employee By ID
    [HttpGet("get-employee-by-id/{id}")]
    public IActionResult Get(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);
        if (employee == null)
        {
            return NotFound($"Employee with Id: {id} not found");
        }

        return Ok(employee);
    }
    
    // Get Employees By Department
    [HttpGet("get-employees-by-department/{department}")]
    public IActionResult Get(string department)
    {
        var employees = _employeeService.GetEmployeesByDepartment(department);
        return Ok(employees);
    }
    
    // Get Employees By Salary Above An Amount
    [HttpGet("get-employees-by-salary/{amount}")]
    public IActionResult Get(double amount)
    {
        var employees = _employeeService.GetEmployeesBySalaryAboveAnAmount(amount);
        return Ok(employees);
    }
    
    // Get Total Number of Employees
    [HttpGet("get-employees-count")]
    public IActionResult GetCount()
    {
        var count = _employeeService.GetEmployeeCount();
        return Ok(count);
    }
    
    // Create a New Employee
    [HttpPost("create-employee")]
    public IActionResult Post(CreateEmployeeDto request)
    {
        var employee = _employeeService.CreateEmployee(request);
        return Ok(employee);
    }
    
    // Update an Employee Record
    [HttpPut("update-employee/{id}")]
    public IActionResult Put(int id, CreateEmployeeDto request)
    {
        var employee = _employeeService.UpdateEmployee(id, request);
        if (employee == null)
        {
            return NotFound($"Employee with Id: {id} not found");
        }
        return Ok(employee);
    }
    
    // Delete an Employee
    [HttpDelete("delete-employee/{id}")]
    public IActionResult Delete(int id)
    {
        var employee = _employeeService.DeleteEmployee(id);
        if (!employee)
        {
            return NotFound($"Employee with Id: {id} not found");
        }
        return Ok("Employee deleted successfully");
    }
}
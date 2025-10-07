using System;

namespace WebApi.Models;

public class EmployeesEFRepository : IEmployeesRepository
{
    public void AddEmployee(Employee? employee)
    {
        throw new NotImplementedException();
    }

    public bool DeleteEmployee(Employee? employee)
    {
        throw new NotImplementedException();
    }

    public bool EmployeeExists(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Employee? GetEmployeeById(int id)
    {
        throw new NotImplementedException();
    }

    public List<Employee> GetEmployees(string? filter = null, int? departmentId = null)
    {
        throw new NotImplementedException();
    }

    public bool UpdateEmployee(Employee? employee)
    {
        throw new NotImplementedException();
    }
}

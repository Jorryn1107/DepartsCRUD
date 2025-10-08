using System;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Models;

public class EmployeesEFRepository : IEmployeesRepository
{
    private readonly CompanyDbContext context;
    public EmployeesEFRepository(CompanyDbContext context)
    {
        this.context = context;
    }
    public void AddEmployee(Employee? employee)
    {
        if (employee == null) return;
        context.Employees?.Add(employee);
        context.SaveChanges();
    }

    public bool DeleteEmployee(Employee? employee)
    {
        if (employee == null) return false;
        var emp = context.Employees?.Find(employee.Id);
        if (emp == null) return false;

        context.Employees?.Remove(employee);
        context.SaveChanges();
        return true;
    }

    public bool EmployeeExists(int employeeId)
    {
        var exist = context.Employees?.Any(x => x.Id == employeeId);
        return exist.HasValue && exist.Value;
    }

    public Employee? GetEmployeeById(int id)
    {
        return context.Employees?.Find(id);
    }

    public List<Employee>? GetEmployees(string? filter = null, int? departmentId = null)
    {
        var query = context.Employees!
        .Include(e => e.Department) 
        .AsQueryable();

        if (departmentId.HasValue)
        {
            query = query.Where(x => x.DepartmentId == departmentId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(filter))
        {
            query = query.Where(x => EF.Functions.Like(x.Name!, $"%{filter}%"));
        }

        return query.ToList();
    }

    public bool UpdateEmployee(Employee? employee)
    {
        if (employee == null) return false;

        var emp = context.Employees?.Find(employee.Id);
        if (emp == null) return false;

        emp.Name = employee.Name;
        emp.Position = employee.Position;
        emp.Salary = employee.Salary;
        emp.DepartmentId = employee.DepartmentId;

        context.SaveChanges();
        return true;
    }
}

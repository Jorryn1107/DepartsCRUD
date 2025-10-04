using System;

namespace DepartsCRUD.Model;

public class EmployeeRepository: IEmployeeRepository
{
    public EmployeeRepository(IDepartmentRepository departmentRepository)
    {
        this.departmentRepository = departmentRepository;
    }
    private List<Employee> _employees = new List<Employee>
    {
        new Employee (1, "Alice", "Developer", 60000, 2),
        new Employee (2, "Bob", "QA Engineer", 55000, 3),
        new Employee (3, "Charlie", "Sales Manager", 70000, 1),
        new Employee (4, "Diana", "Developer", 62000, 2),
        new Employee (5, "Eve", "QA Engineer", 58000, 3),
        new Employee (6, "Frank", "Sales Associate", 50000, 1),
        new Employee (7, "Grace", "Developer", 64000, 2),
        new Employee (8, "Hank", "QA Engineer", 59000, 3),
        new Employee (9, "Ivy", "Sales Associate", 52000, 1),
        new Employee (10, "Jack", "Developer", 63000, 2),
        new Employee (11, "Kathy", "QA Engineer", 60000, 3),
        new Employee (12, "Leo", "Sales Manager", 72000, 1)

    };
    private readonly IDepartmentRepository departmentRepository;

    public List<Employee> GetEmployees(string? filter = null, int? departmentId = null)
    {
        foreach (Employee emp in _employees)
        {
            emp.Department = departmentRepository.GetDepartmentById(emp.DepartmentId);
        }

        if (departmentId.HasValue)
        {
            return _employees.Where(x => x.DepartmentId == departmentId.Value).ToList();
        }
        else if (!string.IsNullOrWhiteSpace(filter))
        {
            return _employees.Where(x => x.Name is not null && x.Name.ToLower().Contains(filter.ToLower())).ToList();
        }
        return _employees;
    }

    public Employee? GetEmployeeById(int id) => _employees.FirstOrDefault(x => x.Id == id);

    public void AddEmployee(Employee? employee)
    {
        if (employee is not null)
        {
            int maxId = _employees.Max(x => x.Id);
            employee.Id = maxId + 1;
            _employees.Add(employee);
        }
    }

    public bool UpdateEmployee(Employee? employee)
    {
        if (employee is not null)
        {
            var existingEmployee = GetEmployeeById(employee.Id);
            if (existingEmployee is not null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.Position = employee.Position;
                existingEmployee.Salary = employee.Salary;
                existingEmployee.DepartmentId = employee.DepartmentId;
                return true;
            }
        }
        return false;
    }

    public bool DeleteEmployee(Employee? employee)
    {
        if (employee is not null)
        {
            var existingEmployee = GetEmployeeById(employee.Id);
            if (existingEmployee is not null)
            {
                _employees.Remove(existingEmployee);
                return true;
            }
        }
        return false;
    }
}

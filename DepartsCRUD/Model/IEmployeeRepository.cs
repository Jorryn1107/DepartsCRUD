using System;

namespace DepartsCRUD.Model;

public interface IEmployeeRepository
{
    List<Employee> GetEmployees(string? filter = null, int? departmentId = null);
    Employee? GetEmployeeById(int id);
    void AddEmployee(Employee? employee);
    bool UpdateEmployee(Employee? employee);
    bool DeleteEmployee(Employee? employee);
}

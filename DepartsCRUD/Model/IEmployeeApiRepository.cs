using System;

namespace DepartsCRUD.Model;

public interface IEmployeeApiRepository
{
    Task<List<Employee>> GetEmployeesAsync(string? filter = null, int? departmentId = null);
    Task <Employee?> GetEmployeeByIdAsync(int id);
    Task AddEmployeeAsync(Employee? employee);
    Task UpdateEmployeeAsync(Employee? employee);
    Task DeleteEmployeeAsync(Employee? employee);
}

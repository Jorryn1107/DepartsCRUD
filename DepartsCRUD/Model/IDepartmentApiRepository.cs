using System;

namespace DepartsCRUD.Model;


public interface IDepartmentApiRepository
{
    Task<Department?> GetDepartmentByIdAsync(int id);
    Task<List<Department>> GetDepartmentsAsync(string? filter = null);
    Task AddDepartmentAsync(Department? department);
    Task UpdateDepartmentAsync(Department? department);
    Task DeleteDepartmentAsync(Department? department);
}

using System;

namespace DepartsCRUD.Model;

public interface IDepartmentRepository
{
    List<Department> GetDepartments(string? filter = null);
    Department? GetDepartmentById(int id);
    void AddDepartment(Department? department);
    void UpdateDepartment(Department? department);
    void DeleteDepartment(Department? department);
}

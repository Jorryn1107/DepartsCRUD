using System;

namespace DepartsCRUD.Model;

public class DepartmentRepository
{
    private static List<Department> _departments = new List<Department>
    {
        new Department (1, "Sales", "Sales Department" ),
        new Department (2, "Engineering", "Engineering Department"),
        new Department (3, "QA", "Quality Assurance Department")
    };

    public static List<Department> GetDepartments(string? filter = null)
    {
        if (string.IsNullOrWhiteSpace(filter)) return _departments;
        return _departments.Where(x => x.Name is not null && x.Name.ToLower().Contains(filter.ToLower())).ToList();
    }

    public static Department? GetDepartmentById(int id) => _departments.FirstOrDefault(x => x.Id == id);
    public static void AddDepartment(Department? department)
    {
        if (department is not null)
        {
            int maxId = _departments.Max(x => x.Id);
            department.Id = maxId + 1;
            _departments.Add(department);
        }
    } 

    public static void UpdateDepartment(Department? department)
    {
        if (department is not null)
        {
            var existingDepartment = GetDepartmentById(department.Id);
            if (existingDepartment is not null)
            {
                existingDepartment.Name = department.Name;
                existingDepartment.Description = department.Description;
            }
        }
    }

    public static void DeleteDepartment(Department? department)
    {
        if (department is not null)
        {
            var existingDepartment = GetDepartmentById(department.Id);
            if (existingDepartment is not null)
            {
                _departments.Remove(existingDepartment);
            }
        }
    }
}

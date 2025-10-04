using System;

namespace DepartsCRUD.Model;

public class DepartmentRepository: IDepartmentRepository
{
    private List<Department> _departments = new List<Department>
    {
        new Department (1, "Sales", "Sales Department" ),
        new Department (2, "Engineering", "Engineering Department"),
        new Department (3, "QA", "Quality Assurance Department")
    };

    public List<Department> GetDepartments(string? filter = null)
    {
        if (string.IsNullOrWhiteSpace(filter)) return _departments;
        return _departments.Where(x => x.Name is not null && x.Name.ToLower().Contains(filter.ToLower())).ToList();
    }

    public  Department? GetDepartmentById(int id) => _departments.FirstOrDefault(x => x.Id == id);
    public void AddDepartment(Department? department)
    {
        if (department is not null)
        {
            int maxId = _departments.Max(x => x.Id);
            department.Id = maxId + 1;
            _departments.Add(department);
        }
    } 

    public void UpdateDepartment(Department? department)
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

    public void DeleteDepartment(Department? department)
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

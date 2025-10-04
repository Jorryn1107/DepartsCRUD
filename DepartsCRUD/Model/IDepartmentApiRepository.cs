using System;

namespace DepartsCRUD.Model;


public interface IDepartmentApiRepository
{
    Task<Department?> GetDepartmentByIdAsync(int id);
}

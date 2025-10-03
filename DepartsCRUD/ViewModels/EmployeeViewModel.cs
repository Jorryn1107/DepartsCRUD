using DepartsCRUD.Model;

namespace DepartsCRUD.ViewModels;

public class EmployeeViewModel
{
    public Employee? Employee { get; set; }
    public List<Department>? Departments { get; set; }
}

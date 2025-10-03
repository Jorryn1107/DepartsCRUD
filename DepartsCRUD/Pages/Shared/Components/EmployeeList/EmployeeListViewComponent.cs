using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Pages.Shared.Components.EmployeeList;

public class EmployeeListViewComponent: ViewComponent
{
    public IViewComponentResult Invoke(string? filter, int? departmentId)
    {
        return View(EmployeeRepository.GetEmployees(filter, departmentId));
    }
}

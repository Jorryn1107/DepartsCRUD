using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.ViewComponents;

public class DepartmentListViewComponent: ViewComponent
{
    public IViewComponentResult Invoke(string? filter)
    {
        var departments = DepartmentRepository.GetDepartments(filter);
        return View(departments);

    }
}

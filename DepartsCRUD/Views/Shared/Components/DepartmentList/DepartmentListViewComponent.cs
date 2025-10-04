using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.ViewComponents;

public class DepartmentListViewComponent: ViewComponent
{
    private readonly IDepartmentRepository departmentRepository;
    public DepartmentListViewComponent(IDepartmentRepository departmentRepository)
    {
        this.departmentRepository = departmentRepository;
    }
    public IViewComponentResult Invoke(string? filter)
    {
        var departments = departmentRepository.GetDepartments(filter);
        return View(departments);

    }
}

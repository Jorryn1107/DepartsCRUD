using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.ViewComponents;

public class DepartmentListViewComponent: ViewComponent
{
    private readonly IDepartmentApiRepository departmentRepository;
    public DepartmentListViewComponent(IDepartmentApiRepository departmentRepository)
    {
        this.departmentRepository = departmentRepository;
    }
    public async Task<IViewComponentResult> InvokeAsync(string? filter)
    {
        var departments = await departmentRepository.GetDepartmentsAsync(filter);
        return View(departments);

    }
}

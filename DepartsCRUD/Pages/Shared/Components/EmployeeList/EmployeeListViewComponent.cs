using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Pages.Shared.Components.EmployeeList;

public class EmployeeListViewComponent: ViewComponent
{
    private readonly IEmployeeRepository employeeRepository;
    public EmployeeListViewComponent(IEmployeeRepository employeeRepository)
    {
        this.employeeRepository = employeeRepository;
    }

    public IViewComponentResult Invoke(string? filter, int? departmentId)
    {
        return View(employeeRepository.GetEmployees(filter, departmentId));
    }
}

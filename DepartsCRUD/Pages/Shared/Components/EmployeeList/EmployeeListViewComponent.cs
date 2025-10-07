using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Pages.Shared.Components.EmployeeList;

public class EmployeeListViewComponent: ViewComponent
{
    private readonly IEmployeeApiRepository employeeRepository;
    public EmployeeListViewComponent(IEmployeeApiRepository employeeRepository)
    {
        this.employeeRepository = employeeRepository;
    }

    public async Task<IViewComponentResult> InvokeAsync(string? filter, int? departmentId)
    {
        var employees = await employeeRepository.GetEmployeesAsync(filter, departmentId);
        return View(employees);
    }
}

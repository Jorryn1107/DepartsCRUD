using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    /* [Authorize(Policy = "AdminOnly")] */
    public class EditModel : PageModel
    {
        private readonly IDepartmentApiRepository departmentRepository;
        private readonly IEmployeeApiRepository employeeRepository;
        public EditModel(IDepartmentApiRepository departmentRepository,
                 IEmployeeApiRepository employeeRepository)
        {
            this.departmentRepository = departmentRepository;
            this.employeeRepository = employeeRepository;
        }
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public async Task OnGetAsync(int id)
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = await employeeRepository.GetEmployeeByIdAsync(id);
            EmployeeViewModel.Departments = await departmentRepository.GetDepartmentsAsync();
        }

        public async Task<IActionResult> Onpost()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new { errors });
            }

            if (EmployeeViewModel is not null && EmployeeViewModel.Employee is not null)
            {
                await employeeRepository.UpdateEmployeeAsync(EmployeeViewModel.Employee);
            }

            return RedirectToPage("Index");
        }
        public async Task<IActionResult> OnPostDeleteEmployee(int id)
        {

            var employee = await employeeRepository.GetEmployeeByIdAsync(id);
            if (employee is null)
            {
                ModelState.AddModelError("id", "Employee not found.");
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new { errors });
            }
            await employeeRepository.DeleteEmployeeAsync(employee);
            return RedirectToPage("Index");
        }
    }
}
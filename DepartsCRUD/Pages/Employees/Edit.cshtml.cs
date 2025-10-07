using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    [Authorize(Policy = "AdminOnly")]
    public class EditModel : PageModel
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IEmployeeRepository employeeRepository;
        public EditModel(IDepartmentRepository departmentRepository,
            IEmployeeRepository employeeRepository)
        {
            this.departmentRepository = departmentRepository;
            this.employeeRepository = employeeRepository;
        }
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public void OnGet(int id)
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = employeeRepository.GetEmployeeById(id);
            EmployeeViewModel.Departments = departmentRepository.GetDepartments();
        }

        public IActionResult Onpost()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new { errors });
            }

            if (EmployeeViewModel is not null && EmployeeViewModel.Employee is not null)
            {
                employeeRepository.UpdateEmployee(EmployeeViewModel.Employee);
            }

            return RedirectToPage("Index");
        }
        public IActionResult OnPostDeleteEmployee(int id)
        {

            var employee = employeeRepository.GetEmployeeById(id);
            if (employee is null)
            {
                ModelState.AddModelError("id", "Employee not found.");
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new { errors });
            }
            employeeRepository.DeleteEmployee(employee);
            return RedirectToPage("Index");
        }
    }
}
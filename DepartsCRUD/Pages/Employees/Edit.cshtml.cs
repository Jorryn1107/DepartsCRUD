using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public void OnGet(int id)
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = EmployeeRepository.GetEmployeeById(id);
            EmployeeViewModel.Departments = DepartmentRepository.GetDepartments();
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
                EmployeeRepository.UpdateEmployee(EmployeeViewModel.Employee);
            }

            return RedirectToPage("Index");
        }

        public IActionResult OnPostDeleteEmployee(int id)
        {

            var employee = EmployeeRepository.GetEmployeeById(id);
            if (employee is null)
            {
                ModelState.AddModelError("id", "Employee not found.");
               var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new { errors });
            }
            EmployeeRepository.DeleteEmployee(employee);
            return RedirectToPage("Index");
        }
    }
}
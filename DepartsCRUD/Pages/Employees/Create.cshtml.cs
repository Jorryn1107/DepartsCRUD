using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace DepartsCRUD.Pages.Employees
{
    
    public class CreateModel : PageModel
    {
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public void OnGet()
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = new Employee();
            EmployeeViewModel.Departments = DepartmentRepository.GetDepartments();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new {errors});
            }

            if (EmployeeViewModel is not null && EmployeeViewModel.Employee is not null)
            {
                EmployeeRepository.AddEmployee(EmployeeViewModel.Employee);
            }
            return RedirectToPage("Index");
        }
    }
}

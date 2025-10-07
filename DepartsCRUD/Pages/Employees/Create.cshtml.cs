using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace DepartsCRUD.Pages.Employees
{
    [Authorize(Policy = "AdminOnly")]
    public class CreateModel : PageModel
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IEmployeeRepository employeeRepository;
        public CreateModel(IDepartmentRepository departmentRepository,
            IEmployeeRepository employeeRepository)
        {
            this.departmentRepository = departmentRepository;
            this.employeeRepository = employeeRepository;
        }
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public void OnGet()
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = new Employee();
            EmployeeViewModel.Departments = departmentRepository.GetDepartments();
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
                employeeRepository.AddEmployee(EmployeeViewModel.Employee);
            }
            return RedirectToPage("Index");
        }
    }
}

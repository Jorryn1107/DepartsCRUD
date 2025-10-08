using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace DepartsCRUD.Pages.Employees
{
   /*  [Authorize(Policy = "AdminOnly")] */
    public class CreateModel : PageModel
    {
        private readonly IDepartmentApiRepository departmentRepository;
        private readonly IEmployeeApiRepository employeeRepository;
        public CreateModel(IDepartmentApiRepository departmentRepository,
            IEmployeeApiRepository employeeRepository)
        {
            this.departmentRepository = departmentRepository;
            this.employeeRepository = employeeRepository;
        }
        [BindProperty]
        public EmployeeViewModel? EmployeeViewModel { get; set; }
        public async Task OnGetAsync()
        {
            EmployeeViewModel = new EmployeeViewModel();
            EmployeeViewModel.Employee = new Employee();
            EmployeeViewModel.Departments = await departmentRepository.GetDepartmentsAsync();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelStateHelper.GetErrors(ModelState);
                return RedirectToPage("/Error", new {errors});
            }

            if (EmployeeViewModel is not null && EmployeeViewModel.Employee is not null)
            {
                await employeeRepository.AddEmployeeAsync(EmployeeViewModel.Employee);
            }
            return RedirectToPage("Index");
        }
    }
}

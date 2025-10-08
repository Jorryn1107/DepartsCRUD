using DepartsCRUD.Filters;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    /* [Authorize] */
    public class IndexModel : PageModel
    {
        public List<Employee>? Employees { get; set; }
        public void OnGet()
        {
            //Employees = EmployeeRepository.GetEmployees();
        }

        public IActionResult OnGetSearchEmployeeResult(string? filter)
        {
            return ViewComponent("EmployeeList", new { filter });
        }
    }
}

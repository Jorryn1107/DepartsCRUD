using DepartsCRUD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    public class EditModel : PageModel
    {
        public EmployeeViewModel? EmployeeViewModel{ get; set; }
        public void OnGet()
        {
        }
    }
}

using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    public class DepartmentEmployeesModel : PageModel
    {
        public string? DepartmentName { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? DepartmentId { get; set; }
        public void OnGet()
        {
            if (DepartmentId.HasValue)
            {
                var department = DepartmentRepository.GetDepartmentById(DepartmentId.Value);
                DepartmentName = department?.Name;

            }
        }
    }
}

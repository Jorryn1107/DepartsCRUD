using DepartsCRUD.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    [Authorize]
    public class DepartmentEmployeesModel : PageModel
    {
        private readonly IDepartmentRepository departmentRepository;
        public DepartmentEmployeesModel(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }
        public string? DepartmentName { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? DepartmentId { get; set; }
        public void OnGet()
        {
            if (DepartmentId.HasValue)
            {
                var department = departmentRepository.GetDepartmentById(DepartmentId.Value);
                DepartmentName = department?.Name;

            }
        }
    }
}

using System.Threading.Tasks;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DepartsCRUD.Pages.Employees
{
    /* [Authorize] */
    public class DepartmentEmployeesModel : PageModel
    {
        private readonly IDepartmentApiRepository departmentRepository;
        public DepartmentEmployeesModel(IDepartmentApiRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }
        public string? DepartmentName { get; set; }
        public string? DepartmentDes { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? DepartmentId { get; set; }
        public async Task OnGetAsync()
        {
            if (DepartmentId.HasValue)
            {
                var department = await departmentRepository.GetDepartmentByIdAsync(DepartmentId.Value);
                DepartmentName = department?.Name;
            }
        }
    }
}

using DepartsCRUD.Filters;
using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Controllers
{
   /*  [Authorize] */
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentApiRepository departmentApiRepository;

        public DepartmentsController(IDepartmentApiRepository departmentApiRepository)
        {
            this.departmentApiRepository = departmentApiRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /* [Route("/department-list/{filter?}")]
        public IActionResult SearchDepartments(string? filter)
        {
            var department = DepartmentRepository.GetDepartments(filter);
            return PartialView("_DepartmentList",department);
        } */

        [Route("/department-list/{filter?}")]
        public IActionResult SearchDepartments(string? filter)
        {
            return ViewComponent("DepartmentList", new { filter });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var department = await departmentApiRepository.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return View("Error", new List<string> { "Department not found." });
            }

            return View(department);
        }
        [HttpPost]
        /* [Authorize(Policy = "AdminOnly")] */
        public async Task<IActionResult> Edit(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            await departmentApiRepository.UpdateDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
       /*  [Authorize(Policy = "AdminOnly")] */
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            await departmentApiRepository.AddDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Department());
        }


        [HttpPost]
        /* [Authorize(Policy = "AdminOnly")] */
        public async Task<IActionResult> Delete(int id)
        {
            var department = await departmentApiRepository.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            await departmentApiRepository.DeleteDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await departmentApiRepository.GetDepartmentsAsync();
            return Json(departments);
        }
    };
}

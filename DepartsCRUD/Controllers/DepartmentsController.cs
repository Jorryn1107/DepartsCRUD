using DepartsCRUD.Filters;
using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Controllers
{
    public class DepartmentsController : Controller
    {
         private readonly IDepartmentRepository departmentRepository;
        private readonly IDepartmentApiRepository departmentApiRepository;

        public DepartmentsController(IDepartmentRepository departmentRepository, IDepartmentApiRepository departmentApiRepository)
        {
            this.departmentRepository = departmentRepository;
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
        public IActionResult Details(int id)
        {
            var department = departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return View("Error", new List<string> { "Department not found." });
            }

            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            departmentRepository.UpdateDepartment(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            departmentRepository.AddDepartment(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Department());
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var department = departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }
            departmentRepository.DeleteDepartment(department);
            return RedirectToAction(nameof(Index));
        }

    };
}

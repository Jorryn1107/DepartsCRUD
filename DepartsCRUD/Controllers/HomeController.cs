using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Controllers
{
    public class HomeController : Controller
    {
        // GET: HomeController
        public IActionResult Index()
        {
            return View();
        }

    }
}

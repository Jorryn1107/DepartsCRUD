using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}

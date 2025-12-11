using Microsoft.AspNetCore.Mvc;

namespace Finals.App.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Ticket");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}

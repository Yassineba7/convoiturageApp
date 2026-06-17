using Microsoft.AspNetCore.Mvc;

namespace CovoiturageApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "Offres");

        public IActionResult Aide() => View();
    }
}

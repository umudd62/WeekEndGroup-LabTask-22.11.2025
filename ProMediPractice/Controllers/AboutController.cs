using Microsoft.AspNetCore.Mvc;

namespace ProMediPractice.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
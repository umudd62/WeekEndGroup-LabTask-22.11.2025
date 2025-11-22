using Microsoft.AspNetCore.Mvc;

namespace ProMediPractice.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
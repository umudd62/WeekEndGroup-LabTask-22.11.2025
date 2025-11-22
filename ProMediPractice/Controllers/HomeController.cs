using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProMediPractice.Data;
using ProMediPractice.Models;
using ProMediPractice.ViewModels;
using System.Threading.Tasks;

namespace ProMediPractice.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<SurgeryDepartments> surgeryDepartments = await _context.surgeryDepartments.ToListAsync();
            IEnumerable<PatientFeedBacks> patientFeedBacks = await _context.patientFeedBacks.ToListAsync();

            HomeVM model = new HomeVM()
            {
                SurgeryDepartments = surgeryDepartments,
                PatientFeedBacks = patientFeedBacks
            };

            return View(model);
        }
    }
}
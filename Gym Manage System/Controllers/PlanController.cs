using Gym_Manage_System.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Manage_System.Controllers
{
    public class PlanController : Controller
    {
        // connecation database
        private GymDbContext  context = new GymDbContext ();
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task< IActionResult> Index()
        {
            var plans = await  context .Plans.ToListAsync ();
            return View(plans);
        }
    }
}

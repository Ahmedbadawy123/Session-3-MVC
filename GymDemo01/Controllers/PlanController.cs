using GymDemo01.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystemDemo.Controllers
{
    public class PlanController : Controller
    {
        // Before The Implementation , We Should Make Database Connection
        private GymDbContext context = new();   // This is The Database Connection 
                                                // Took Object From GymDbContext
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index() // The Task Make A Mark That It's Async
        { // Talma Ht3amel M3 API Within Data Aw API Aw Action Aw EndPoint Btt3amel M3 Database -> Async
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}

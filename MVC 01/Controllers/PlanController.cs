using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_01.Context;
namespace MVC_01.Controllers

{
    public class PlanController : Controller
    { 
        private readonly GymDbContext _context;
        public PlanController()
        {
            _context = new GymDbContext();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _context.plans.ToListAsync();
            return View(plans);
        }
    }
}

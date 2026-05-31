using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation4.DAL;
using Simulation4.Models;

namespace Simulation4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Employee> employees = _db.Employees.Include(e => e.Position).ToList();
            return View(employees);
        }

        public async Task<IActionResult> Details(int? id)
        {
            Employee employee = await _db.Employees.Include(e => e.Position).FirstOrDefaultAsync(e =>e.Id==id);
            return View(employee);
        }
    }
}

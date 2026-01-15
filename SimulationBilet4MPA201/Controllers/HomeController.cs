using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationBilet4MPA201.Contexts;
using SimulationBilet4MPA201.Models;
using SimulationBilet4MPA201.ViewModels.EmployeeViewModels;

namespace SimulationBilet4MPA201.Controllers
{
    public class HomeController : Controller
    {
        private readonly SimulationDbContext _context;

        public HomeController(SimulationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x => new EmployeeGetVM()
            {
                FullName = x.FullName,
                PositionName = x.Position.Name,
                ImagePath = x.ImagePath,
            }).ToListAsync();
            return View(employees);
        }

    }
}

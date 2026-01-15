using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimulationBilet4MPA201.Models;

namespace SimulationBilet4MPA201.Controllers
{
    public class HomeController : Controller
    {
       

        public IActionResult Index()
        {
            return View();
        }

    }
}

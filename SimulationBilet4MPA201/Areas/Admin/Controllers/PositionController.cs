using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationBilet4MPA201.Contexts;
using SimulationBilet4MPA201.Models;
using SimulationBilet4MPA201.ViewModels.PositionViewModels;
using System.Threading.Tasks;

namespace SimulationBilet4MPA201.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize(Roles ="Admin")]
public class PositionController : Controller
{
    private readonly SimulationDbContext _context;

    public PositionController(SimulationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var positions = await _context.Positions.Select(x => new PositionGetVM()
        {
            Id = x.Id,
            Name = x.Name,
        }).ToListAsync();
        return View(positions);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(PositionCreateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        Position position = new Position()
        {
            Name = vm.Name,
        };

        await _context.Positions.AddAsync(position);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if (position == null)
        {
            return NotFound();
        }

        PositionUpdateVM vm = new PositionUpdateVM()
        {
            Id = position.Id,
            Name = position.Name,
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(PositionUpdateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var postion = await _context.Positions.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (postion == null)
        {

            return NotFound();
        }

        postion.Name = vm.Name;

        _context.Positions.Update(postion);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if (position == null)
        {
            return NotFound();
        }

        _context.Positions.Remove(position);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}

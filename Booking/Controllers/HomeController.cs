using System.Diagnostics;
using Booking.Data;
using Booking.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Booking.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        HomeVM vm = new()
        {
            Cities = await _context.Cities.Where(ci => !ci.IsDeleted).ToListAsync(),
            Coupons = await _context.Coupons.Where(co => !co.IsDeleted).ToListAsync(),
            Reservations = await _context.Reservations.Where(r => !r.IsDeleted).ToListAsync(),

        };

        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        return View();
    }
}

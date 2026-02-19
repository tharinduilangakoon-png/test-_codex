using HotelBookingApp.Models;
using HotelBookingApp.Services;
using HotelBookingApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApp.Controllers;

public class HotelsController(IHotelService hotelService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? city)
    {
        var vm = new HotelsPageViewModel
        {
            Hotels = await hotelService.GetAllAsync(city),
            Stats = await hotelService.GetStatsAsync(),
            CityFilter = city ?? string.Empty
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hotel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }

        await hotelService.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Hotel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }

        await hotelService.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await hotelService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

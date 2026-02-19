using HotelBookingApp.Models;
using HotelBookingApp.Services;

namespace HotelBookingApp.ViewModels;

public class HotelsPageViewModel
{
    public IReadOnlyList<Hotel> Hotels { get; set; } = [];
    public Hotel CreateForm { get; set; } = new();
    public Hotel EditForm { get; set; } = new();
    public HotelStats Stats { get; set; } = new(0, 0, 0);
    public string CityFilter { get; set; } = string.Empty;
}

using HotelBookingApp.Models;

namespace HotelBookingApp.Services;

public interface IHotelService
{
    Task<IReadOnlyList<Hotel>> GetAllAsync(string? cityFilter, CancellationToken cancellationToken = default);
    Task<Hotel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Hotel> CreateAsync(Hotel hotel, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Hotel hotel, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<HotelStats> GetStatsAsync(CancellationToken cancellationToken = default);
}

public sealed record HotelStats(int TotalHotels, decimal AveragePrice, int TotalAvailableRooms);

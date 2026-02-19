using System.Collections.Concurrent;
using HotelBookingApp.Data;
using HotelBookingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApp.Services;

public class HotelService(ApplicationDbContext dbContext, ILogger<HotelService> logger) : IHotelService
{
    private readonly ConcurrentDictionary<int, Hotel> _cache = new();
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private int _idCounter = 3;

    public async Task<IReadOnlyList<Hotel>> GetAllAsync(string? cityFilter, CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);

        var query = _cache.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(cityFilter))
        {
            query = query.Where(h => h.City.Contains(cityFilter, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderBy(h => h.City)
            .ThenBy(h => h.Name)
            .ToList();
    }

    public async Task<Hotel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);
        _cache.TryGetValue(id, out var hotel);
        return hotel;
    }

    public async Task<Hotel> CreateAsync(Hotel hotel, CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            var nextId = Interlocked.Increment(ref _idCounter);
            hotel.Id = nextId;
            _cache[nextId] = hotel;
            return hotel;
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<bool> UpdateAsync(Hotel hotel, CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            if (!_cache.ContainsKey(hotel.Id))
            {
                return false;
            }

            _cache[hotel.Id] = hotel;
            return true;
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            return _cache.TryRemove(id, out _);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<HotelStats> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        await WarmCacheAsync(cancellationToken);

        var totalHotelsTask = Task.Run(() => _cache.Count, cancellationToken);
        var averagePriceTask = Task.Run(() => _cache.Values.Any() ? _cache.Values.Average(h => h.PricePerNight) : 0m, cancellationToken);
        var roomsTask = Task.Run(() => _cache.Values.Sum(h => h.AvailableRooms), cancellationToken);

        await Task.WhenAll(totalHotelsTask, averagePriceTask, roomsTask);

        return new HotelStats(totalHotelsTask.Result, Math.Round(averagePriceTask.Result, 2), roomsTask.Result);
    }

    private async Task WarmCacheAsync(CancellationToken cancellationToken)
    {
        if (!_cache.IsEmpty)
        {
            return;
        }

        var seed = await dbContext.Hotels
            .AsNoTracking()
            .Take(100)
            .ToListAsync(cancellationToken);

        if (seed.Count == 0)
        {
            seed =
            [
                new Hotel { Id = 1, Name = "North Sky Hotel", City = "Berlin", StarRating = 4, PricePerNight = 170, AvailableRooms = 8 },
                new Hotel { Id = 2, Name = "Sea Pearl Resort", City = "Lisbon", StarRating = 5, PricePerNight = 260, AvailableRooms = 5 },
                new Hotel { Id = 3, Name = "Palm Corner Inn", City = "Dubai", StarRating = 3, PricePerNight = 110, AvailableRooms = 14 }
            ];
        }

        Parallel.ForEach(seed, hotel => _cache.TryAdd(hotel.Id, hotel));
        _idCounter = _cache.Keys.DefaultIfEmpty(0).Max();

        logger.LogInformation("Hotel in-memory cache loaded with {Count} records", _cache.Count);
    }
}

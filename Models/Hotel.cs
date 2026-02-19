using System.ComponentModel.DataAnnotations;

namespace HotelBookingApp.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string City { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; }

    [Range(1, 10000)]
    public decimal PricePerNight { get; set; }

    [Range(1, 50)]
    public int AvailableRooms { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models;

public class Room
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(10, 10000)]
    public decimal PricePerNight { get; set; }

    public int OwnerId { get; set; }
    public User? Owner { get; set; }
}

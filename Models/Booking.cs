using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public int RoomId { get; set; }

    public Room? Room { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    public DateTime CheckIn { get; set; }

    [Required]
    public DateTime CheckOut { get; set; }
}

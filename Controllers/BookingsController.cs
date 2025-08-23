using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    
    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .Where(b => b.UserId == userId)
            .ToListAsync();

        return Ok(bookings);
    }

    
    [HttpPost("book")]
    public async Task<IActionResult> BookRoom([FromBody] Booking request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        
        var room = await _context.Rooms.FindAsync(request.RoomId);
        if (room == null) return NotFound("Room not found");

        
        bool isBooked = await _context.Bookings.AnyAsync(b =>
            b.RoomId == request.RoomId &&
            (request.CheckIn < b.CheckOut && request.CheckOut > b.CheckIn) 
        );

        if (isBooked) return BadRequest("Room is already booked for this date range");

        var booking = new Booking
        {
            RoomId = request.RoomId,
            UserId = userId,
            CheckIn = request.CheckIn,
            CheckOut = request.CheckOut
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Room booked successfully", booking });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound("Booking not found");

        if (booking.UserId != userId) return Forbid("You can only cancel your own bookings");

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Booking cancelled successfully" });
    }
}

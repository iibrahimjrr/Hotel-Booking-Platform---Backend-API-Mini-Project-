using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomsController(AppDbContext context)
    {
        _context = context;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rooms = await _context.Rooms.Include(r => r.Owner).ToListAsync();
        return Ok(rooms);
    }

    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _context.Rooms.Include(r => r.Owner).FirstOrDefaultAsync(r => r.Id == id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Room request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var room = new Room
        {
            Title = request.Title,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            OwnerId = userId
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return Ok(room);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] Room request)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (room.OwnerId != userId) return Forbid("You can only edit your own rooms");

        room.Title = request.Title;
        room.Description = request.Description;
        room.PricePerNight = request.PricePerNight;

        await _context.SaveChangesAsync();

        return Ok(room);
    }


    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (room.OwnerId != userId) return Forbid("You can only delete your own rooms");

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Room deleted" });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut, [FromQuery] decimal? maxPrice)
    {
        var query = _context.Rooms.AsQueryable();

        if (maxPrice.HasValue)
            query = query.Where(r => r.PricePerNight <= maxPrice.Value);
        if (checkIn.HasValue && checkOut.HasValue)
        {
            var bookedRoomIds = await _context.Bookings
                .Where(b =>
                    (checkIn < b.CheckOut && checkOut > b.CheckIn) 
                )
                .Select(b => b.RoomId)
                .ToListAsync();

            query = query.Where(r => !bookedRoomIds.Contains(r.Id));
        }

        var results = await query.Include(r => r.Owner).ToListAsync();
        return Ok(results);
    }
}

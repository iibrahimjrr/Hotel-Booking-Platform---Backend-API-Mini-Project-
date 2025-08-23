using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using HotelBookingAPI.Services;
using HotelBookingAPI.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace HotelBookingAPI.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class Authcontroller : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _JwtService;

    public Authcontroller(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _JwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            return BadRequest("Username already exists");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = PasswordHelper.HashPassword(request.PasswordHash)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "User registered successfully" });
        
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] User request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user == null || !PasswordHelper.VerifyPassword(request.PasswordHash, user.PasswordHash))
        return Unauthorized(new { message = "Invalid username or password" });

        var token = _JwtService.GenerateToken(user);
        return Ok(new { token });
    }

    private IActionResult Unauthorized(string v)
    {
        throw new NotImplementedException();
    }

    private IActionResult Ok(object value)
    {
        throw new NotImplementedException();
    }

    private IActionResult BadRequest(string v)
    {
        throw new NotImplementedException();
    }
}

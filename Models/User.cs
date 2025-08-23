using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models;

public class User
{
    public int Id { get; set; }

    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string PasswordHash { get; set; } = string.Empty; // هنا المستخدم بيبعته كـ password، و احنا بنعمله Hash
}

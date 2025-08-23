using System.Security.Cryptography;
using System.Text;

namespace HotelBookingAPI.Helpers;

public static class PasswordHelper
{
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static bool verifypassword(string password, string hashedPassword)
    {
        return HashPassword(password) == hashedPassword;
    }

    internal static bool VerifyPassword(string passwordHash1, string passwordHash2)
    {
        throw new NotImplementedException();
    }
}
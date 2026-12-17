using HotelWPF.Data;
using HotelWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace HotelWPF.Services;

public class AuthService
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    /// <summary>Текущий авторизованный пользователь (null, если не вошли).</summary>
    public static User? CurrentUser { get; private set; }

    public static void Logout() => CurrentUser = null;

    public async Task<User?> LoginAsync(string login, string password)
    {
        login = login.Trim();
        if (login.Length == 0 || password.Length == 0) return null;

        using var db = new HotelDbContext();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Login == login);
        if (user == null || !Verify(password, user.PasswordHash)) return null;

        CurrentUser = user;
        return user;
    }

    /// <summary>Создаёт двух пользователей по умолчанию, если таблица пуста.</summary>
    public static async Task SeedAsync()
    {
        using var db = new HotelDbContext();
        if (await db.Users.AnyAsync()) return;

        db.Users.AddRange(
            new User { Login = "admin", FullName = "Администратор", Role = UserRole.Administrator, PasswordHash = Hash("admin123") },
            new User { Login = "manager", FullName = "Управляющий", Role = UserRole.Manager, PasswordHash = Hash("manager123") });
        await db.SaveChangesAsync();
    }

    private static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool Verify(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;
        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}

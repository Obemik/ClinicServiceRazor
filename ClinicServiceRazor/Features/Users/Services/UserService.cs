using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Users.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ClinicServiceRazor.Features.Users.Services;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) { _db = db; }

    public async Task<User?> AuthenticateAsync(string login, string password)
    {
        var hash = PasswordHelper.ComputeHash(password);
        return await _db.Users
            .Include(u => u.Role).Include(u => u.Status)
            .FirstOrDefaultAsync(u => u.Login == login && u.Password == hash);
    }

    public async Task<User?> RegisterAsync(string login, string password, string email, int roleId, int statusId)
    {
        var user = new User
        {
            Login = login,
            Password = PasswordHelper.ComputeHash(password),
            Email = email,
            RoleId = roleId,
            StatusId = statusId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetUserByIdAsync(int userId)
        => await _db.Users
            .Include(u => u.Role).Include(u => u.Status)
            .FirstOrDefaultAsync(u => u.Id == userId);

    public async Task<List<User>> GetAllUsersAsync()
        => await _db.Users
            .Include(u => u.Role).Include(u => u.Status)
            .OrderByDescending(u => u.CreatedAt).ToListAsync();

    public async Task<bool> DeleteUserAsync(int userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return false;
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}

public static class PasswordHelper
{
    public static string ComputeHash(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        var sb = new StringBuilder();
        foreach (var b in hash) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;
    private readonly ILogger<AuthService> _log;

    public AuthService(AppDbContext db, JwtService jwt, ILogger<AuthService> log)
    {
        _db = db;
        _jwt = jwt;
        _log = log;
    }

    public async Task<(bool ok, string message, AuthResponse? result)> RegisterAsync(RegisterRequest req)
    {
        var exists = await _db.Users.AnyAsync(u => u.Email == req.Email);
        if (exists)
            return (false, "Email уже занят", null);

        var user = new User
        {
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _log.LogInformation("Новый пользователь зарегистрирован: {Email}", user.Email);

        var token = _jwt.GenerateToken(user);
        return (true, "OK", new AuthResponse { Token = token, Email = user.Email });
    }

    public async Task<(bool ok, string message, AuthResponse? result)> LoginAsync(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            _log.LogWarning("Неудачная попытка входа для: {Email}", req.Email);
            return (false, "Неверный email или пароль", null);
        }

        var token = _jwt.GenerateToken(user);
        return (true, "OK", new AuthResponse { Token = token, Email = user.Email });
    }
}

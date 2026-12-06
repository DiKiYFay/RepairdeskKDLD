using System.Text.RegularExpressions;
using MusicPlayer.Data;
using MusicPlayer.Models;

namespace MusicPlayer.Services;

public class AuthResult
{
    public bool Success { get; init; }
    public string Error { get; init; } = string.Empty;
    public User? User { get; init; }

    public static AuthResult Ok(User u) => new() { Success = true, User = u };
    public static AuthResult Fail(string e) => new() { Success = false, Error = e };
}

/// <summary>Реєстрація, вхід та гостьовий режим.</summary>
public class AuthService
{
    public const int MinLoginLength = 3;
    public const int MaxLoginLength = 32;
    public const int MinPasswordLength = 4;

    private static readonly Regex LoginRegex = new("^[A-Za-z0-9_.-]+$", RegexOptions.Compiled);
    private readonly UserRepository _users;

    public AuthService(UserRepository users) => _users = users;

    public AuthResult Register(string? login, string? password, string? confirm)
    {
        login = login?.Trim() ?? string.Empty;
        password ??= string.Empty;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            return AuthResult.Fail("Заповніть логін і пароль.");
        if (login.Length < MinLoginLength || login.Length > MaxLoginLength)
            return AuthResult.Fail($"Логін має містити від {MinLoginLength} до {MaxLoginLength} символів.");
        if (!LoginRegex.IsMatch(login))
            return AuthResult.Fail("Логін може містити лише латинські літери, цифри та символи _ . -");
        if (password.Length < MinPasswordLength)
            return AuthResult.Fail($"Пароль має містити щонайменше {MinPasswordLength} символи.");
        if (password != confirm)
            return AuthResult.Fail("Паролі не співпадають.");
        if (_users.Exists(login))
            return AuthResult.Fail("Користувач з таким логіном уже існує.");

        var (hash, salt) = PasswordHasher.Hash(password);
        return AuthResult.Ok(_users.Add(login, hash, salt));
    }

    public AuthResult Login(string? login, string? password)
    {
        login = login?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            return AuthResult.Fail("Заповніть логін і пароль.");

        var user = _users.FindByLogin(login);
        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
            return AuthResult.Fail("Невірний логін або пароль.");

        return AuthResult.Ok(user);
    }

    public User LoginAsGuest() => User.Guest();
}

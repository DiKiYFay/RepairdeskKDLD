namespace MusicPlayer.Models;

/// <summary>Зареєстрований користувач або гість.</summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>Гість: Id = 0, дані не зберігаються в базу.</summary>
    public bool IsGuest => Id == 0;

    public static User Guest() => new() { Id = 0, Login = "Гість", CreatedAt = DateTime.Now };
}

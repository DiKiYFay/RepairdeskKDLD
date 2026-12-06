using System.Globalization;
using MusicPlayer.Models;

namespace MusicPlayer.Data;

/// <summary>CRUD для таблиці Users.</summary>
public class UserRepository
{
    private readonly Database _db;
    public UserRepository(Database db) => _db = db;

    public User? FindByLogin(string login)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Login, PasswordHash, Salt, CreatedAt FROM Users WHERE Login = $l";
        cmd.Parameters.AddWithValue("$l", login);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            Id = r.GetInt32(0),
            Login = r.GetString(1),
            PasswordHash = r.GetString(2),
            Salt = r.GetString(3),
            CreatedAt = DateTime.Parse(r.GetString(4), CultureInfo.InvariantCulture)
        };
    }

    public bool Exists(string login) => FindByLogin(login) != null;

    public User Add(string login, string hash, string salt)
    {
        var user = new User { Login = login, PasswordHash = hash, Salt = salt, CreatedAt = DateTime.Now };
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Users (Login, PasswordHash, Salt, CreatedAt) VALUES ($l, $h, $s, $c);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$l", login);
        cmd.Parameters.AddWithValue("$h", hash);
        cmd.Parameters.AddWithValue("$s", salt);
        cmd.Parameters.AddWithValue("$c", user.CreatedAt.ToString("o", CultureInfo.InvariantCulture));
        user.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return user;
    }
}

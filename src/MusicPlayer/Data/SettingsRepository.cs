using MusicPlayer.Models;

namespace MusicPlayer.Data;

/// <summary>Налаштування користувача: гучність і режим повтору.</summary>
public class SettingsRepository
{
    private readonly Database _db;
    public SettingsRepository(Database db) => _db = db;

    public (int Volume, RepeatMode Repeat) Get(int userId)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Volume, Repeat FROM Settings WHERE UserId = $u";
        cmd.Parameters.AddWithValue("$u", userId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return (70, RepeatMode.None);
        return (r.GetInt32(0), (RepeatMode)r.GetInt32(1));
    }

    public void Save(int userId, int volume, RepeatMode repeat)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Settings (UserId, Volume, Repeat) VALUES ($u, $v, $r)
            ON CONFLICT(UserId) DO UPDATE SET Volume = excluded.Volume, Repeat = excluded.Repeat
            """;
        cmd.Parameters.AddWithValue("$u", userId);
        cmd.Parameters.AddWithValue("$v", volume);
        cmd.Parameters.AddWithValue("$r", (int)repeat);
        cmd.ExecuteNonQuery();
    }
}

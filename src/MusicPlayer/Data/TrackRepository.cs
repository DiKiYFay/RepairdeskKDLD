using System.Globalization;
using MusicPlayer.Models;

namespace MusicPlayer.Data;

/// <summary>Збереження бібліотеки треків та улюблених для зареєстрованого користувача.</summary>
public class TrackRepository
{
    private readonly Database _db;
    public TrackRepository(Database db) => _db = db;

    public List<Track> GetByUser(int userId)
    {
        var list = new List<Track>();
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, UserId, FilePath, Title, DurationMs, AddedAt, IsFavorite
            FROM Tracks WHERE UserId = $u ORDER BY Id
            """;
        cmd.Parameters.AddWithValue("$u", userId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Track
            {
                Id = r.GetInt32(0),
                UserId = r.GetInt32(1),
                FilePath = r.GetString(2),
                Title = r.GetString(3),
                Duration = TimeSpan.FromMilliseconds(r.GetInt64(4)),
                AddedAt = DateTime.Parse(r.GetString(5), CultureInfo.InvariantCulture),
                IsFavorite = r.GetInt32(6) == 1
            });
        }
        return list;
    }

    /// <summary>Додає трек; якщо такий файл уже є у користувача — повертає false.</summary>
    public bool Add(Track track)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT OR IGNORE INTO Tracks (UserId, FilePath, Title, DurationMs, AddedAt, IsFavorite)
            VALUES ($u, $p, $t, $d, $a, $f);
            """;
        cmd.Parameters.AddWithValue("$u", track.UserId);
        cmd.Parameters.AddWithValue("$p", track.FilePath);
        cmd.Parameters.AddWithValue("$t", track.Title);
        cmd.Parameters.AddWithValue("$d", (long)track.Duration.TotalMilliseconds);
        cmd.Parameters.AddWithValue("$a", track.AddedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$f", track.IsFavorite ? 1 : 0);
        if (cmd.ExecuteNonQuery() == 0) return false;
        cmd.CommandText = "SELECT last_insert_rowid()";
        cmd.Parameters.Clear();
        track.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return true;
    }

    public void SetFavorite(int trackId, bool favorite)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Tracks SET IsFavorite = $f WHERE Id = $id";
        cmd.Parameters.AddWithValue("$f", favorite ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", trackId);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int trackId)
    {
        using var conn = _db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Tracks WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", trackId);
        cmd.ExecuteNonQuery();
    }
}

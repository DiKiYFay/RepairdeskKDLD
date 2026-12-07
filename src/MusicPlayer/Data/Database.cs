using Microsoft.Data.Sqlite;

namespace MusicPlayer.Data;

/// <summary>
/// Підключення до SQLite бази та створення схеми.
/// Файл бази: musicplayer.db поруч із exe (або шлях, переданий у конструктор — для тестів).
/// </summary>
public class Database
{
    public string ConnectionString { get; }
    public string FilePath { get; }

    public Database(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "musicplayer.db");
        ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            ForeignKeys = true
        }.ToString();
        EnsureCreated();
    }

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    private void EnsureCreated()
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Login        TEXT    NOT NULL UNIQUE COLLATE NOCASE,
                PasswordHash TEXT    NOT NULL,
                Salt         TEXT    NOT NULL,
                CreatedAt    TEXT    NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Tracks (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId     INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
                FilePath   TEXT    NOT NULL,
                Title      TEXT    NOT NULL,
                DurationMs INTEGER NOT NULL DEFAULT 0,
                AddedAt    TEXT    NOT NULL,
                IsFavorite INTEGER NOT NULL DEFAULT 0,
                UNIQUE(UserId, FilePath)
            );
            CREATE TABLE IF NOT EXISTS Settings (
                UserId INTEGER PRIMARY KEY REFERENCES Users(Id) ON DELETE CASCADE,
                Volume INTEGER NOT NULL DEFAULT 70,
                Repeat INTEGER NOT NULL DEFAULT 0
            );
            """;
        cmd.ExecuteNonQuery();
    }
}

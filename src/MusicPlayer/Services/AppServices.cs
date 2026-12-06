using MusicPlayer.Data;

namespace MusicPlayer.Services;

/// <summary>Точка складання залежностей (одна база на весь застосунок).</summary>
public class AppServices
{
    public Database Db { get; }
    public UserRepository Users { get; }
    public TrackRepository Tracks { get; }
    public SettingsRepository Settings { get; }
    public AuthService Auth { get; }

    public AppServices(string? dbPath = null)
    {
        Db = new Database(dbPath);
        Users = new UserRepository(Db);
        Tracks = new TrackRepository(Db);
        Settings = new SettingsRepository(Db);
        Auth = new AuthService(Users);
    }
}

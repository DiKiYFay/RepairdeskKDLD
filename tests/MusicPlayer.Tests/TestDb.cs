using MusicPlayer.Services;

namespace MusicPlayer.Tests;

/// <summary>Тимчасова SQLite база для кожного тесту; видаляється після завершення.</summary>
public sealed class TestDb : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"mp_test_{Guid.NewGuid():N}.db");
    public AppServices Services { get; }

    public TestDb() => Services = new AppServices(Path);

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { File.Delete(Path); } catch { /* ignore */ }
    }
}

/// <summary>Генерує короткі WAV-файли для тестів імпорту.</summary>
public sealed class TempAudio : IDisposable
{
    public string Dir { get; } = Directory.CreateTempSubdirectory("mp_audio_").FullName;

    public string Wav(string name, int seconds = 1)
    {
        string path = System.IO.Path.Combine(Dir, name);
        const int rate = 8000;
        int n = rate * seconds;
        using var w = new BinaryWriter(File.Create(path));
        w.Write("RIFF"u8.ToArray()); w.Write(36 + n * 2); w.Write("WAVEfmt "u8.ToArray());
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8.ToArray()); w.Write(n * 2);
        for (int i = 0; i < n; i++) w.Write((short)(3000 * Math.Sin(2 * Math.PI * 440 * i / rate)));
        return path;
    }

    public string Text(string name, string content = "not audio")
    {
        string path = System.IO.Path.Combine(Dir, name);
        File.WriteAllText(path, content);
        return path;
    }

    public void Dispose()
    {
        try { Directory.Delete(Dir, true); } catch { /* ignore */ }
    }
}

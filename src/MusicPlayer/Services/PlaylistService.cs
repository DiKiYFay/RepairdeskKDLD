using MusicPlayer.Models;

namespace MusicPlayer.Services;

/// <summary>
/// Логіка списку відтворення: поточний індекс, наступний/попередній трек, режим повтору,
/// фільтр "лише улюблені". Не залежить від UI та NAudio — зручно тестувати.
/// </summary>
public class PlaylistService
{
    private readonly List<Track> _tracks = new();

    public IReadOnlyList<Track> Tracks => _tracks;
    public int CurrentIndex { get; private set; } = -1;
    public RepeatMode Repeat { get; set; } = RepeatMode.None;
    public bool FavoritesOnly { get; set; }

    public Track? Current => CurrentIndex >= 0 && CurrentIndex < _tracks.Count ? _tracks[CurrentIndex] : null;

    /// <summary>Треки, які зараз видно у списку (з урахуванням фільтра улюблених).</summary>
    public List<Track> Visible => FavoritesOnly ? _tracks.Where(t => t.IsFavorite).ToList() : _tracks.ToList();

    public void Load(IEnumerable<Track> tracks)
    {
        _tracks.Clear();
        _tracks.AddRange(tracks);
        CurrentIndex = -1;
    }

    public void Add(Track track) => _tracks.Add(track);

    public bool Contains(string filePath) =>
        _tracks.Any(t => string.Equals(t.FilePath, filePath, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Той самий файл з іншої папки: однакова назва файлу і однаковий розмір.
    /// </summary>
    public bool ContainsSameFile(string filePath)
    {
        if (!File.Exists(filePath)) return false;
        string name = Path.GetFileName(filePath);
        long size = new FileInfo(filePath).Length;
        return _tracks.Any(t =>
            string.Equals(Path.GetFileName(t.FilePath), name, StringComparison.OrdinalIgnoreCase) &&
            File.Exists(t.FilePath) && new FileInfo(t.FilePath).Length == size);
    }

    public void Remove(Track track)
    {
        int idx = _tracks.IndexOf(track);
        if (idx < 0) return;
        _tracks.RemoveAt(idx);
        if (idx < CurrentIndex) CurrentIndex--;
        else if (idx == CurrentIndex) CurrentIndex = -1;
    }

    public void Select(Track track) => CurrentIndex = _tracks.IndexOf(track);

    /// <summary>
    /// Наступний трек при натисканні кнопки "Далі": завжди переходить далі,
    /// по колу, якщо повтор All; в кінці списку при None/One повертає null.
    /// </summary>
    public Track? Next() => Step(+1, manual: true);

    /// <summary>Попередній трек (кнопка "Назад").</summary>
    public Track? Previous() => Step(-1, manual: true);

    /// <summary>
    /// Що грати, коли поточний трек дограв до кінця:
    /// One — той самий; All — наступний по колу; None — наступний або null в кінці.
    /// </summary>
    public Track? OnTrackFinished()
    {
        if (Repeat == RepeatMode.One && Current != null) return Current;
        return Step(+1, manual: false);
    }

    public RepeatMode CycleRepeat()
    {
        Repeat = Repeat switch
        {
            RepeatMode.None => RepeatMode.All,
            RepeatMode.All => RepeatMode.One,
            _ => RepeatMode.None
        };
        return Repeat;
    }

    private Track? Step(int dir, bool manual)
    {
        var order = Visible;
        if (order.Count == 0) return null;

        int pos = Current == null ? -1 : order.IndexOf(Current);
        int next;
        if (pos < 0)
            next = dir > 0 ? 0 : order.Count - 1;
        else
            next = pos + dir;

        if (next >= order.Count || next < 0)
        {
            bool wrap = Repeat == RepeatMode.All || (manual && dir < 0);
            if (!wrap) return null;
            next = (next + order.Count) % order.Count;
        }

        CurrentIndex = _tracks.IndexOf(order[next]);
        return Current;
    }
}

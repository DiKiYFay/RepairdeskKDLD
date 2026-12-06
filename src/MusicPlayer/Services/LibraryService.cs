using MusicPlayer.Data;
using MusicPlayer.Models;

namespace MusicPlayer.Services;

/// <summary>
/// Бібліотека треків поточного користувача.
/// Для зареєстрованого — все зберігається в базу (треки, дата завантаження, улюблені, налаштування).
/// Для гостя — лише в пам'яті, після виходу нічого не зберігається.
/// </summary>
public class LibraryService
{
    public static readonly string[] SupportedExtensions = { ".mp3", ".wav", ".aiff", ".aif", ".wma", ".m4a", ".aac" };
    public const string FileDialogFilter =
        "Аудіофайли|*.mp3;*.wav;*.aiff;*.aif;*.wma;*.m4a;*.aac|Усі файли|*.*";

    private readonly TrackRepository _tracks;
    private readonly SettingsRepository _settings;

    public User User { get; }

    public LibraryService(User user, TrackRepository tracks, SettingsRepository settings)
    {
        User = user;
        _tracks = tracks;
        _settings = settings;
    }

    public List<Track> LoadLibrary() => User.IsGuest ? new List<Track>() : _tracks.GetByUser(User.Id);

    public static bool IsSupported(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    /// <summary>
    /// Імпортує файли у плейлист. Повертає додані треки та список пропущених файлів з причиною.
    /// </summary>
    public (List<Track> Added, List<string> Skipped) Import(IEnumerable<string> paths, PlaylistService playlist,
        Func<string, TimeSpan?>? durationReader = null)
    {
        durationReader ??= PlayerService.TryReadDuration;
        var added = new List<Track>();
        var skipped = new List<string>();

        foreach (var path in paths)
        {
            string name = Path.GetFileName(path);
            if (!File.Exists(path)) { skipped.Add($"{name}: файл не знайдено"); continue; }
            if (!IsSupported(path)) { skipped.Add($"{name}: непідтримуваний формат"); continue; }
            if (playlist.Contains(path) || playlist.ContainsSameFile(path))
            {
                skipped.Add($"{name}: вже є у списку");
                continue;
            }

            var duration = durationReader(path);
            if (duration == null)
            {
                skipped.Add($"{name}: файл пошкоджений або не є аудіофайлом");
                continue;
            }

            var track = new Track
            {
                UserId = User.Id,
                FilePath = path,
                Title = Path.GetFileNameWithoutExtension(path),
                Duration = duration.Value,
                AddedAt = DateTime.Now
            };
            if (!User.IsGuest) _tracks.Add(track);
            playlist.Add(track);
            added.Add(track);
        }
        return (added, skipped);
    }

    public void SetFavorite(Track track, bool favorite)
    {
        track.IsFavorite = favorite;
        if (!User.IsGuest && track.Id > 0) _tracks.SetFavorite(track.Id, favorite);
    }

    public void ToggleFavorite(Track track) => SetFavorite(track, !track.IsFavorite);

    public void Remove(Track track, PlaylistService playlist)
    {
        playlist.Remove(track);
        if (!User.IsGuest && track.Id > 0) _tracks.Remove(track.Id);
    }

    public (int Volume, RepeatMode Repeat) LoadSettings() =>
        User.IsGuest ? (70, RepeatMode.None) : _settings.Get(User.Id);

    public void SaveSettings(int volume, RepeatMode repeat)
    {
        if (!User.IsGuest) _settings.Save(User.Id, volume, repeat);
    }
}

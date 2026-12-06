namespace MusicPlayer.Models;

/// <summary>Аудіотрек у бібліотеці користувача.</summary>
public class Track
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public DateTime AddedAt { get; set; }
    public bool IsFavorite { get; set; }

    public bool FileExists => File.Exists(FilePath);

    public override string ToString()
    {
        string star = IsFavorite ? "★ " : "";
        string dur = Duration == TimeSpan.Zero ? "--:--" : Duration.ToString(Duration.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss");
        return $"{star}{Title} [{dur}]";
    }
}

namespace MusicPlayer.Models;

/// <summary>Режим повтору.</summary>
public enum RepeatMode
{
    /// <summary>Без повтору: після останнього треку зупинка.</summary>
    None = 0,
    /// <summary>Повтор поточного треку.</summary>
    One = 1,
    /// <summary>Повтор усього списку.</summary>
    All = 2
}

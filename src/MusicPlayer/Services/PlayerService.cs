using NAudio.Wave;
using MusicPlayer.Models;
using NPlaybackState = NAudio.Wave.PlaybackState;
using PlaybackState = MusicPlayer.Models.PlaybackState;

namespace MusicPlayer.Services;

/// <summary>
/// Обгортка над NAudio: відтворення, пауза, стоп, гучність, перемотування.
/// Подія TrackFinished виникає лише коли трек дограв до кінця (не при ручному стопі).
/// </summary>
public sealed class PlayerService : IDisposable
{
    private WaveOutEvent? _output;
    private AudioFileReader? _reader;
    private bool _manualStop;
    private int _volume = 70;
    private bool _muted;

    public Track? CurrentTrack { get; private set; }
    public PlaybackState State { get; private set; } = PlaybackState.Stopped;

    public event EventHandler? TrackFinished;
    public event EventHandler? StateChanged;
    public event EventHandler<string>? PlaybackError;

    /// <summary>Гучність 0..100.</summary>
    public int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            ApplyVolume();
        }
    }

    /// <summary>Вимкнення звуку без втрати встановленої гучності.</summary>
    public bool Muted
    {
        get => _muted;
        set
        {
            _muted = value;
            ApplyVolume();
        }
    }

    public bool ToggleMute() => Muted = !Muted;

    /// <summary>Гучність, яку реально чути (0, якщо звук вимкнено).</summary>
    public int EffectiveVolume => _muted ? 0 : _volume;

    private void ApplyVolume()
    {
        if (_reader != null) _reader.Volume = EffectiveVolume / 100f;
    }

    public TimeSpan Position
    {
        get => _reader?.CurrentTime ?? TimeSpan.Zero;
        set
        {
            if (_reader == null) return;
            if (value < TimeSpan.Zero) value = TimeSpan.Zero;
            if (value > _reader.TotalTime) value = _reader.TotalTime;
            _reader.CurrentTime = value;
        }
    }

    public TimeSpan Duration => _reader?.TotalTime ?? TimeSpan.Zero;

    /// <summary>Починає відтворення треку з початку.</summary>
    public bool Play(Track track)
    {
        Stop();
        if (!File.Exists(track.FilePath))
        {
            PlaybackError?.Invoke(this, $"Файл не знайдено: {track.FilePath}");
            return false;
        }
        try
        {
            _reader = new AudioFileReader(track.FilePath) { Volume = EffectiveVolume / 100f };
            _output = new WaveOutEvent();
            _output.PlaybackStopped += OnPlaybackStopped;
            _output.Init(_reader);
            _manualStop = false;
            _output.Play();
            CurrentTrack = track;
            if (track.Duration == TimeSpan.Zero) track.Duration = _reader.TotalTime;
            SetState(PlaybackState.Playing);
            return true;
        }
        catch (Exception ex)
        {
            DisposeAudio();
            PlaybackError?.Invoke(this, $"Не вдалося відтворити \"{track.Title}\": файл пошкоджений або формат не підтримується.");
            System.Diagnostics.Debug.WriteLine(ex);
            return false;
        }
    }

    public void Pause()
    {
        if (_output == null || State != PlaybackState.Playing) return;
        _output.Pause();
        SetState(PlaybackState.Paused);
    }

    public void Resume()
    {
        if (_output == null || State != PlaybackState.Paused) return;
        _output.Play();
        SetState(PlaybackState.Playing);
    }

    /// <summary>Пауза, якщо грає; продовження, якщо на паузі.</summary>
    public void TogglePause()
    {
        if (State == PlaybackState.Playing) Pause();
        else if (State == PlaybackState.Paused) Resume();
    }

    public void Stop()
    {
        if (_output != null)
        {
            _manualStop = true;
            _output.Stop();
        }
        DisposeAudio();
        CurrentTrack = null;
        SetState(PlaybackState.Stopped);
    }

    /// <summary>
    /// Тривалість файлу без відтворення (для бібліотеки).
    /// null — файл неможливо прочитати як аудіо (пошкоджений або інший формат).
    /// </summary>
    public static TimeSpan? TryReadDuration(string path)
    {
        try
        {
            using var r = new AudioFileReader(path);
            return r.TotalTime;
        }
        catch
        {
            return null;
        }
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (e.Exception != null)
            PlaybackError?.Invoke(this, e.Exception.Message);

        if (_manualStop) return;
        // трек дограв до кінця
        DisposeAudio();
        SetState(PlaybackState.Stopped);
        TrackFinished?.Invoke(this, EventArgs.Empty);
    }

    private void SetState(PlaybackState s)
    {
        if (State == s) return;
        State = s;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DisposeAudio()
    {
        if (_output != null)
        {
            _output.PlaybackStopped -= OnPlaybackStopped;
            _output.Dispose();
            _output = null;
        }
        _reader?.Dispose();
        _reader = null;
    }

    public void Dispose() => Stop();
}

using MusicPlayer.Models;
using MusicPlayer.Services;

namespace MusicPlayer.Tests;

public class PlaylistServiceTests
{
    private static List<Track> Tracks(int n) =>
        Enumerable.Range(1, n).Select(i => new Track { Id = i, Title = $"T{i}", FilePath = $@"C:\m\t{i}.mp3" }).ToList();

    private static (PlaylistService p, List<Track> t) Make(int n = 3)
    {
        var t = Tracks(n);
        var p = new PlaylistService();
        p.Load(t);
        return (p, t);
    }

    [Fact]
    public void Empty_NextAndPrevReturnNull()
    {
        var p = new PlaylistService();
        Assert.Null(p.Next());
        Assert.Null(p.Previous());
        Assert.Null(p.OnTrackFinished());
    }

    [Fact]
    public void Next_FromNothing_StartsWithFirst()
    {
        var (p, t) = Make();
        Assert.Same(t[0], p.Next());
        Assert.Same(t[1], p.Next());
    }

    [Fact]
    public void Previous_FromNothing_StartsWithLast()
    {
        var (p, t) = Make();
        Assert.Same(t[2], p.Previous());
    }

    [Fact]
    public void RepeatNone_AtEnd_NextReturnsNull()
    {
        var (p, t) = Make();
        p.Select(t[2]);
        Assert.Null(p.Next());
        Assert.Null(p.OnTrackFinished());
    }

    [Fact]
    public void RepeatAll_AtEnd_WrapsToFirst()
    {
        var (p, t) = Make();
        p.Repeat = RepeatMode.All;
        p.Select(t[2]);
        Assert.Same(t[0], p.OnTrackFinished());
    }

    [Fact]
    public void RepeatOne_TrackFinished_ReturnsSameTrack()
    {
        var (p, t) = Make();
        p.Repeat = RepeatMode.One;
        p.Select(t[1]);
        Assert.Same(t[1], p.OnTrackFinished());
    }

    [Fact]
    public void RepeatOne_ManualNext_StillMovesForward()
    {
        var (p, t) = Make();
        p.Repeat = RepeatMode.One;
        p.Select(t[0]);
        Assert.Same(t[1], p.Next());
    }

    [Fact]
    public void Previous_AtStart_WrapsToLast()
    {
        var (p, t) = Make();
        p.Select(t[0]);
        Assert.Same(t[2], p.Previous());
    }

    [Fact]
    public void CycleRepeat_GoesNoneAllOneNone()
    {
        var p = new PlaylistService();
        Assert.Equal(RepeatMode.All, p.CycleRepeat());
        Assert.Equal(RepeatMode.One, p.CycleRepeat());
        Assert.Equal(RepeatMode.None, p.CycleRepeat());
    }

    [Fact]
    public void FavoritesOnly_SkipsNonFavorites()
    {
        var (p, t) = Make(4);
        t[1].IsFavorite = true;
        t[3].IsFavorite = true;
        p.FavoritesOnly = true;
        Assert.Equal(2, p.Visible.Count);
        Assert.Same(t[1], p.Next());
        Assert.Same(t[3], p.Next());
        Assert.Null(p.Next());
    }

    [Fact]
    public void FavoritesOnly_CurrentNotFavorite_NextGoesToFirstFavorite()
    {
        var (p, t) = Make(3);
        t[2].IsFavorite = true;
        p.Select(t[0]);
        p.FavoritesOnly = true;
        Assert.Same(t[2], p.Next());
    }

    [Fact]
    public void Remove_BeforeCurrent_KeepsCurrentTrack()
    {
        var (p, t) = Make();
        p.Select(t[2]);
        p.Remove(t[0]);
        Assert.Same(t[2], p.Current);
    }

    [Fact]
    public void Remove_Current_ResetsCurrent()
    {
        var (p, t) = Make();
        p.Select(t[1]);
        p.Remove(t[1]);
        Assert.Null(p.Current);
        Assert.Equal(2, p.Tracks.Count);
    }

    [Fact]
    public void Contains_IsCaseInsensitive()
    {
        var (p, _) = Make();
        Assert.True(p.Contains(@"c:\M\T1.MP3"));
        Assert.False(p.Contains(@"C:\m\t9.mp3"));
    }
}

using MusicPlayer.Models;
using MusicPlayer.Services;

namespace MusicPlayer.Tests;

/// <summary>KAN-18: перемішування в PlaylistService і вимкнення звуку в PlayerService.</summary>
public class ShuffleMuteTests
{
    private static List<Track> Tracks(int n) =>
        Enumerable.Range(1, n).Select(i => new Track { Id = i, Title = $"T{i}", FilePath = $@"C:\m\t{i}.mp3" }).ToList();

    private static (PlaylistService p, List<Track> t) Make(int n, int seed = 42)
    {
        var t = Tracks(n);
        var p = new PlaylistService(new Random(seed)) { Shuffle = true };
        p.Load(t);
        return (p, t);
    }

    [Fact]
    public void ToggleShuffle_SwitchesFlag()
    {
        var p = new PlaylistService();
        Assert.False(p.Shuffle);
        Assert.True(p.ToggleShuffle());
        Assert.True(p.Shuffle);
        Assert.False(p.ToggleShuffle());
        Assert.False(p.Shuffle);
    }

    [Fact]
    public void Shuffle_OneLap_PlaysEveryTrackOnce()
    {
        var (p, t) = Make(10);
        var played = new List<Track>();
        for (var tr = p.Next(); tr != null; tr = p.Next()) played.Add(tr);

        Assert.Equal(10, played.Count);
        Assert.Equal(t.OrderBy(x => x.Id), played.OrderBy(x => x.Id));
    }

    [Fact]
    public void Shuffle_SameSeed_SameOrder()
    {
        var (a, _) = Make(8, seed: 7);
        var (b, _) = Make(8, seed: 7);
        var orderA = Enumerable.Range(0, 8).Select(_ => a.Next()!.Id).ToList();
        var orderB = Enumerable.Range(0, 8).Select(_ => b.Next()!.Id).ToList();
        Assert.Equal(orderA, orderB);
    }

    [Fact]
    public void Shuffle_OrderDiffersFromSequential()
    {
        var (p, t) = Make(10);
        var order = Enumerable.Range(0, 10).Select(_ => p.Next()!).ToList();
        Assert.NotEqual(t, order);
    }

    [Fact]
    public void Shuffle_CurrentTrackStaysFirst_WhenEnabled()
    {
        var t = Tracks(6);
        var p = new PlaylistService(new Random(1));
        p.Load(t);
        p.Select(t[3]);
        p.Shuffle = true;

        Assert.Same(t[3], p.PlayOrder()[0]);
    }

    [Fact]
    public void Shuffle_PreviousGoesBackInShuffledOrder()
    {
        var (p, _) = Make(6);
        var first = p.Next();
        var second = p.Next();
        Assert.NotSame(first, second);
        Assert.Same(first, p.Previous());
    }

    [Fact]
    public void Shuffle_RepeatAll_NewLapHasNoImmediateRepeat()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var (p, _) = Make(4, seed);
            p.Repeat = RepeatMode.All;
            Track? prev = null;
            for (int i = 0; i < 4 * 5; i++)
            {
                var cur = p.OnTrackFinished();
                Assert.NotNull(cur);
                Assert.NotSame(prev, cur);
                prev = cur;
            }
        }
    }

    [Fact]
    public void Shuffle_RepeatNone_EndsAfterOneLap()
    {
        var (p, _) = Make(5);
        for (int i = 0; i < 5; i++) Assert.NotNull(p.OnTrackFinished());
        Assert.Null(p.OnTrackFinished());
    }

    [Fact]
    public void Shuffle_RespectsFavoritesOnly()
    {
        var (p, t) = Make(6);
        t[1].IsFavorite = t[4].IsFavorite = true;
        p.FavoritesOnly = true;

        var played = new List<Track>();
        for (var tr = p.Next(); tr != null; tr = p.Next()) played.Add(tr);

        Assert.Equal(2, played.Count);
        Assert.All(played, x => Assert.True(x.IsFavorite));
    }

    [Fact]
    public void Load_ResetsShuffledOrder()
    {
        var (p, _) = Make(5);
        p.Next();
        var fresh = Tracks(3);
        p.Load(fresh);

        Assert.Equal(3, p.PlayOrder().Count);
        Assert.All(p.PlayOrder(), x => Assert.Contains(x, fresh));
    }

    [Fact]
    public void Mute_EffectiveVolumeIsZero_VolumeKept()
    {
        using var player = new PlayerService();
        player.Volume = 55;

        Assert.True(player.ToggleMute());
        Assert.True(player.Muted);
        Assert.Equal(0, player.EffectiveVolume);
        Assert.Equal(55, player.Volume);
    }

    [Fact]
    public void Unmute_RestoresPreviousVolume()
    {
        using var player = new PlayerService();
        player.Volume = 40;
        player.ToggleMute();
        Assert.False(player.ToggleMute());
        Assert.Equal(40, player.EffectiveVolume);
    }

    [Fact]
    public void VolumeChangeWhileMuted_AppliesAfterUnmute()
    {
        using var player = new PlayerService();
        player.Muted = true;
        player.Volume = 90;
        Assert.Equal(0, player.EffectiveVolume);

        player.Muted = false;
        Assert.Equal(90, player.EffectiveVolume);
    }
}

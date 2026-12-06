using MusicPlayer.Models;
using MusicPlayer.Services;

namespace MusicPlayer.Tests;

public class LibraryServiceTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly TempAudio _audio = new();

    public void Dispose()
    {
        _db.Dispose();
        _audio.Dispose();
    }

    private LibraryService LibFor(User u) => new(u, _db.Services.Tracks, _db.Services.Settings);
    private User NewUser(string login = "demo") => _db.Services.Auth.Register(login, "1234", "1234").User!;

    [Fact]
    public void Import_ValidFiles_AddsTracksWithDurationAndDate()
    {
        var lib = LibFor(NewUser());
        var pl = new PlaylistService();
        var (added, skipped) = lib.Import(new[] { _audio.Wav("a.wav", 2), _audio.Wav("b.wav") }, pl);

        Assert.Equal(2, added.Count);
        Assert.Empty(skipped);
        Assert.Equal("a", added[0].Title);
        Assert.InRange(added[0].Duration.TotalSeconds, 1.9, 2.1);
        Assert.Equal(DateTime.Today, added[0].AddedAt.Date);
    }

    [Fact]
    public void Import_SkipsMissingUnsupportedAndDuplicatePaths()
    {
        var lib = LibFor(NewUser());
        var pl = new PlaylistService();
        string a = _audio.Wav("a.wav");
        var (added, skipped) = lib.Import(new[] { a, a, _audio.Text("notes.txt"), @"C:\nope\x.mp3" }, pl);

        Assert.Single(added);
        Assert.Equal(3, skipped.Count);
    }

    [Fact]
    public void RegisteredUser_LibraryFavoritesAndSettings_ArePersisted()
    {
        var user = NewUser();
        var lib = LibFor(user);
        var pl = new PlaylistService();
        var (added, _) = lib.Import(new[] { _audio.Wav("a.wav"), _audio.Wav("b.wav") }, pl);
        lib.SetFavorite(added[1], true);
        lib.SaveSettings(25, RepeatMode.One);

        var again = LibFor(_db.Services.Auth.Login("demo", "1234").User!);
        var tracks = again.LoadLibrary();
        Assert.Equal(2, tracks.Count);
        Assert.False(tracks[0].IsFavorite);
        Assert.True(tracks[1].IsFavorite);
        Assert.Equal((25, RepeatMode.One), again.LoadSettings());
    }

    [Fact]
    public void Libraries_AreIsolatedBetweenUsers()
    {
        var libA = LibFor(NewUser("user_a"));
        libA.Import(new[] { _audio.Wav("a.wav") }, new PlaylistService());
        var libB = LibFor(NewUser("user_b"));
        Assert.Empty(libB.LoadLibrary());
    }

    [Fact]
    public void Guest_NothingIsPersisted()
    {
        var guest = LibFor(User.Guest());
        var pl = new PlaylistService();
        guest.Import(new[] { _audio.Wav("a.wav") }, pl);
        guest.SetFavorite(pl.Tracks[0], true);
        guest.SaveSettings(10, RepeatMode.All);

        Assert.Single(pl.Tracks);                       // у пам'яті є
        Assert.Empty(LibFor(User.Guest()).LoadLibrary()); // у базі немає
        Assert.Equal((70, RepeatMode.None), LibFor(User.Guest()).LoadSettings());
    }

    [Fact]
    public void Remove_DeletesFromPlaylistAndDatabase()
    {
        var lib = LibFor(NewUser());
        var pl = new PlaylistService();
        var (added, _) = lib.Import(new[] { _audio.Wav("a.wav"), _audio.Wav("b.wav") }, pl);
        lib.Remove(added[0], pl);

        Assert.Single(pl.Tracks);
        Assert.Single(lib.LoadLibrary());
    }

    [Fact]
    public void ToggleFavorite_FlipsAndPersists()
    {
        var lib = LibFor(NewUser());
        var pl = new PlaylistService();
        var t = lib.Import(new[] { _audio.Wav("a.wav") }, pl).Added[0];
        lib.ToggleFavorite(t);
        Assert.True(lib.LoadLibrary()[0].IsFavorite);
        lib.ToggleFavorite(t);
        Assert.False(lib.LoadLibrary()[0].IsFavorite);
    }

    [Theory]
    [InlineData("song.MP3", true)]
    [InlineData("song.wav", true)]
    [InlineData("song.flac", false)]
    [InlineData("song.txt", false)]
    [InlineData("song", false)]
    public void IsSupported_ChecksExtension(string file, bool expected) =>
        Assert.Equal(expected, LibraryService.IsSupported(file));
}

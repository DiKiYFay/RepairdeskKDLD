namespace MusicPlayer.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly TestDb _db = new();
    private Services.AuthService Auth => _db.Services.Auth;

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Register_ValidData_CreatesUser()
    {
        var r = Auth.Register("bohdan", "1234", "1234");
        Assert.True(r.Success);
        Assert.True(r.User!.Id > 0);
        Assert.False(r.User.IsGuest);
    }

    [Theory]
    [InlineData("", "1234", "1234")]
    [InlineData("   ", "1234", "1234")]
    [InlineData("user", "", "")]
    [InlineData("ab", "1234", "1234")]                 // логін закороткий
    [InlineData("богдан", "1234", "1234")]             // кирилиця
    [InlineData("user name", "1234", "1234")]          // пробіл
    [InlineData("user", "123", "123")]                 // пароль закороткий
    [InlineData("user", "1234", "12345")]              // не співпадають
    public void Register_InvalidData_Fails(string login, string pass, string confirm)
    {
        var r = Auth.Register(login, pass, confirm);
        Assert.False(r.Success);
        Assert.False(string.IsNullOrWhiteSpace(r.Error));
    }

    [Fact]
    public void Register_TooLongLogin_Fails() =>
        Assert.False(Auth.Register(new string('a', 33), "1234", "1234").Success);

    [Fact]
    public void Register_DuplicateLoginDifferentCase_Fails()
    {
        Assert.True(Auth.Register("demo", "1234", "1234").Success);
        var r = Auth.Register("DEMO", "1234", "1234");
        Assert.False(r.Success);
        Assert.Contains("існує", r.Error);
    }

    [Fact]
    public void Login_CorrectCredentials_WithSpacesAndOtherCase_Succeeds()
    {
        Auth.Register("demo", "pass1", "pass1");
        var r = Auth.Login("  Demo ", "pass1");
        Assert.True(r.Success);
        Assert.Equal("demo", r.User!.Login);
    }

    [Theory]
    [InlineData("demo", "wrong")]
    [InlineData("nobody", "pass1")]
    [InlineData("demo", "")]
    [InlineData("", "pass1")]
    public void Login_WrongCredentials_Fails(string login, string pass)
    {
        Auth.Register("demo", "pass1", "pass1");
        Assert.False(Auth.Login(login, pass).Success);
    }

    [Fact]
    public void Login_PasswordIsCaseSensitive()
    {
        Auth.Register("demo", "Pass1", "Pass1");
        Assert.False(Auth.Login("demo", "pass1").Success);
    }

    [Fact]
    public void Password_IsStoredHashedWithSalt()
    {
        Auth.Register("a_user", "secret", "secret");
        Auth.Register("b_user", "secret", "secret");
        var a = _db.Services.Users.FindByLogin("a_user")!;
        var b = _db.Services.Users.FindByLogin("b_user")!;
        Assert.NotEqual("secret", a.PasswordHash);
        Assert.NotEqual(a.PasswordHash, b.PasswordHash); // різна сіль
    }

    [Fact]
    public void Guest_HasIdZero()
    {
        var g = Auth.LoginAsGuest();
        Assert.True(g.IsGuest);
        Assert.Equal(0, g.Id);
    }
}

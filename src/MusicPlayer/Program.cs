using MusicPlayer.Forms;
using MusicPlayer.Services;

namespace MusicPlayer;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var services = new AppServices();

        // Цикл: вхід -> плеєр -> (вийти) -> знову вхід
        while (true)
        {
            using var login = new LoginForm(services.Auth);
            if (login.ShowDialog() != DialogResult.OK || login.LoggedUser == null) return;

            using var main = new MainForm(login.LoggedUser, services);
            Application.Run(main);
            if (!main.LogoutRequested) return;
        }
    }
}

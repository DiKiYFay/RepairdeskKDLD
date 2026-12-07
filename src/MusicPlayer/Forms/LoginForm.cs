using MusicPlayer.Models;
using MusicPlayer.Services;
using MusicPlayer.UI;

namespace MusicPlayer.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _auth;
    public User? LoggedUser { get; private set; }

    public LoginForm(AuthService auth)
    {
        _auth = auth;
        InitializeComponent();
        FormStyles.Apply(this, btnLogin);
        lblTitle.ForeColor = FormStyles.Accent;
        lblTitle.Left = (ClientSize.Width - lblTitle.PreferredWidth) / 2;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        var res = _auth.Login(txtLogin.Text, txtPassword.Text);
        if (!res.Success)
        {
            MessageBox.Show(res.Error, "Вхід", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Clear();
            return;
        }
        LoggedUser = res.User;
        DialogResult = DialogResult.OK;
    }

    private void btnGuest_Click(object? sender, EventArgs e)
    {
        LoggedUser = _auth.LoginAsGuest();
        DialogResult = DialogResult.OK;
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        using var reg = new RegisterForm(_auth);
        if (reg.ShowDialog(this) == DialogResult.OK && reg.RegisteredUser != null)
        {
            LoggedUser = reg.RegisteredUser;
            DialogResult = DialogResult.OK;
        }
    }
}

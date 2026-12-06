using MusicPlayer.Models;
using MusicPlayer.Services;

namespace MusicPlayer.Forms;

public partial class RegisterForm : Form
{
    private readonly AuthService _auth;
    public User? RegisteredUser { get; private set; }

    public RegisterForm(AuthService auth)
    {
        _auth = auth;
        InitializeComponent();
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        var res = _auth.Register(txtLogin.Text, txtPassword.Text, txtConfirm.Text);
        if (!res.Success)
        {
            MessageBox.Show(res.Error, "Реєстрація", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        MessageBox.Show($"Акаунт \"{res.User!.Login}\" створено.", "Реєстрація", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RegisteredUser = res.User;
        DialogResult = DialogResult.OK;
    }
}

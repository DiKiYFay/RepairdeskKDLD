namespace MusicPlayer.Forms;

partial class LoginForm
{
    private Label lblTitle = null!, lblLogin = null!, lblPassword = null!;
    private TextBox txtLogin = null!, txtPassword = null!;
    private Button btnLogin = null!, btnRegister = null!, btnGuest = null!;

    private void InitializeComponent()
    {
        lblTitle = new Label { Text = "Музичний плеєр", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(70, 15) };
        lblLogin = new Label { Text = "Логін", AutoSize = true, Location = new Point(30, 70) };
        txtLogin = new TextBox { Name = "txtLogin", Location = new Point(30, 90), Width = 260, MaxLength = 32 };
        lblPassword = new Label { Text = "Пароль", AutoSize = true, Location = new Point(30, 125) };
        txtPassword = new TextBox { Name = "txtPassword", Location = new Point(30, 145), Width = 260, UseSystemPasswordChar = true };
        btnLogin = new Button { Name = "btnLogin", Text = "Увійти", Location = new Point(30, 185), Size = new Size(260, 32) };
        btnRegister = new Button { Name = "btnRegister", Text = "Реєстрація", Location = new Point(30, 225), Size = new Size(125, 30) };
        btnGuest = new Button { Name = "btnGuest", Text = "Як гість", Location = new Point(165, 225), Size = new Size(125, 30) };

        btnLogin.Click += btnLogin_Click;
        btnRegister.Click += btnRegister_Click;
        btnGuest.Click += btnGuest_Click;

        AcceptButton = btnLogin;
        ClientSize = new Size(320, 275);
        Controls.AddRange(new Control[] { lblTitle, lblLogin, txtLogin, lblPassword, txtPassword, btnLogin, btnRegister, btnGuest });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Вхід";
    }
}

namespace MusicPlayer.Forms;

partial class RegisterForm
{
    private Label lblLogin = null!, lblPassword = null!, lblConfirm = null!;
    private TextBox txtLogin = null!, txtPassword = null!, txtConfirm = null!;
    private Button btnRegister = null!, btnCancel = null!;

    private void InitializeComponent()
    {
        lblLogin = new Label { Text = "Логін (3-32, латиниця, цифри, _ . -)", AutoSize = true, Location = new Point(30, 20) };
        txtLogin = new TextBox { Name = "txtLogin", Location = new Point(30, 40), Width = 260, MaxLength = 32 };
        lblPassword = new Label { Text = "Пароль (мін. 4 символи)", AutoSize = true, Location = new Point(30, 75) };
        txtPassword = new TextBox { Name = "txtPassword", Location = new Point(30, 95), Width = 260, UseSystemPasswordChar = true };
        lblConfirm = new Label { Text = "Повторіть пароль", AutoSize = true, Location = new Point(30, 130) };
        txtConfirm = new TextBox { Name = "txtConfirm", Location = new Point(30, 150), Width = 260, UseSystemPasswordChar = true };
        btnRegister = new Button { Name = "btnRegister", Text = "Зареєструватися", Location = new Point(30, 190), Size = new Size(160, 32) };
        btnCancel = new Button { Name = "btnCancel", Text = "Скасувати", Location = new Point(200, 190), Size = new Size(90, 32), DialogResult = DialogResult.Cancel };

        btnRegister.Click += btnRegister_Click;

        AcceptButton = btnRegister;
        CancelButton = btnCancel;
        ClientSize = new Size(320, 240);
        Controls.AddRange(new Control[] { lblLogin, txtLogin, lblPassword, txtPassword, lblConfirm, txtConfirm, btnRegister, btnCancel });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Реєстрація";
    }
}

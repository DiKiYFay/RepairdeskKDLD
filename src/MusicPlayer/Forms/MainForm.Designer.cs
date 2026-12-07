namespace MusicPlayer.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblUser = null!, lblNowPlaying = null!, lblTime = null!, lblVolume = null!, lblCount = null!, lblCover = null!, lblPlaylist = null!;
    private ListBox lstTracks = null!;
    private Button btnLoad = null!, btnRemove = null!, btnFavorite = null!, btnLogout = null!;
    private Button btnPrev = null!, btnPlayPause = null!, btnStop = null!, btnNext = null!, btnRepeat = null!;
    private Button btnShuffle = null!, btnMute = null!;
    private CheckBox chkFavoritesOnly = null!;
    private TrackBar trkPosition = null!, trkVolume = null!;
    private Panel pnlTop = null!, pnlPlayer = null!, pnlLibrary = null!;
    private FlowLayoutPanel flpToolbar = null!, flpControls = null!;
    private System.Windows.Forms.Timer timer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>
    /// KAN-13: макет головного вікна.
    /// Зверху — користувач і «Вийти»; ліворуч — бібліотека (панель кнопок + список);
    /// праворуч — панель плеєра (обкладинка, назва, прогрес, кнопки, повтор, гучність).
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var bold = new Font("Segoe UI", 10F, FontStyle.Bold);
        var icon = new Font("Segoe UI Symbol", 13F);

        // ---------- верхня панель ----------
        pnlTop = new Panel { Name = "pnlTop", Dock = DockStyle.Top, Height = 52, Padding = new Padding(16, 10, 16, 10) };
        lblUser = new Label { Name = "lblUser", AutoSize = true, Location = new Point(16, 16), Font = bold };
        btnLogout = new Button { Name = "btnLogout", Text = "Вийти", Size = new Size(90, 32), Dock = DockStyle.Right };
        pnlTop.Controls.AddRange(new Control[] { lblUser, btnLogout });

        // ---------- панель плеєра (праворуч) ----------
        pnlPlayer = new Panel { Name = "pnlPlayer", Dock = DockStyle.Right, Width = 360, Padding = new Padding(20, 16, 20, 16) };
        lblCover = new Label
        {
            Name = "lblCover", Text = "♫", Size = new Size(200, 200), Location = new Point(80, 16),
            Font = new Font("Segoe UI Symbol", 80F), TextAlign = ContentAlignment.MiddleCenter
        };
        lblNowPlaying = new Label
        {
            Name = "lblNowPlaying", AutoSize = false, Location = new Point(20, 226), Size = new Size(320, 48),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter
        };
        trkPosition = new TrackBar
        {
            Name = "trkPosition", AutoSize = false, Location = new Point(16, 280), Size = new Size(328, 30),
            TickStyle = TickStyle.None, Minimum = 0, Maximum = 1
        };
        lblTime = new Label
        {
            Name = "lblTime", Text = "00:00 / 00:00", AutoSize = false, Location = new Point(20, 312), Size = new Size(320, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };

        flpControls = new FlowLayoutPanel
        {
            Name = "flpControls", Location = new Point(20, 342), Size = new Size(320, 60), WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(14, 0, 0, 0)
        };
        btnPrev = new Button { Name = "btnPrev", Text = "⏮", Size = new Size(52, 52), Font = icon, Margin = new Padding(3) };
        btnPlayPause = new Button { Name = "btnPlayPause", Text = "▶ Грати", Size = new Size(110, 52), Margin = new Padding(3) };
        btnStop = new Button { Name = "btnStop", Text = "⏹", Size = new Size(52, 52), Font = icon, Margin = new Padding(3) };
        btnNext = new Button { Name = "btnNext", Text = "⏭", Size = new Size(52, 52), Font = icon, Margin = new Padding(3) };
        flpControls.Controls.AddRange(new Control[] { btnPrev, btnPlayPause, btnStop, btnNext });

        // KAN-14: перемішування і повтор — в один рядок
        btnShuffle = new Button { Name = "btnShuffle", Text = "🔀 Перемішати", Location = new Point(20, 412), Size = new Size(156, 36) };
        btnRepeat = new Button { Name = "btnRepeat", Text = "Повтор", Location = new Point(184, 412), Size = new Size(156, 36) };
        lblVolume = new Label { Name = "lblVolume", Text = "Гучність: 70%", AutoSize = true, Location = new Point(20, 462) };
        // KAN-14: вимкнення звуку — праворуч від підпису гучності
        btnMute = new Button
        {
            // іконки зі системного шрифту Segoe MDL2 Assets (є в Windows 10/11)
            Name = "btnMute", Text = "", Location = new Point(296, 454), Size = new Size(44, 30),
            Font = new Font("Segoe MDL2 Assets", 12F), Padding = Padding.Empty
        };
        trkVolume = new TrackBar
        {
            Name = "trkVolume", AutoSize = false, Location = new Point(16, 484), Size = new Size(328, 30), Minimum = 0, Maximum = 100,
            Value = 70, TickStyle = TickStyle.None
        };
        pnlPlayer.Controls.AddRange(new Control[]
            { lblCover, lblNowPlaying, trkPosition, lblTime, flpControls, btnShuffle, btnRepeat, lblVolume, btnMute, trkVolume });

        // ---------- бібліотека (ліворуч) ----------
        pnlLibrary = new Panel { Name = "pnlLibrary", Dock = DockStyle.Fill, Padding = new Padding(16, 12, 12, 12) };
        lblPlaylist = new Label { Name = "lblPlaylist", Text = "Список композицій", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 13F, FontStyle.Bold) };
        flpToolbar = new FlowLayoutPanel { Name = "flpToolbar", Dock = DockStyle.Top, Height = 44, WrapContents = false };
        btnLoad = new Button { Name = "btnLoad", Text = "📂 Завантажити треки…", Size = new Size(210, 34), Margin = new Padding(0, 3, 6, 3) };
        btnFavorite = new Button { Name = "btnFavorite", Text = "★ В улюблені", Size = new Size(140, 34), Margin = new Padding(0, 3, 6, 3) };
        btnRemove = new Button { Name = "btnRemove", Text = "🗑 Видалити", Size = new Size(130, 34), Margin = new Padding(0, 3, 12, 3) };
        chkFavoritesOnly = new CheckBox { Name = "chkFavoritesOnly", Text = "Лише улюблені", AutoSize = true, Margin = new Padding(0, 10, 0, 0) };
        flpToolbar.Controls.AddRange(new Control[] { btnLoad, btnFavorite, btnRemove, chkFavoritesOnly });

        lstTracks = new ListBox
        {
            Name = "lstTracks", Dock = DockStyle.Fill, IntegralHeight = false,
            DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 32, Font = new Font("Segoe UI", 10F)
        };
        lblCount = new Label { Name = "lblCount", Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft };
        // порядок додавання важливий для Dock: Fill — першим, Top/Bottom — після
        pnlLibrary.Controls.AddRange(new Control[] { lstTracks, lblCount, flpToolbar, lblPlaylist });

        timer = new System.Windows.Forms.Timer(components) { Interval = 250, Enabled = true };

        btnLogout.Click += btnLogout_Click;
        btnLoad.Click += btnLoad_Click;
        btnFavorite.Click += btnFavorite_Click;
        btnRemove.Click += btnRemove_Click;
        chkFavoritesOnly.CheckedChanged += chkFavoritesOnly_CheckedChanged;
        lstTracks.DoubleClick += lstTracks_DoubleClick;
        lstTracks.SelectedIndexChanged += lstTracks_SelectedIndexChanged;
        lstTracks.DrawItem += lstTracks_DrawItem;
        btnPrev.Click += btnPrev_Click;
        btnPlayPause.Click += btnPlayPause_Click;
        btnStop.Click += btnStop_Click;
        btnNext.Click += btnNext_Click;
        btnRepeat.Click += btnRepeat_Click;
        btnShuffle.Click += btnShuffle_Click;
        btnMute.Click += btnMute_Click;
        trkVolume.Scroll += trkVolume_Scroll;
        trkVolume.MouseUp += trkVolume_MouseUp;
        trkPosition.MouseDown += trkPosition_MouseDown;
        trkPosition.MouseUp += trkPosition_MouseUp;
        timer.Tick += timer_Tick;

        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(1060, 620);
        MinimumSize = new Size(1000, 640);
        // Fill-панель додається першою, щоб Dock Top/Right розмістились коректно
        Controls.AddRange(new Control[] { pnlLibrary, pnlPlayer, pnlTop });
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Музичний плеєр";
    }
}

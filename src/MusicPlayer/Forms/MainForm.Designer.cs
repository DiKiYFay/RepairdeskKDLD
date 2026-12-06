namespace MusicPlayer.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblUser = null!, lblNowPlaying = null!, lblTime = null!, lblVolume = null!, lblCount = null!;
    private ListBox lstTracks = null!;
    private Button btnLoad = null!, btnRemove = null!, btnFavorite = null!, btnLogout = null!;
    private Button btnPrev = null!, btnPlayPause = null!, btnStop = null!, btnNext = null!, btnRepeat = null!;
    private CheckBox chkFavoritesOnly = null!;
    private TrackBar trkPosition = null!, trkVolume = null!;
    private System.Windows.Forms.Timer timer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var bold = new Font("Segoe UI", 10F, FontStyle.Bold);

        lblUser = new Label { Name = "lblUser", AutoSize = true, Location = new Point(12, 12), Font = bold };
        btnLogout = new Button { Name = "btnLogout", Text = "Вийти", Location = new Point(588, 8), Size = new Size(80, 28) };

        btnLoad = new Button { Name = "btnLoad", Text = "📂 Завантажити треки…", Location = new Point(12, 44), Size = new Size(180, 30) };
        btnFavorite = new Button { Name = "btnFavorite", Text = "★ В улюблені", Location = new Point(198, 44), Size = new Size(130, 30) };
        btnRemove = new Button { Name = "btnRemove", Text = "🗑 Видалити", Location = new Point(334, 44), Size = new Size(110, 30) };
        chkFavoritesOnly = new CheckBox { Name = "chkFavoritesOnly", Text = "Лише улюблені", AutoSize = true, Location = new Point(455, 50) };

        lstTracks = new ListBox
        {
            Name = "lstTracks", Location = new Point(12, 82), Size = new Size(656, 260),
            Font = new Font("Segoe UI", 10F), IntegralHeight = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        lblCount = new Label { Name = "lblCount", AutoSize = true, Location = new Point(12, 347), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };

        lblNowPlaying = new Label { Name = "lblNowPlaying", AutoSize = true, Location = new Point(12, 372), Font = bold, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        trkPosition = new TrackBar
        {
            Name = "trkPosition", Location = new Point(12, 395), Size = new Size(560, 45), TickStyle = TickStyle.None,
            Minimum = 0, Maximum = 1, Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        lblTime = new Label { Name = "lblTime", Text = "00:00 / 00:00", AutoSize = true, Location = new Point(580, 400), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };

        int y = 440;
        btnPrev = new Button { Name = "btnPrev", Text = "⏮", Location = new Point(12, y), Size = new Size(50, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnPlayPause = new Button { Name = "btnPlayPause", Text = "▶ Грати", Location = new Point(68, y), Size = new Size(100, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnStop = new Button { Name = "btnStop", Text = "⏹", Location = new Point(174, y), Size = new Size(50, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnNext = new Button { Name = "btnNext", Text = "⏭", Location = new Point(230, y), Size = new Size(50, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnRepeat = new Button { Name = "btnRepeat", Text = "Повтор", Location = new Point(290, y), Size = new Size(140, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        lblVolume = new Label { Name = "lblVolume", Text = "Гучність: 70%", AutoSize = true, Location = new Point(445, y - 4), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        trkVolume = new TrackBar
        {
            Name = "trkVolume", Location = new Point(440, y + 12), Size = new Size(228, 45), Minimum = 0, Maximum = 100,
            Value = 70, TickFrequency = 10, Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };

        timer = new System.Windows.Forms.Timer(components) { Interval = 250, Enabled = true };

        btnLogout.Click += btnLogout_Click;
        btnLoad.Click += btnLoad_Click;
        btnFavorite.Click += btnFavorite_Click;
        btnRemove.Click += btnRemove_Click;
        chkFavoritesOnly.CheckedChanged += chkFavoritesOnly_CheckedChanged;
        lstTracks.DoubleClick += lstTracks_DoubleClick;
        lstTracks.SelectedIndexChanged += lstTracks_SelectedIndexChanged;
        btnPrev.Click += btnPrev_Click;
        btnPlayPause.Click += btnPlayPause_Click;
        btnStop.Click += btnStop_Click;
        btnNext.Click += btnNext_Click;
        btnRepeat.Click += btnRepeat_Click;
        trkVolume.Scroll += trkVolume_Scroll;
        trkVolume.MouseUp += trkVolume_MouseUp;
        trkPosition.MouseDown += trkPosition_MouseDown;
        trkPosition.MouseUp += trkPosition_MouseUp;
        timer.Tick += timer_Tick;

        ClientSize = new Size(680, 495);
        MinimumSize = new Size(696, 400);
        Controls.AddRange(new Control[] {
            lblUser, btnLogout, btnLoad, btnFavorite, btnRemove, chkFavoritesOnly, lstTracks, lblCount,
            lblNowPlaying, trkPosition, lblTime, btnPrev, btnPlayPause, btnStop, btnNext, btnRepeat, lblVolume, trkVolume });
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Музичний плеєр";
    }
}

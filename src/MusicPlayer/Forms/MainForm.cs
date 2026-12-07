using MusicPlayer.Models;
using MusicPlayer.Services;
using MusicPlayer.UI;
using PlaybackState = MusicPlayer.Models.PlaybackState;

namespace MusicPlayer.Forms;

public partial class MainForm : Form
{
    private readonly LibraryService _library;
    private readonly PlaylistService _playlist = new();
    private readonly PlayerService _player = new();
    private bool _seeking;

    /// <summary>true — користувач натиснув "Вийти" і треба повернутися до входу.</summary>
    public bool LogoutRequested { get; private set; }

    public MainForm(User user, AppServices services)
    {
        InitializeComponent();
        FormStyles.Apply(this, btnLoad, btnPlayPause);
        lblUser.ForeColor = FormStyles.Muted;
        lblCount.ForeColor = FormStyles.Muted;
        lblNowPlaying.ForeColor = FormStyles.Accent;
        pnlTop.BackColor = FormStyles.Surface;
        pnlPlayer.BackColor = FormStyles.Surface;
        lblCover.BackColor = FormStyles.Accent;
        lblCover.ForeColor = Color.White;
        lblTime.ForeColor = FormStyles.Muted;
        lblVolume.ForeColor = FormStyles.Muted;
        trkPosition.BackColor = trkVolume.BackColor = FormStyles.Surface;
        _library = new LibraryService(user, services.Tracks, services.Settings);

        lblUser.Text = user.IsGuest
            ? "Гість (бібліотека та улюблені не зберігаються)"
            : $"Користувач: {user.Login}";
        Text = $"Музичний плеєр — {user.Login}";

        _player.StateChanged += (_, _) => UpdateButtons();
        _player.TrackFinished += (_, _) => PlayTrack(_playlist.OnTrackFinished());
        _player.PlaybackError += (_, msg) => BeginInvoke(() =>
            MessageBox.Show(this, msg, "Помилка відтворення", MessageBoxButtons.OK, MessageBoxIcon.Error));

        _playlist.Load(_library.LoadLibrary());
        var (volume, repeat) = _library.LoadSettings();
        _player.Volume = volume;
        trkVolume.Value = volume;
        UpdateVolumeLabel(); // #12: підпис відповідає збереженій гучності
        _playlist.Repeat = repeat;

        RefreshList();
        UpdateButtons();
        SetHotkeyTips();
    }

    /// <summary>KAN-15: підказки з гарячими клавішами при наведенні на кнопки.</summary>
    private void SetHotkeyTips()
    {
        var tips = new ToolTip();
        tips.SetToolTip(btnPlayPause, "Грати / пауза (Пробіл)");
        tips.SetToolTip(btnNext, "Наступний трек (Ctrl+→)");
        tips.SetToolTip(btnPrev, "Попередній трек (Ctrl+←)");
        tips.SetToolTip(btnShuffle, "Перемішати (Ctrl+S)");
        tips.SetToolTip(btnRepeat, "Повтор (Ctrl+R)");
        tips.SetToolTip(btnMute, "Вимкнути звук (Ctrl+M)");
        tips.SetToolTip(trkVolume, "Гучність (Ctrl+↑ / Ctrl+↓)");
        tips.SetToolTip(btnRemove, "Видалити вибраний (Delete)");
        tips.SetToolTip(lstTracks, "Enter — відтворити вибраний трек");
    }

    // ---------- плейлист ----------

    private void RefreshList()
    {
        var selected = lstTracks.SelectedItem as Track;
        lstTracks.BeginUpdate();
        lstTracks.Items.Clear();
        foreach (var t in _playlist.Visible) lstTracks.Items.Add(t);
        lstTracks.EndUpdate();
        if (selected != null && lstTracks.Items.Contains(selected)) lstTracks.SelectedItem = selected;
        lblCount.Text = $"Треків: {_playlist.Tracks.Count}, улюблених: {_playlist.Tracks.Count(t => t.IsFavorite)}";
    }

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Завантажити треки",
            Filter = LibraryService.FileDialogFilter,
            Multiselect = true
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        Cursor = Cursors.WaitCursor;
        var (added, skipped) = _library.Import(dlg.FileNames, _playlist);
        Cursor = Cursors.Default;
        RefreshList();

        if (skipped.Count > 0)
            MessageBox.Show(this, $"Додано: {added.Count}\nПропущено:\n" + string.Join("\n", skipped),
                "Завантаження треків", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstTracks.SelectedItem is not Track t) return;
        if (_player.CurrentTrack == t) _player.Stop();
        _library.Remove(t, _playlist);
        RefreshList();
    }

    private void btnFavorite_Click(object? sender, EventArgs e)
    {
        if (lstTracks.SelectedItem is not Track t) return;
        _library.ToggleFavorite(t);
        RefreshList();
        UpdateButtons();
    }

    private void chkFavoritesOnly_CheckedChanged(object? sender, EventArgs e)
    {
        _playlist.FavoritesOnly = chkFavoritesOnly.Checked;
        RefreshList();
    }

    private void lstTracks_DoubleClick(object? sender, EventArgs e)
    {
        if (lstTracks.SelectedItem is Track t)
        {
            _playlist.Select(t);
            PlayTrack(t);
        }
    }

    private void lstTracks_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

    /// <summary>KAN-13: рядок списку — номер, назва, тривалість, ♥; поточний трек підсвічено.</summary>
    private void lstTracks_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstTracks.Items.Count) return;
        var t = (Track)lstTracks.Items[e.Index];
        bool selected = (e.State & DrawItemState.Selected) != 0;
        bool playing = _player.CurrentTrack == t;

        var bg = selected ? FormStyles.Selection : (e.Index % 2 == 0 ? FormStyles.Surface : FormStyles.Background);
        using (var b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
        if (playing)
            using (var accent = new SolidBrush(FormStyles.Accent))
                e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        var r = e.Bounds;
        var numRect = new Rectangle(r.X + 8, r.Y, 34, r.Height);
        var favRect = new Rectangle(r.Right - 34, r.Y, 26, r.Height);
        var durRect = new Rectangle(r.Right - 96, r.Y, 58, r.Height);
        var titleRect = new Rectangle(r.X + 46, r.Y, r.Width - 46 - 100, r.Height);

        var font = playing ? new Font(lstTracks.Font, FontStyle.Bold) : lstTracks.Font;
        var titleColor = playing ? FormStyles.Accent : FormStyles.Text;
        string dur = t.Duration == TimeSpan.Zero ? "--:--" : t.Duration.ToString(t.Duration.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss");

        TextRenderer.DrawText(e.Graphics, playing ? "▶" : (e.Index + 1).ToString(), lstTracks.Font, numRect,
            playing ? FormStyles.Accent : FormStyles.Muted, flags | TextFormatFlags.Right);
        TextRenderer.DrawText(e.Graphics, t.Title, font, titleRect, titleColor, flags);
        TextRenderer.DrawText(e.Graphics, dur, lstTracks.Font, durRect, FormStyles.Muted, flags | TextFormatFlags.Right);
        TextRenderer.DrawText(e.Graphics, t.IsFavorite ? "♥" : "♡", lstTracks.Font, favRect,
            t.IsFavorite ? FormStyles.Favorite : FormStyles.Muted, flags | TextFormatFlags.HorizontalCenter);
        if (playing) font.Dispose();
    }

    // ---------- керування відтворенням ----------

    private void PlayTrack(Track? track)
    {
        if (track == null)
        {
            _player.Stop();
            return;
        }
        if (!_player.Play(track))
        {
            UpdateButtons();
            return;
        }
        lstTracks.SelectedItem = track;
        trkPosition.Maximum = Math.Max(1, (int)_player.Duration.TotalSeconds);
        RefreshList();
    }

    private void btnPlayPause_Click(object? sender, EventArgs e)
    {
        switch (_player.State)
        {
            case PlaybackState.Playing:
            case PlaybackState.Paused:
                _player.TogglePause();
                break;
            default:
                var t = lstTracks.SelectedItem as Track ?? _playlist.Current ?? _playlist.Next();
                if (t == null)
                {
                    MessageBox.Show(this, "Список порожній. Завантажте треки.", "Плеєр",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _playlist.Select(t);
                PlayTrack(t);
                break;
        }
    }

    private void btnStop_Click(object? sender, EventArgs e) => _player.Stop();

    private void btnNext_Click(object? sender, EventArgs e)
    {
        var t = _playlist.Next();
        if (t != null) PlayTrack(t);
    }

    private void btnPrev_Click(object? sender, EventArgs e)
    {
        // якщо трек грає довше 3 секунд — "назад" перезапускає його
        if (_player.State != PlaybackState.Stopped && _player.Position.TotalSeconds > 3)
        {
            _player.Position = TimeSpan.Zero;
            return;
        }
        var t = _playlist.Previous();
        if (t != null) PlayTrack(t);
    }

    private void btnRepeat_Click(object? sender, EventArgs e)
    {
        _playlist.CycleRepeat();
        UpdateButtons();
        SaveSettings();
    }

    /// <summary>KAN-14: перемішаний порядок відтворення (бекенд — KAN-18).</summary>
    private void btnShuffle_Click(object? sender, EventArgs e)
    {
        _playlist.ToggleShuffle();
        UpdateButtons();
    }

    /// <summary>KAN-14: вимкнення звуку; встановлена гучність зберігається.</summary>
    private void btnMute_Click(object? sender, EventArgs e)
    {
        _player.ToggleMute();
        UpdateVolumeLabel();
        UpdateButtons();
    }

    private void trkVolume_Scroll(object? sender, EventArgs e)
    {
        _player.Volume = trkVolume.Value;
        UpdateVolumeLabel();
    }

    private void UpdateVolumeLabel() =>
        lblVolume.Text = _player.Muted
            ? $"Гучність: {_player.Volume}% (звук вимкнено)"
            : $"Гучність: {_player.Volume}%";

    private void trkVolume_MouseUp(object? sender, MouseEventArgs e) => SaveSettings();

    private void trkPosition_MouseDown(object? sender, MouseEventArgs e) => _seeking = true;

    private void trkPosition_MouseUp(object? sender, MouseEventArgs e)
    {
        _player.Position = TimeSpan.FromSeconds(trkPosition.Value);
        _seeking = false;
    }

    private void timer_Tick(object? sender, EventArgs e)
    {
        if (_player.State == PlaybackState.Stopped)
        {
            lblTime.Text = "00:00 / 00:00";
            if (!_seeking) trkPosition.Value = 0;
            return;
        }
        var pos = _player.Position;
        var dur = _player.Duration;
        lblTime.Text = $"{pos:mm\\:ss} / {dur:mm\\:ss}";
        if (!_seeking)
            trkPosition.Value = Math.Min(trkPosition.Maximum, (int)pos.TotalSeconds);
    }

    private void UpdateButtons()
    {
        btnPlayPause.Text = _player.State == PlaybackState.Playing ? "⏸ Пауза" : "▶ Грати";
        FormStyles.SetToggled(btnRepeat, _playlist.Repeat != RepeatMode.None);
        btnRepeat.Text = _playlist.Repeat switch
        {
            RepeatMode.One => "🔂 Повтор: трек",
            RepeatMode.All => "🔁 Повтор: усі",
            _ => "➡ Повтор: вимк."
        };
        FormStyles.SetToggled(btnShuffle, _playlist.Shuffle);
        btnShuffle.Text = _playlist.Shuffle ? "🔀 Перемішано" : "🔀 Перемішати";
        FormStyles.SetToggled(btnMute, _player.Muted);
        btnMute.Text = _player.Muted ? "" : ""; // Segoe MDL2: Mute / Volume
        var sel = lstTracks.SelectedItem as Track;
        btnFavorite.Text = sel?.IsFavorite == true ? "☆ З улюблених" : "★ В улюблені";
        btnFavorite.Enabled = btnRemove.Enabled = sel != null;
        lblNowPlaying.Text = _player.CurrentTrack == null
            ? "Нічого не грає"
            : $"{(_player.State == PlaybackState.Paused ? "Пауза" : "Зараз грає")}: {_player.CurrentTrack.Title}";
    }

    // ---------- гарячі клавіші (KAN-15) ----------

    /// <summary>
    /// KAN-15: Пробіл — грати/пауза, Ctrl+→/← — наступний/попередній, Ctrl+↑/↓ — гучність ±5,
    /// Enter — відтворити вибраний, Delete — видалити, Ctrl+M — звук, Ctrl+S — перемішати, Ctrl+R — повтор.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Space:
                btnPlayPause_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.Right:
                btnNext_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.Left:
                btnPrev_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.Up:
                ChangeVolume(+5);
                return true;
            case Keys.Control | Keys.Down:
                ChangeVolume(-5);
                return true;
            case Keys.Enter when lstTracks.SelectedItem != null:
                lstTracks_DoubleClick(this, EventArgs.Empty);
                return true;
            case Keys.Delete when lstTracks.SelectedItem != null:
                btnRemove_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.M:
                btnMute_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.S:
                btnShuffle_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.R:
                btnRepeat_Click(this, EventArgs.Empty);
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void ChangeVolume(int delta)
    {
        int v = Math.Clamp(_player.Volume + delta, trkVolume.Minimum, trkVolume.Maximum);
        _player.Volume = v;
        trkVolume.Value = v;
        UpdateVolumeLabel();
        SaveSettings();
    }

    private void SaveSettings() => _library.SaveSettings(_player.Volume, _playlist.Repeat);

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        LogoutRequested = true;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        SaveSettings();
        _player.Dispose();
        base.OnFormClosing(e);
    }
}

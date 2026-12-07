namespace MusicPlayer.UI;

/// <summary>
/// Єдиний темний стиль для всіх форм застосунку (KAN-12).
/// Виклик <see cref="Apply"/> у конструкторі форми після InitializeComponent()
/// рекурсивно оформлює всі елементи керування.
/// </summary>
public static class FormStyles
{
    public static readonly Color Background = Color.FromArgb(18, 20, 24);
    public static readonly Color Surface = Color.FromArgb(28, 31, 38);
    public static readonly Color Surface2 = Color.FromArgb(40, 45, 55);
    public static readonly Color Border = Color.FromArgb(58, 64, 77);
    public static readonly Color Text = Color.FromArgb(232, 234, 240);
    public static readonly Color Muted = Color.FromArgb(150, 158, 175);
    public static readonly Color Accent = Color.FromArgb(29, 185, 120);
    public static readonly Color AccentHover = Color.FromArgb(23, 150, 95);
    public static readonly Color AccentText = Color.FromArgb(8, 20, 14);
    public static readonly Color Selection = Color.FromArgb(31, 70, 52);
    public static readonly Color Favorite = Color.FromArgb(240, 90, 110);

    public static readonly Font BaseFont = new("Segoe UI", 10F);
    public static readonly Font TitleFont = new("Segoe UI", 16F, FontStyle.Bold);
    public static readonly Font BoldFont = new("Segoe UI", 10F, FontStyle.Bold);

    /// <summary>Оформлює форму та всі вкладені елементи. Кнопки з <paramref name="accentButtons"/> — зелені.</summary>
    public static void Apply(Form form, params Button[] accentButtons)
    {
        form.BackColor = Background;
        form.ForeColor = Text;
        StyleChildren(form.Controls);
        foreach (var b in accentButtons) StyleButton(b, accent: true);
    }

    private static void StyleChildren(Control.ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            switch (c)
            {
                case Button b:
                    StyleButton(b);
                    break;
                case TextBox t:
                    t.BackColor = Surface2;
                    t.ForeColor = Text;
                    t.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ListBox lb:
                    lb.BackColor = Surface;
                    lb.ForeColor = Text;
                    lb.BorderStyle = BorderStyle.None;
                    break;
                case ListView lv:
                    lv.BackColor = Surface;
                    lv.ForeColor = Text;
                    lv.BorderStyle = BorderStyle.None;
                    break;
                case CheckBox cb:
                    cb.ForeColor = Text;
                    cb.BackColor = Color.Transparent;
                    cb.Cursor = Cursors.Hand;
                    break;
                case TrackBar tb:
                    tb.BackColor = c.Parent?.BackColor ?? Background;
                    break;
                case Label l:
                    l.ForeColor = Text;
                    l.BackColor = Color.Transparent;
                    break;
                case Panel p:
                    p.ForeColor = Text;
                    break;
            }
            if (c.HasChildren) StyleChildren(c.Controls);
        }
    }

    public static void StyleButton(Button b, bool accent = false)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.BackColor = accent ? Accent : Surface2;
        b.ForeColor = accent ? AccentText : Text;
        b.FlatAppearance.BorderColor = accent ? Accent : Border;
        b.FlatAppearance.MouseOverBackColor = accent ? AccentHover : Border;
        b.FlatAppearance.MouseDownBackColor = accent ? AccentHover : Surface;
    }

    /// <summary>Підсвічує кнопку-перемикач (повтор, перемішування) коли режим увімкнено.</summary>
    public static void SetToggled(Button b, bool on)
    {
        b.BackColor = on ? Selection : Surface2;
        b.FlatAppearance.BorderColor = on ? Accent : Border;
        b.ForeColor = on ? Accent : Text;
    }
}

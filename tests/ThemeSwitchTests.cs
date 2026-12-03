using System.Drawing;
using System.Windows.Forms;
using DataEditorX.Config;
using FastColoredTextBoxNS;

internal static class ThemeSwitchTests
{
    public static void Run()
    {
        var native = ThemeManager.LightPalette.Clone();
        native.IsDark = false;
        native.UsesOriginalColors = true;

        using var form = new Form { Size = new Size(420, 230), Opacity = 0, ShowInTaskbar = false };
        var panel = new Panel { Dock = DockStyle.Fill };
        var explicitLabel = new Label { BackColor = Color.Wheat, ForeColor = Color.Navy };
        var menu = new MenuStrip();
        var renderer = new ToolStripProfessionalRenderer();
        menu.Renderer = renderer;
        var file = new ToolStripMenuItem("File");
        var open = file.DropDownItems.Add("Open");
        menu.Items.Add(file);
        using var context = new ContextMenuStrip();
        var contextItem = context.Items.Add("Paste");
        panel.ContextMenuStrip = context;
        panel.Controls.Add(explicitLabel);
        form.Controls.Add(panel);
        form.Controls.Add(menu);
        form.Show();
        Application.DoEvents();
        Color originalPixel = BackgroundPixel(panel);
        Color menuBack = menu.BackColor, menuFore = menu.ForeColor;
        var previousMode = context.RenderMode;

        ThemeManager.ApplyControlTree(form, ThemeManager.DarkPalette);
        // Controls and menu commands can also be added while a dark owner is open.
        var lateLabel = new Label();
        panel.Controls.Add(lateLabel);
        var recent = file.DropDownItems.Add("Recently opened");
        ThemeManager.ApplyControlTree(form, ThemeManager.MidnightPalette);
        ThemeManager.ApplyControlTree(form, native);
        Application.DoEvents();
        Check(BackgroundPixel(panel) == originalPixel, "Switching back must restore the rendered panel background");
        Check(explicitLabel.BackColor == Color.Wheat && explicitLabel.ForeColor == Color.Navy,
            "Designer-assigned colors must round-trip");
        Check(ReferenceEquals(menu.Renderer, renderer) && context.RenderMode == previousMode,
            "Menu strips must restore both custom renderers and inherited renderer modes");
        Check(file.BackColor == menuBack && file.ForeColor == menuFore && open.ForeColor == menuFore &&
            recent.ForeColor == menuFore && contextItem.ForeColor == context.ForeColor, "Menu items must discard previous theme colors");
        form.BackColor = Color.Bisque;
        form.ForeColor = Color.SteelBlue;
        Check(panel.BackColor == form.BackColor && lateLabel.BackColor == form.BackColor &&
            lateLabel.ForeColor == form.ForeColor && file.ForeColor == form.ForeColor &&
            !System.ComponentModel.TypeDescriptor.GetProperties(recent)["ForeColor"]!.ShouldSerializeValue(recent),
            "Restored children and menu commands must continue inheriting their owner's colors");

        using var fresh = new Form { Size = form.Size, Opacity = 0, ShowInTaskbar = false };
        var freshPanel = new Panel { Dock = DockStyle.Fill };
        fresh.Controls.Add(freshPanel);
        fresh.Show();
        var light = ThemeManager.GetPalette(ThemeManager.ProfileLight);
        // Make the two native baselines identical before comparing the Light preset.
        form.BackColor = form.ForeColor = Color.Empty;
        ThemeManager.ApplyControlTree(fresh, light);
        ThemeManager.ApplyControlTree(form, ThemeManager.ForestPalette);
        ThemeManager.ApplyControlTree(form, light);
        Application.DoEvents();
        Check(BackgroundPixel(panel) == BackgroundPixel(freshPanel), "An existing Light window must paint like a newly opened Light window");

        using var code = new FastColoredTextBoxEx
        {
            BackColor = Color.WhiteSmoke, ForeColor = Color.DarkSlateBlue, CaretColor = Color.DarkGreen,
            Text = "local unsaved = 1"
        };
        var gutter = code.IndentBackColor;
        foreach (var palette in new[] { ThemeManager.DarkPalette, ThemeManager.PaperPalette, native })
            ThemeManager.ApplyControlTree(code, palette);
        Check(code.BackColor == Color.WhiteSmoke && code.ForeColor == Color.DarkSlateBlue &&
            code.CaretColor == Color.DarkGreen && code.IndentBackColor == gutter && code.Text == "local unsaved = 1",
            "Live Lua editors must restore their ink, caret, gutter and draft text");
        Console.WriteLine("PASS: live theme switches repaint existing panels and restore menu renderers, inherited colors and Lua editor state.");
    }

    private static Color BackgroundPixel(Panel panel)
    {
        using var image = new Bitmap(panel.Width, panel.Height);
        panel.DrawToBitmap(image, panel.ClientRectangle);
        return image.GetPixel(panel.Width - 2, panel.Height - 2);
    }

    private static void Check(bool success, string message)
    {
        if (!success) throw new InvalidOperationException(message);
    }
}

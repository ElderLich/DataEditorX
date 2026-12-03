using System.Drawing;
using System.Windows.Forms;
using DataEditorX;
using DataEditorX.Config;
using DataEditorX.Core;
using WeifenLuo.WinFormsUI.Docking;

internal static class DockThemeTests
{
    public static void Run(string root)
    {
        using var host = new Form { IsMdiContainer = true, ShowInTaskbar = false, Opacity = 0, ClientSize = new Size(1250, 760) };
        var dock = new DockPanel { Dock = DockStyle.Fill };
        host.Controls.Add(dock);
        ThemeManager.ApplyDockPanel(dock, ThemeManager.DarkPalette);
        host.Show();

        using var first = new DataEditForm(root);
        using var second = new DataEditForm(root);
        var config = new DataConfig(Path.Combine(root, "languages/cardinfo_english.txt"));
        first.InitControl(config);
        second.InitControl(config);
        first.Show(dock, DockState.Document);
        second.Show(first.Pane, null);
        using var side = new DockContent { Text = "Side pane" };
        side.Show(first.Pane, DockAlignment.Right, 0.30);
        using var floating = new DockContent { Text = "Floating pane" };
        floating.Show(dock, new Rectangle(70, 90, 330, 220));
        using var hidden = new DockContent { Text = "Hidden pane" };
        hidden.Show(dock, DockState.DockLeft);
        hidden.Hide();
        using var autoHide = new DockContent { Text = "Auto-hide pane" };
        autoHide.Show(dock, DockState.DockRightAutoHide);
        autoHide.AutoHidePortion = 0.23;
        second.SetCard(new Card(120000010) { name = "Original", desc = "Rush card" });
        var draft = (TextBox)second.Controls.Find("tb_cardname", true).Single();
        draft.Text = "Unsaved name";
        host.Activate();
        second.Activate();
        draft.Focus();
        draft.Select(3, 5);
        Application.DoEvents();
        var originalContents = dock.Contents.ToArray();
        var originalActive = dock.ActiveContent;
        Require(originalActive == second && draft.Focused, "The fixture must start with an active text editor");
        var bounds = floating.Pane.FloatWindow.Bounds;
        double proportion = side.Pane.NestedDockingStatus.Proportion;
        var pane = first.Pane;
        var inkDark = RenderTabStrip(first.Pane, "Dark");
        ThemeManager.ApplyDockPanel(dock, ThemeManager.NordPalette);
        Require(ReferenceEquals(pane, first.Pane), "Changing colors within one dock family should reuse its panes");

        foreach (var palette in new[] { ThemeManager.LightPalette, ThemeManager.DarkPalette, ThemeManager.PaperPalette })
        {
            ThemeManager.ApplyDockPanel(dock, palette);
            Application.DoEvents();
            Require(palette.IsDark ? dock.Theme is VS2015DarkTheme : dock.Theme is VS2015LightTheme, "Dock theme family must switch immediately");
            Require(dock.Contents.SequenceEqual(originalContents), "Restore the same document objects in order");
            Require(dock.ActiveContent == originalActive && first.Pane.ActiveContent == second && first.Pane == second.Pane,
                "Keep the active editor and the two tabs together");
            Require(first.Pane.Contents.SequenceEqual(new IDockContent[] { first, second }), "Keep document tab order");
            Require(side.Pane != first.Pane && Math.Abs(side.Pane.NestedDockingStatus.Proportion - proportion) < .001,
                "Keep split panes and the splitter proportion");
            Require(floating.DockState == DockState.Float && floating.Pane.FloatWindow.Bounds == bounds,
                "Keep the floating window position and size");
            Require(hidden.IsHidden && second.GetCard().id == 120000010 && draft.Text == "Unsaved name",
                "Keep hidden tools, the selected Rush card and the unsaved draft");
            Require(autoHide.DockState == DockState.DockRightAutoHide && Math.Abs(autoHide.AutoHidePortion - .23) < .001,
                "Keep auto-hide tools and their requested width");
            Require(draft.Focused && draft.SelectionStart == 3 && draft.SelectionLength == 5,
                "Restore the focused input and its text selection");
            Color ink = RenderTabStrip(first.Pane, palette.Name);
            Require(palette.IsDark == (ink == inkDark), "Rendered open document strip must change with the selected theme family");
        }
        Console.WriteLine("PASS: live dock theme switches repaint open tabs and preserve editor drafts, split panes, floating bounds and hidden tools.");
    }

    private static Color RenderTabStrip(DockPane pane, string profile)
    {
        var strip = pane.Controls.OfType<DockPaneStripBase>().Single();
        using var image = new Bitmap(strip.Width, strip.Height);
        strip.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        var background = pane.DockPanel.Theme.ColorPalette.MainWindowActive.Background;
        bool containsBackground = false;
        for (int x = 0; x < image.Width && !containsBackground; x++)
            containsBackground = image.GetPixel(x, 2).ToArgb() == background.ToArgb();
        Require(containsBackground, profile + ": the painted tab strip must use the active dock palette");
        return background;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

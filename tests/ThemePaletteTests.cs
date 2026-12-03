using System.Drawing;
using System.Windows.Forms;
using DataEditorX.Config;

internal static class ThemePaletteTests
{
    public static void Run()
    {
        foreach (string profile in ThemeManager.ProfileNames.Where(name => name != ThemeManager.ProfileCustom))
        {
            var palette = ThemeManager.GetPalette(profile);
            if (palette.UsesOriginalColors)
            {
                if (!SystemInformation.HighContrast || !palette.TextColor.IsSystemColor || !palette.InputBackColor.IsSystemColor)
                    throw new Exception($"{profile}: native colors must follow the Windows high-contrast palette");
                continue;
            }

            foreach (Color background in new[] { palette.FormBackColor, palette.SurfaceBackColor, palette.MenuBackColor,
                palette.ButtonBackColor, palette.HeaderBackColor, palette.InputBackColor,
                palette.ListEvenBackColor, palette.ListOddBackColor, palette.SelectionBackColor, palette.CodeBackColor })
                VerifyContrast(profile, "text", palette.TextColor, background, 4.5);

            VerifyContrast(profile, "secondary text", palette.MutedTextColor, palette.HeaderBackColor, 4.5);
            VerifyContrast(profile, "line numbers", palette.CodeLineNumberColor, palette.CodeIndentBackColor, 4.5);
            VerifyContrast(profile, "active menu outline", palette.AccentColor, palette.HeaderBackColor, 3);
        }
        Console.WriteLine("PASS: built-in theme text, row labels, line numbers and active outlines stay readable.");
    }

    private static void VerifyContrast(string profile, string role, Color ink, Color background, double minimum)
    {
        double actual = Program.Contrast(ink, background);
        if (actual < minimum)
            throw new Exception($"{profile}: {role} contrast is {actual:F2}:1 on {ColorTranslator.ToHtml(background)}, expected at least {minimum:F1}:1");
    }
}

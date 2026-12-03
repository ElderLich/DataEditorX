using System.Runtime.InteropServices;

namespace DataEditorX.Config
{
    internal static class NativeTheme
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr window, string name, string classes);

        [DllImport("dwmapi.dll", ExactSpelling = true)]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        internal static bool Supports(Control control) =>
            OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763) &&
            control is Form or ComboBox or TextBoxBase or ListBox or DListView or DFlowLayoutPanel;

        internal static void Apply(Control control, ThemeManager.ThemePalette palette)
        {
            if (control is Form form)
            {
                if (!form.TopLevel || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000)) return;
                const int captionColor = 35, textColor = 36, systemDefault = -1;
                int background = palette == null ? systemDefault : ColorTranslator.ToWin32(palette.MenuBackColor);
                int foreground = palette == null ? systemDefault : ColorTranslator.ToWin32(palette.TextColor);
                DwmSetWindowAttribute(form.Handle, captionColor, ref background, sizeof(int));
                DwmSetWindowAttribute(form.Handle, textColor, ref foreground, sizeof(int));
                return;
            }
            string theme = palette?.IsDark != true ? null : control is ComboBox ? "DarkMode_CFD" : "DarkMode_Explorer";
            SetWindowTheme(control.Handle, theme, null);
        }
    }
}

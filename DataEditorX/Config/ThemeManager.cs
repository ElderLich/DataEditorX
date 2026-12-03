using FastColoredTextBoxNS;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using WeifenLuo.WinFormsUI.Docking;

namespace DataEditorX.Config
{
    public static class ThemeManager
    {
        public const string ProfileLight = "Light";
        public const string ProfileDark = "Dark";
        public const string ProfileAliceLight = "Alice Light";
        public const string ProfileMidnight = "Midnight";
        public const string ProfileNord = "Nord";
        public const string ProfilePlum = "Plum";
        public const string ProfileForest = "Forest";
        public const string ProfileSandstone = "Sandstone";
        public const string ProfilePaper = "Paper";
        public const string ProfileCustom = "Custom";

        private static readonly Color LightHeaderBackColor = Color.FromArgb(192, 192, 255);

        private static readonly ConditionalWeakTable<Control, ControlThemeState> ControlStates = new();
        private static readonly ConditionalWeakTable<ToolStrip, ToolStripThemeState> ToolStripStates = new();
        private static readonly ConditionalWeakTable<ToolStripItem, ToolStripItemThemeState> ToolStripItemStates = new();
        private static readonly ConditionalWeakTable<FastColoredTextBox, FastTextBoxThemeState> FastTextBoxStates = new();

        public static IReadOnlyList<string> ProfileNames { get; } =
            new[] { ProfileLight, ProfileDark, ProfileAliceLight, ProfileMidnight, ProfileNord, ProfilePlum, ProfileForest, ProfileSandstone, ProfilePaper, ProfileCustom };

        public static ThemePalette LightPalette => SystemInformation.HighContrast ? SystemLightPalette : NeutralLightPalette;

        private static ThemePalette NeutralLightPalette { get; } = CreatePalette(
            ProfileLight, false, "#E9EDF0", "#F2F4F5", "#FFFFFF", "#E4EAED",
            "#273239", "#4A5962", "#175E82", "#7D8B94", "#FCFDFD",
            header: "#D9E3E8", alternateRow: "#F5F7F8");

        private static ThemePalette SystemLightPalette { get; } = new()
        {
            Name = ProfileLight,
            UsesOriginalColors = true,
            FormBackColor = SystemColors.Control,
            SurfaceBackColor = SystemColors.Control,
            InputBackColor = SystemColors.Window,
            MenuBackColor = SystemColors.Menu,
            ButtonBackColor = SystemColors.Control,
            HeaderBackColor = SystemColors.Control,
            TextColor = SystemColors.WindowText,
            MutedTextColor = SystemColors.ControlText,
            BorderColor = SystemColors.ControlDark,
            AccentColor = SystemColors.Highlight,
            ListEvenBackColor = SystemColors.Window,
            ListOddBackColor = SystemColors.Window,
            DockBackColor = SystemColors.Control,
            CodeBackColor = SystemColors.Window,
            CodeIndentBackColor = SystemColors.Window,
            CodeLineNumberColor = SystemColors.WindowText,
            IsDark = false
        };

        public static ThemePalette DarkPalette { get; } = CreatePalette(
            ProfileDark, true, "#20252A", "#282E34", "#303840", "#38444E",
            "#DFE5E8", "#AFBDC5", "#89BCDA", "#606F7A", "#23292F");

        public static ThemePalette AliceLightPalette { get; } = CreatePalette(
            ProfileAliceLight, false, "#DEEBF5", "#EDF5FA", "#FBFDFF", "#DEEDF6",
            "#1C384B", "#445E70", "#19628B", "#758D9E", "#F8FCFF",
            header: "#D0E4F0", alternateRow: "#F0F7FB");

        public static ThemePalette MidnightPalette { get; } = CreatePalette(
            ProfileMidnight, true, "#161B29", "#1C2436", "#242E43", "#2E3B52",
            "#E0E7F5", "#AFBDD3", "#9AC3FF", "#6A7C96", "#192131",
            header: "#34435D", alternateRow: "#212A3C");

        public static ThemePalette NordPalette { get; } = CreatePalette(
            ProfileNord, true, "#252E37", "#2F3943", "#36424C", "#414F5C",
            "#E1E9EB", "#BFCDD1", "#99CFD1", "#7B8E99", "#2C353D",
            header: "#435460", alternateRow: "#333E48");

        public static ThemePalette PlumPalette { get; } = CreatePalette(
            ProfilePlum, true, "#271F2D", "#302736", "#3B3042", "#493B4E",
            "#EEE4EC", "#D4BFCD", "#E2ADCF", "#907B91", "#2C2331",
            header: "#524052", alternateRow: "#382D3E");

        public static ThemePalette ForestPalette { get; } = CreatePalette(
            ProfileForest, true, "#1B2622", "#23322C", "#2B3C35", "#374A40",
            "#E0E9E1", "#BECDBE", "#A6CCA5", "#778E7D", "#202E28",
            header: "#3A5044", alternateRow: "#283831");

        public static ThemePalette SandstonePalette { get; } = CreatePalette(
            ProfileSandstone, false, "#E8DECE", "#F2EADC", "#FCF7ED", "#EBDCC6",
            "#40352A", "#655442", "#875527", "#95816B", "#FDFAF3",
            header: "#E4D2B9", alternateRow: "#F6EEDF");

        public static ThemePalette PaperPalette { get; } = CreatePalette(
            ProfilePaper, false, "#E4E5DF", "#F0F0E9", "#FAFAF3", "#E4E6DD",
            "#323730", "#535B50", "#52664D", "#87907E", "#FAF9F1",
            header: "#DDDFD5", alternateRow: "#F4F5ED");

        private static ThemePalette CreatePalette(string name, bool dark, string background,
            string surface, string input, string elevated, string text, string muted,
            string accent, string border, string code, string header = null, string alternateRow = null)
        {
            Color C(string hex) => ColorTranslator.FromHtml(hex);
            return new ThemePalette
            {
                Name = name, IsDark = dark,
                FormBackColor = C(background), DockBackColor = C(background),
                SurfaceBackColor = C(surface), MenuBackColor = C(surface),
                InputBackColor = C(input), ButtonBackColor = C(elevated),
                HeaderBackColor = C(header ?? elevated), TextColor = C(text),
                MutedTextColor = C(muted), AccentColor = C(accent), BorderColor = C(border),
                ListEvenBackColor = C(input), ListOddBackColor = C(alternateRow ?? surface),
                CodeBackColor = C(code), CodeIndentBackColor = C(surface), CodeLineNumberColor = C(muted)
            };
        }

        public static bool IsDarkTheme => CurrentPalette.IsDark;

        public static ThemePalette CurrentPalette => GetPalette(CurrentProfileName);

        public static string CurrentProfileName
        {
            get
            {
                string profile = NormalizeProfileName(DEXConfig.ReadString(DEXConfig.TAG_THEME_PROFILE));
                if (!string.IsNullOrEmpty(profile))
                {
                    return profile;
                }

                return DEXConfig.ReadBoolean(DEXConfig.TAG_DARK_THEME) ? ProfileDark : ProfileLight;
            }
        }

        public static Color CurrentTextColor => CurrentPalette.TextColor;

        public static Color CurrentInputBackColor => CurrentPalette.InputBackColor;

        public static ThemePalette GetPalette(string profileName)
        {
            return NormalizeProfileName(profileName) switch
            {
                ProfileDark => DarkPalette.Clone(),
                ProfileAliceLight => AliceLightPalette.Clone(),
                ProfileMidnight => MidnightPalette.Clone(),
                ProfileNord => NordPalette.Clone(),
                ProfilePlum => PlumPalette.Clone(),
                ProfileForest => ForestPalette.Clone(),
                ProfileSandstone => SandstonePalette.Clone(),
                ProfilePaper => PaperPalette.Clone(),
                ProfileCustom => LoadCustomPalette(),
                _ => LightPalette.Clone()
            };
        }

        public static void SaveThemeProfile(string profileName)
        {
            string normalized = NormalizeProfileName(profileName);
            if (string.IsNullOrEmpty(normalized))
            {
                normalized = ProfileLight;
            }

            DEXConfig.Save(DEXConfig.TAG_THEME_PROFILE, normalized);
            DEXConfig.Save(DEXConfig.TAG_DARK_THEME, GetPalette(normalized).IsDark.ToString().ToLowerInvariant());
        }

        public static void SaveCustomTheme(ThemePalette palette)
        {
            ThemePalette custom = palette.Clone(ProfileCustom);
            DEXConfig.Save(DEXConfig.TAG_THEME_CUSTOM_PALETTE, SerializePalette(custom));
            DEXConfig.Save(DEXConfig.TAG_THEME_PROFILE, ProfileCustom);
            DEXConfig.Save(DEXConfig.TAG_DARK_THEME, custom.IsDark.ToString().ToLowerInvariant());
        }

        public static Color ListItemBackColor(int index)
        {
            ThemePalette palette = CurrentPalette;
            return index % 2 == 0 ? palette.ListEvenBackColor : palette.ListOddBackColor;
        }

        public static void ApplyDockPanel(DockPanel dockPanel) => ApplyDockPanel(dockPanel, CurrentPalette);

        public static void ApplyDockPanel(DockPanel dockPanel, ThemePalette palette)
        {
            if (dockPanel == null)
            {
                return;
            }

            bool usesRequestedTheme = palette.IsDark
                ? dockPanel.Theme is VS2015DarkTheme
                : dockPanel.Theme is VS2015LightTheme;
            if (!usesRequestedTheme)
            {
                ThemeBase nextTheme = palette.IsDark ? new VS2015DarkTheme() : new VS2015LightTheme();
                IDockContent[] contents = dockPanel.Contents.ToArray();
                using var layout = new MemoryStream();
                if (contents.Length > 0) dockPanel.SaveAsXml(layout, System.Text.Encoding.UTF8);
                var expanded = dockPanel.ActiveAutoHideContent;
                var active = dockPanel.ActiveContent;
                var focused = active?.DockHandler.Form.ActiveControl;
                bool restoreFocus = focused?.ContainsFocus == true;
                dockPanel.SuspendLayout(true);
                try
                {
                    // DockPanel Suite requires empty panes before replacing the chrome.
                    // Detach the live forms so neither closing nor reloading a document is involved.
                    foreach (var content in contents) content.DockHandler.DockPanel = null;
                    foreach (var window in dockPanel.FloatWindows.ToArray()) window.Dispose();
                    dockPanel.Theme = nextTheme;
                    if (contents.Length > 0)
                    {
                        layout.Position = 0;
                        int index = 0;
                        // The serializer writes and restores Contents in ID order.
                        // Persist strings alone would conflate two open editors of the same type.
                        dockPanel.LoadFromXml(layout, _ => contents[index++]);
                    }
                }
                finally
                {
                    dockPanel.ResumeLayout(true, true);
                }
                if (active != null && dockPanel.ActiveContent != active) active.DockHandler.Activate();
                if (expanded != null) dockPanel.ActiveAutoHideContent = expanded;
                if (restoreFocus && focused.CanFocus) focused.Focus();
            }

            dockPanel.DockBackColor = palette.DockBackColor;
            dockPanel.BackColor = dockPanel.DockBackColor;
        }

        public static void ApplyControlTree(Control control)
        {
            ApplyControlTree(control, CurrentPalette);
        }

        public static void ApplyListViewItems(ListView listView) => ApplyListViewItems(listView, CurrentPalette);

        internal static void ApplyListViewItems(ListView listView, ThemePalette palette)
        {
            if (listView == null)
            {
                return;
            }

            foreach (ListViewItem item in listView.Items)
            {
                ApplyListViewItem(item, palette);
            }
        }

        public static void ApplyListViewItem(ListViewItem item) => ApplyListViewItem(item, CurrentPalette);

        internal static void ApplyListViewItem(ListViewItem item, ThemePalette palette)
        {
            if (item == null)
            {
                return;
            }

            int index = item.Tag is int sourceIndex ? sourceIndex : item.Index;
            Color backColor = index % 2 == 0 ? palette.ListEvenBackColor : palette.ListOddBackColor;
            item.BackColor = backColor;
            item.ForeColor = palette.TextColor;

            foreach (ListViewItem.ListViewSubItem subItem in item.SubItems)
            {
                subItem.BackColor = backColor;
                subItem.ForeColor = palette.TextColor;
            }
        }

        public static void ApplyToolStripItem(ToolStripItem item)
        {
            ApplyToolStripItem(item, CurrentPalette);
        }

        // Apply an in-memory palette without changing the saved user preference.
        public static void ApplyControlTree(Control control, ThemePalette palette)
        {
            // DockPanel owns its internal panes and tab strips. MainForm themes each open document.
            if (control == null || control is DockPanel)
            {
                return;
            }

            ControlThemeState state = ControlStates.GetValue(control, CreateControlState);
            if (palette.UsesOriginalColors)
            {
                RestoreControl(control, state);
            }
            else
            {
                ApplyPaletteControl(control, state, palette);
            }

            if (control is ToolStrip toolStrip)
            {
                ApplyToolStrip(toolStrip, palette);
            }

            if (control.ContextMenuStrip != null)
            {
                ApplyControlTree(control.ContextMenuStrip, palette);
            }

            foreach (Control child in control.Controls)
            {
                ApplyControlTree(child, palette);
            }
            ApplyControlChrome(control, state, palette);
            if (control is DListView list) list.ApplyPalette(palette);
        }

        private static ControlThemeState CreateControlState(Control control)
        {
            // An unassigned color follows its parent, which may already be themed.
            // Color.Empty restores that inheritance even for controls added later.
            var properties = TypeDescriptor.GetProperties(control);
            ControlThemeState state = new()
            {
                BackColor = properties[nameof(Control.BackColor)].ShouldSerializeValue(control) ? control.BackColor : Color.Empty,
                ForeColor = properties[nameof(Control.ForeColor)].ShouldSerializeValue(control) ? control.ForeColor : Color.Empty
            };

            if (control is FastColoredTextBox textBox)
                FastTextBoxStates.GetValue(textBox, CreateFastTextBoxState);
            if (control is ButtonBase buttonBase)
            {
                state.UseVisualStyleBackColor = buttonBase.UseVisualStyleBackColor;
                state.HasUseVisualStyleBackColor = true;
                state.FlatStyle = buttonBase.FlatStyle;
                state.BorderColor = buttonBase.FlatAppearance.BorderColor;
            }
            if (control is ComboBox combo) state.DrawMode = combo.DrawMode;
            if (control is TextBox input) state.BorderStyle = input.BorderStyle;
            if (NativeTheme.Supports(control))
                control.HandleCreated += (_, _) =>
                {
                    if (state.ChromePalette != null) NativeTheme.Apply(control, state.ChromePalette);
                };

            return state;
        }

        private static void ApplyControlChrome(Control control, ControlThemeState state, ThemePalette palette)
        {
            bool styled = !palette.UsesOriginalColors && !SystemInformation.HighContrast;
            var previous = state.ChromePalette;
            if (!styled && previous == null) return;
            state.ChromePalette = styled ? palette : null;
            switch (control)
            {
                case DataEditForm editor:
                    editor.ApplyInterfaceFont(styled);
                    break;
                case ButtonBase button:
                    button.FlatStyle = styled ? FlatStyle.Flat : state.FlatStyle;
                    button.FlatAppearance.BorderColor = styled ? palette.BorderColor : state.BorderColor;
                    break;
                case ComboBox combo when combo.DropDownStyle == ComboBoxStyle.DropDownList && state.DrawMode == DrawMode.Normal:
                    if (styled != (previous != null))
                    {
                        if (styled) combo.DrawItem += DrawComboItem;
                        else combo.DrawItem -= DrawComboItem;
                        combo.DrawMode = styled ? DrawMode.OwnerDrawFixed : DrawMode.Normal;
                    }
                    break;
                case TextBox input when state.BorderStyle != BorderStyle.None:
                    input.BorderStyle = styled ? BorderStyle.FixedSingle : state.BorderStyle;
                    break;
            }
            if (control.IsHandleCreated && NativeTheme.Supports(control) &&
                ((previous?.IsDark == true) != (state.ChromePalette?.IsDark == true) || control is Form))
                NativeTheme.Apply(control, state.ChromePalette);
        }

        private static void DrawComboItem(object sender, DrawItemEventArgs e)
        {
            var combo = (ComboBox)sender;
            bool selected = e.State.HasFlag(DrawItemState.Selected) && !e.State.HasFlag(DrawItemState.ComboBoxEdit);
            var palette = ControlStates.GetValue(combo, CreateControlState).ChromePalette;
            Color back = selected ? palette.SelectionBackColor : combo.BackColor;
            Color fore = combo.Enabled ? combo.ForeColor : palette.MutedTextColor;
            using var brush = new SolidBrush(back);
            e.Graphics.FillRectangle(brush, e.Bounds);
            string text = e.Index < 0 ? combo.Text : combo.GetItemText(combo.Items[e.Index]);
            TextRenderer.DrawText(e.Graphics, text, combo.Font, e.Bounds, fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private static void ApplyPaletteControl(Control control, ControlThemeState state, ThemePalette palette)
        {
            control.ForeColor = palette.TextColor;

            switch (control)
            {
                case Form:
                    control.BackColor = palette.FormBackColor;
                    break;
                case MenuStrip:
                case ContextMenuStrip:
                case ToolStrip:
                    control.BackColor = palette.MenuBackColor;
                    break;
                case FastColoredTextBox textBox:
                    ApplyFastTextBox(textBox, palette);
                    break;
                case TextBoxBase:
                case ComboBox:
                case ListBox:
                case ListView:
                    control.BackColor = palette.InputBackColor;
                    break;
                case CheckBox:
                case RadioButton:
                    control.BackColor = ParentBackColor(control, palette);
                    if (control is ButtonBase optionButton)
                    {
                        optionButton.UseVisualStyleBackColor = false;
                    }
                    break;
                case ButtonBase buttonBase:
                    buttonBase.UseVisualStyleBackColor = false;
                    control.BackColor = palette.ButtonBackColor;
                    break;
                case Label label:
                    control.BackColor = state.BackColor == LightHeaderBackColor
                        ? palette.HeaderBackColor
                        : ParentBackColor(control, palette);
                    label.ForeColor = palette.TextColor;
                    break;
                case SplitContainer splitContainer:
                    splitContainer.BackColor = palette.BorderColor;
                    break;
                case Panel:
                    control.BackColor = palette.SurfaceBackColor;
                    break;
                default:
                    control.BackColor = ParentBackColor(control, palette);
                    break;
            }
        }

        private static void RestoreControl(Control control, ControlThemeState state)
        {
            control.BackColor = state.BackColor;
            control.ForeColor = state.ForeColor;

            if (control is ButtonBase buttonBase && state.HasUseVisualStyleBackColor)
            {
                buttonBase.UseVisualStyleBackColor = state.UseVisualStyleBackColor;
            }

            if (control is FastColoredTextBox textBox)
            {
                RestoreFastTextBox(textBox);
            }
        }

        private static void ApplyFastTextBox(FastColoredTextBox textBox, ThemePalette palette)
        {
            textBox.BackColor = palette.CodeBackColor;
            textBox.ForeColor = palette.TextColor;
            textBox.IndentBackColor = palette.CodeIndentBackColor;
            textBox.LineNumberColor = palette.CodeLineNumberColor;
            textBox.SelectionColor = Color.FromArgb(80, palette.AccentColor);
            textBox.DisabledColor = Color.FromArgb(100, palette.MutedTextColor);
            textBox.CaretColor = palette.TextColor;
            textBox.CurrentLineColor = Color.FromArgb(18, palette.AccentColor);
            if (textBox.SyntaxHighlighter is MySyntaxHighlighter highlighter)
                highlighter.ApplyTheme(textBox.BackColor);
            textBox.Invalidate();
        }

        private static void RestoreFastTextBox(FastColoredTextBox textBox)
        {
            FastTextBoxThemeState state = FastTextBoxStates.GetValue(textBox, CreateFastTextBoxState);
            textBox.IndentBackColor = state.IndentBackColor;
            textBox.LineNumberColor = state.LineNumberColor;
            textBox.SelectionColor = state.SelectionColor;
            textBox.DisabledColor = state.DisabledColor;
            textBox.CaretColor = state.CaretColor;
            textBox.CurrentLineColor = state.CurrentLineColor;
            if (textBox.SyntaxHighlighter is MySyntaxHighlighter highlighter)
                highlighter.ApplyTheme(textBox.BackColor);
            textBox.Invalidate();
        }

        private static FastTextBoxThemeState CreateFastTextBoxState(FastColoredTextBox textBox)
        {
            return new FastTextBoxThemeState
            {
                CaretColor = textBox.CaretColor,
                IndentBackColor = textBox.IndentBackColor,
                LineNumberColor = textBox.LineNumberColor,
                SelectionColor = textBox.SelectionColor,
                CurrentLineColor = textBox.CurrentLineColor,
                DisabledColor = textBox.DisabledColor
            };
        }

        private static void ApplyToolStrip(ToolStrip toolStrip, ThemePalette palette)
        {
            ToolStripThemeState state = ToolStripStates.GetValue(toolStrip, CreateToolStripState);
            if (palette.UsesOriginalColors)
            {
                if (state.RenderMode == ToolStripRenderMode.Custom)
                    toolStrip.Renderer = state.Renderer;
                else
                    toolStrip.RenderMode = state.RenderMode;
            }
            else
            {
                toolStrip.RenderMode = ToolStripRenderMode.Professional;
                toolStrip.Renderer = new ToolStripProfessionalRenderer(new ThemedColorTable(palette));
            }

            foreach (ToolStripItem item in toolStrip.Items)
            {
                ApplyToolStripItem(item, palette);
            }
        }

        private static ToolStripThemeState CreateToolStripState(ToolStrip toolStrip)
        {
            return new ToolStripThemeState
            {
                Renderer = toolStrip.Renderer,
                RenderMode = toolStrip.RenderMode
            };
        }

        private static void ApplyToolStripItem(ToolStripItem item, ThemePalette palette)
        {
            ToolStripItemThemeState state = ToolStripItemStates.GetValue(item, CreateToolStripItemState);
            if (palette.UsesOriginalColors)
            {
                item.BackColor = state.BackColor;
                item.ForeColor = state.ForeColor;
            }
            else
            {
                item.BackColor = palette.MenuBackColor;
                item.ForeColor = palette.TextColor;
            }

            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem child in menuItem.DropDownItems)
                {
                    ApplyToolStripItem(child, palette);
                }
            }
        }

        private static ToolStripItemThemeState CreateToolStripItemState(ToolStripItem item)
        {
            var properties = TypeDescriptor.GetProperties(item);
            return new ToolStripItemThemeState
            {
                BackColor = properties[nameof(ToolStripItem.BackColor)].ShouldSerializeValue(item) ? item.BackColor : Color.Empty,
                ForeColor = properties[nameof(ToolStripItem.ForeColor)].ShouldSerializeValue(item) ? item.ForeColor : Color.Empty
            };
        }

        private static Color ParentBackColor(Control control, ThemePalette palette)
        {
            return control.Parent?.BackColor ?? palette.SurfaceBackColor;
        }

        private static string NormalizeProfileName(string profileName)
        {
            foreach (string candidate in ProfileNames)
            {
                if (candidate.Equals(profileName, StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }

            return string.Empty;
        }

        private static ThemePalette LoadCustomPalette()
        {
            ThemePalette fallback = DarkPalette.Clone(ProfileCustom);
            string raw = DEXConfig.ReadString(DEXConfig.TAG_THEME_CUSTOM_PALETTE);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallback;
            }

            string[] sections = raw.Split('|', 2);
            if (sections.Length != 2)
            {
                return fallback;
            }

            string[] colors = sections[1].Split(';');
            if (colors.Length != 15)
            {
                return fallback;
            }

            ThemePalette palette = fallback.Clone(ProfileCustom);
            palette.IsDark = bool.TryParse(sections[0], out bool isDark) ? isDark : fallback.IsDark;
            palette.FormBackColor = ParseColor(colors[0], fallback.FormBackColor);
            palette.SurfaceBackColor = ParseColor(colors[1], fallback.SurfaceBackColor);
            palette.InputBackColor = ParseColor(colors[2], fallback.InputBackColor);
            palette.MenuBackColor = ParseColor(colors[3], fallback.MenuBackColor);
            palette.ButtonBackColor = ParseColor(colors[4], fallback.ButtonBackColor);
            palette.HeaderBackColor = ParseColor(colors[5], fallback.HeaderBackColor);
            palette.TextColor = ParseColor(colors[6], fallback.TextColor);
            palette.MutedTextColor = ParseColor(colors[7], fallback.MutedTextColor);
            palette.BorderColor = ParseColor(colors[8], fallback.BorderColor);
            palette.AccentColor = ParseColor(colors[9], fallback.AccentColor);
            palette.ListEvenBackColor = ParseColor(colors[10], fallback.ListEvenBackColor);
            palette.ListOddBackColor = ParseColor(colors[11], fallback.ListOddBackColor);
            palette.DockBackColor = ParseColor(colors[12], fallback.DockBackColor);
            palette.CodeBackColor = ParseColor(colors[13], fallback.CodeBackColor);
            palette.CodeIndentBackColor = ParseColor(colors[14], fallback.CodeIndentBackColor);
            palette.CodeLineNumberColor = palette.MutedTextColor;
            return palette;
        }

        private static string SerializePalette(ThemePalette palette)
        {
            Color[] colors =
            {
                palette.FormBackColor,
                palette.SurfaceBackColor,
                palette.InputBackColor,
                palette.MenuBackColor,
                palette.ButtonBackColor,
                palette.HeaderBackColor,
                palette.TextColor,
                palette.MutedTextColor,
                palette.BorderColor,
                palette.AccentColor,
                palette.ListEvenBackColor,
                palette.ListOddBackColor,
                palette.DockBackColor,
                palette.CodeBackColor,
                palette.CodeIndentBackColor
            };

            return palette.IsDark.ToString().ToLowerInvariant() + "|"
                + string.Join(";", colors.Select(FormatColor));
        }

        private static string FormatColor(Color color)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{color.R},{color.G},{color.B}");
        }

        private static Color ParseColor(string value, Color fallback)
        {
            string[] parts = value.Split(',');
            if (parts.Length != 3)
            {
                return fallback;
            }

            return byte.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out byte r)
                && byte.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out byte g)
                && byte.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out byte b)
                ? Color.FromArgb(r, g, b)
                : fallback;
        }

        public sealed class ThemePalette
        {
            public string Name { get; set; } = ProfileLight;
            public bool UsesOriginalColors { get; set; }
            public bool IsDark { get; set; }
            public Color FormBackColor { get; set; }
            public Color SurfaceBackColor { get; set; }
            public Color InputBackColor { get; set; }
            public Color MenuBackColor { get; set; }
            public Color ButtonBackColor { get; set; }
            public Color HeaderBackColor { get; set; }
            public Color TextColor { get; set; }
            public Color MutedTextColor { get; set; }
            public Color BorderColor { get; set; }
            public Color AccentColor { get; set; }
            public Color SelectionBackColor => Color.FromArgb(
                (3 * InputBackColor.R + AccentColor.R) / 4,
                (3 * InputBackColor.G + AccentColor.G) / 4,
                (3 * InputBackColor.B + AccentColor.B) / 4);
            public Color ListEvenBackColor { get; set; }
            public Color ListOddBackColor { get; set; }
            public Color DockBackColor { get; set; }
            public Color CodeBackColor { get; set; }
            public Color CodeIndentBackColor { get; set; }
            public Color CodeLineNumberColor { get; set; }

            public ThemePalette Clone(string name = null)
            {
                ThemePalette clone = (ThemePalette)MemberwiseClone();
                if (!string.IsNullOrEmpty(name))
                {
                    clone.Name = name;
                }

                return clone;
            }
        }

        private sealed class ControlThemeState
        {
            public Color BackColor { get; init; }
            public Color ForeColor { get; init; }
            public bool UseVisualStyleBackColor { get; set; }
            public bool HasUseVisualStyleBackColor { get; set; }
            public ThemePalette ChromePalette { get; set; }
            public DrawMode DrawMode { get; set; }
            public FlatStyle FlatStyle { get; set; }
            public Color BorderColor { get; set; }
            public BorderStyle BorderStyle { get; set; }
        }

        private sealed class ToolStripThemeState
        {
            public ToolStripRenderer Renderer { get; init; }
            public ToolStripRenderMode RenderMode { get; init; }
        }

        private sealed class ToolStripItemThemeState
        {
            public Color BackColor { get; init; }
            public Color ForeColor { get; init; }
        }

        private sealed class FastTextBoxThemeState
        {
            public Color CaretColor { get; init; }
            public Color IndentBackColor { get; init; }
            public Color LineNumberColor { get; init; }
            public Color SelectionColor { get; init; }
            public Color DisabledColor { get; init; }
            public Color CurrentLineColor { get; init; }
        }

        private sealed class ThemedColorTable : ProfessionalColorTable
        {
            private readonly ThemePalette palette;

            public ThemedColorTable(ThemePalette palette)
            {
                this.palette = palette;
            }

            public override Color ToolStripDropDownBackground => palette.MenuBackColor;
            public override Color MenuBorder => palette.BorderColor;
            public override Color MenuItemBorder => palette.AccentColor;
            public override Color MenuItemSelected => palette.HeaderBackColor;
            public override Color MenuItemSelectedGradientBegin => palette.HeaderBackColor;
            public override Color MenuItemSelectedGradientEnd => palette.HeaderBackColor;
            public override Color MenuItemPressedGradientBegin => palette.HeaderBackColor;
            public override Color MenuItemPressedGradientMiddle => palette.HeaderBackColor;
            public override Color MenuItemPressedGradientEnd => palette.HeaderBackColor;
            public override Color ImageMarginGradientBegin => palette.MenuBackColor;
            public override Color ImageMarginGradientMiddle => palette.MenuBackColor;
            public override Color ImageMarginGradientEnd => palette.MenuBackColor;
            public override Color CheckBackground => palette.HeaderBackColor;
            public override Color CheckSelectedBackground => palette.HeaderBackColor;
            public override Color CheckPressedBackground => palette.HeaderBackColor;
            public override Color SeparatorDark => palette.BorderColor;
            public override Color SeparatorLight => palette.BorderColor;
            public override Color ToolStripBorder => palette.BorderColor;
            public override Color ToolStripGradientBegin => palette.MenuBackColor;
            public override Color ToolStripGradientMiddle => palette.MenuBackColor;
            public override Color ToolStripGradientEnd => palette.MenuBackColor;
        }
    }
}

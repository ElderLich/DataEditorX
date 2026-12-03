namespace DataEditorX
{
    using Config;

    public class DListView : ListView
    {
        private ThemeManager.ThemePalette palette;
        private bool originalGridLines;

        public DListView()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint,
                     true);
            UpdateStyles();
        }

        internal void ApplyPalette(ThemeManager.ThemePalette next)
        {
            bool customHeader = !next.UsesOriginalColors && !SystemInformation.HighContrast;
            if (!OwnerDraw) originalGridLines = GridLines;
            palette = next;
            GridLines = !customHeader && originalGridLines;
            OwnerDraw = customHeader;
            ThemeManager.ApplyListViewItems(this, palette);
            Invalidate(true);
        }

        internal void ApplyItemColors(ListViewItem item) =>
            ThemeManager.ApplyListViewItem(item, palette ?? ThemeManager.CurrentPalette);

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            if (!OwnerDraw || palette == null)
            {
                e.DrawDefault = true;
                return;
            }
            using var background = new SolidBrush(palette.HeaderBackColor);
            using var divider = new Pen(palette.BorderColor);
            e.Graphics.FillRectangle(background, e.Bounds);
            e.Graphics.DrawLine(divider, e.Bounds.Right - 1, e.Bounds.Top + 3, e.Bounds.Right - 1, e.Bounds.Bottom - 4);
            Rectangle text = Rectangle.Inflate(e.Bounds, -4, 0);
            DrawCellText(e.Graphics, e.Header.Text, Font, text, palette.TextColor, e.Header.TextAlign);
        }

        private bool ShowSelection(ListViewItem item) =>
            OwnerDraw && item.Selected && (Focused || !HideSelection) && View == View.Details && FullRowSelect;

        protected override void OnDrawItem(DrawListViewItemEventArgs e) => e.DrawDefault = !ShowSelection(e.Item);

        protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
        {
            if (!ShowSelection(e.Item))
            {
                e.DrawDefault = true;
                return;
            }
            using var back = new SolidBrush(palette.SelectionBackColor);
            e.Graphics.FillRectangle(back, e.Bounds);
            if (e.ColumnIndex == 0)
            {
                using var accent = new SolidBrush(palette.AccentColor);
                e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y, 2, e.Bounds.Height);
            }
            DrawCellText(e.Graphics, e.SubItem.Text, Font, Rectangle.Inflate(e.Bounds, -3, 0), palette.TextColor, e.Header.TextAlign);
            if (e.Item.Focused && Focused && ShowFocusCues)
            {
                // Draw only this cell's segment of the keyboard focus outline.
                var previous = e.Graphics.Save();
                e.Graphics.IntersectClip(e.Bounds);
                var row = e.Item.GetBounds(ItemBoundsPortion.Entire);
                ControlPaint.DrawFocusRectangle(e.Graphics, row, palette.TextColor, palette.SelectionBackColor);
                e.Graphics.Restore(previous);
            }
        }

        private static void DrawCellText(Graphics graphics, string text, Font font, Rectangle bounds, Color ink, HorizontalAlignment alignment)
        {
            var align = alignment switch
            {
                HorizontalAlignment.Right => TextFormatFlags.Right,
                HorizontalAlignment.Center => TextFormatFlags.HorizontalCenter,
                _ => TextFormatFlags.Left
            };
            TextRenderer.DrawText(graphics, text, font, bounds, ink, align | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}

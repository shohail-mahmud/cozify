// Copyright 2025 Takuto Nakamura
//
//    Licensed under the Apache License, Version 2.0 (the "License");
//    you may not use this file except in compliance with the License.
//    You may obtain a copy of the License at
//
//        http://www.apache.org/licenses/LICENSE-2.0
//
//    Unless required by applicable law or agreed to in writing, software
//    distributed under the License is distributed on an "AS IS" BASIS,
//    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//    See the License for the specific language governing permissions and
//    limitations under the License.

namespace Cozify
{
    internal sealed class CozifyColorTable : ProfessionalColorTable
    {
        internal static readonly Color Text = Color.FromArgb(28, 28, 28);
        internal static readonly Color DimText = Color.FromArgb(128, 128, 128);
        internal static readonly Color Accent = Color.FromArgb(217, 89, 0);
        internal static readonly Color Separator = Color.FromArgb(215, 215, 215);
        internal static readonly Color Border = Color.FromArgb(205, 205, 205);
    }

    internal class ContextMenuRenderer : ToolStripProfessionalRenderer
    {
        internal ContextMenuRenderer() : base(new CozifyColorTable())
        {
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var brush = new SolidBrush(Color.FromArgb(252, 252, 252));
            e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(CozifyColorTable.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using var brush = new SolidBrush(CozifyColorTable.Separator);
            e.Graphics.FillRectangle(brush, 8, e.Item.Height / 2 - 1, e.Item.Width - 16, 2);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            var x = e.ArrowRectangle.X + e.ArrowRectangle.Width / 2 - 2;
            var y = e.ArrowRectangle.Y + e.ArrowRectangle.Height / 2 - 3;
            using var brush = new SolidBrush(e.Item?.Selected == true ? CozifyColorTable.Accent : CozifyColorTable.DimText);
            DrawTriangleRight(e.Graphics, brush, x, y);
        }

        private static void DrawTriangleRight(Graphics g, Brush brush, int x, int y)
        {
            g.FillRectangle(brush, x, y, 1, 1);
            g.FillRectangle(brush, x, y + 1, 2, 1);
            g.FillRectangle(brush, x, y + 2, 3, 1);
            g.FillRectangle(brush, x, y + 3, 2, 1);
            g.FillRectangle(brush, x, y + 4, 1, 1);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            var r = e.ImageRectangle;
            float x = r.X + r.Width / 2f - 5;
            float y = r.Y + r.Height / 2f - 5;
            var previous = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            using var pen = new Pen(CozifyColorTable.Accent, 2);
            g.DrawLine(pen, x, y + 6, x + 4, y + 10);
            g.DrawLine(pen, x + 4, y + 10, x + 11, y + 1);
            g.SmoothingMode = previous;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Text) && e.Item is CustomToolStripMenuItem item)
            {
                var size = e.Graphics.MeasureString(e.Text, item.Font, int.MaxValue, StringFormat.GenericTypographic);
                PixelFont.DrawText(
                    e.Graphics,
                    e.Text.ToLowerInvariant(),
                    item.Font,
                    e.Item.Selected ? CozifyColorTable.Accent : item.ForeColor,
                    e.TextRectangle.X,
                    (e.Item.Height - size.Height) / 2f
                );
            }
            else
            {
                base.OnRenderItemText(e);
            }
        }
    }
}

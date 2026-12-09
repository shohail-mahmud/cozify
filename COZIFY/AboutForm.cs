// Copyright 2026 Shohail Mahmud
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

using Cozify.Properties;
using System.Diagnostics;

namespace Cozify
{
    internal sealed class AboutForm : Form
    {
        internal AboutForm()
        {
            Text = "about cozify";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 378);
            BackColor = Color.FromArgb(252, 252, 252);
            Icon = Resources.AppIcon;
            KeyPreview = true;

            var panel = new AboutPanel();
            panel.CloseRequested += (_, _) => Close();
            Controls.Add(panel);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    internal sealed class AboutPanel : Control
    {
        private const float BaseWidth = 420;
        private const float BaseHeight = 378;

        internal event EventHandler? CloseRequested;

        private readonly Color text = Color.FromArgb(28, 28, 28);
        private readonly Color dim = Color.FromArgb(128, 128, 128);
        private readonly Color accent = Color.FromArgb(217, 89, 0);

        private RectangleF githubRect;
        private RectangleF closeRect;
        private bool closeHover;

        internal AboutPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(252, 252, 252);
            Dock = DockStyle.Fill;
        }

        private float ScaleFactor => DeviceDpi / 96f;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float s = ScaleFactor;

            float x = 28 * s;
            float y = 26 * s;

            y = SessionLine(g, s, x, y, "devby",
                "shohail mahmud - developer from bangladesh,",
                "learning by building.");
            y += 12 * s;
            y = SessionLine(g, s, x, y, "cozify --about",
                "cozify v" + Application.ProductVersion + " - a cozy pixel campfire that",
                "lives on your taskbar.");
            y += 12 * s;

            PixelFont.DrawText(g, "$", PixelFont.Body, accent, x, y);
            PixelFont.DrawText(g, "contact", PixelFont.Body, text, x + 2 * CharWidth(g), y);
            y += 24 * s;
            var githubLabel = "github.com/shohail-mahmud";
            PixelFont.DrawText(g, githubLabel, PixelFont.Body, accent, x + 2 * CharWidth(g), y);
            githubRect = new RectangleF(x + 2 * CharWidth(g) - 4, y - 2, TextWidth(g, githubLabel) + 8, 20 * s);
            y += 24 * s;

            PixelFont.DrawText(g, "$", PixelFont.Body, accent, x, y);
            PixelFont.DrawText(g, "credits", PixelFont.Body, text, x + 2 * CharWidth(g), y);
            y += 24 * s;
            PixelFont.DrawText(g, "takes inspiration from runcat", PixelFont.Tiny, dim, x + 2 * CharWidth(g), y);
            y += 30 * s;

            var closeLabel = closeHover ? "[ close ]" : "[ close ]";
            PixelFont.DrawText(g, closeLabel, PixelFont.Body, accent, x + 2 * CharWidth(g), y);
            var closeWidth = TextWidth(g, closeLabel);
            closeRect = new RectangleF(x + 2 * CharWidth(g) - 4, y - 3, closeWidth + 8, 22 * s);
            using (var brush = new SolidBrush(accent))
            {
                g.FillRectangle(brush, x + 2 * CharWidth(g) + closeWidth + 8, y + 1, 7 * s, 12 * s);
            }
        }

        private float CharWidth(Graphics g)
        {
            return g.MeasureString("0", PixelFont.Body, int.MaxValue, StringFormat.GenericTypographic).Width;
        }

        private float TextWidth(Graphics g, string s)
        {
            return g.MeasureString(s, PixelFont.Body, int.MaxValue, StringFormat.GenericTypographic).Width;
        }

        private float SessionLine(Graphics g, float s, float x, float y, string command, params string[] output)
        {
            PixelFont.DrawText(g, "$", PixelFont.Body, accent, x, y);
            PixelFont.DrawText(g, command, PixelFont.Body, text, x + 2 * CharWidth(g), y);
            y += 24 * s;
            foreach (var line in output)
            {
                PixelFont.DrawText(g, line, PixelFont.Body, text, x + 2 * CharWidth(g), y);
                y += 22 * s;
            }
            return y;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var overLink = githubRect.Contains(e.Location);
            var overClose = closeRect.Contains(e.Location);
            Cursor = overLink || overClose ? Cursors.Hand : Cursors.Default;
            if (overClose != closeHover)
            {
                closeHover = overClose;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (githubRect.Contains(e.Location))
            {
                OpenUrl("https://github.com/shohail-mahmud");
            }
            else if (closeRect.Contains(e.Location))
            {
                CloseRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch { }
        }
    }
}

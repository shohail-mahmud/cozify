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

namespace Cozify
{
    internal sealed record StatsSnapshot(
        float CpuPercent,
        float? GpuPercent,
        uint MemoryPercent,
        string? TemperatureText,
        string SentText,
        string ReceivedText,
        string SpeedSourceLabel
    );

    internal sealed class StatsPanel : Control
    {
        private const float BaseWidth = 252;
        private const float BaseHeight = 214;

        private readonly Color text = Color.FromArgb(28, 28, 28);
        private readonly Color dim = Color.FromArgb(128, 128, 128);
        private readonly Color accent = Color.FromArgb(217, 89, 0);
        private readonly Color hot = Color.FromArgb(200, 40, 0);
        private readonly Color separator = Color.FromArgb(215, 215, 215);

        private StatsSnapshot snapshot = new(0, null, 0, null, "--", "--", "");

        internal StatsPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(252, 252, 252);
            Size = ToPixels(BaseWidth, BaseHeight);
        }

        internal void UpdateStats(StatsSnapshot stats)
        {
            snapshot = stats;
            Invalidate();
        }

        private float ScaleFactor => DeviceDpi / 96f;

        private Size ToPixels(float w, float h) => new((int)Math.Round(w * ScaleFactor), (int)Math.Round(h * ScaleFactor));

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float s = ScaleFactor;
            var snap = snapshot;
            var cw = g.MeasureString("0", PixelFont.Body, int.MaxValue, StringFormat.GenericTypographic).Width;

            PixelFont.DrawText(g, "cozify v" + Application.ProductVersion, PixelFont.Title, accent, 12 * s, 12 * s);
            PixelFont.DrawTextRight(g, "mode: " + snap.SpeedSourceLabel.ToLowerInvariant(), PixelFont.Small, dim, (BaseWidth - 12) * s, 14 * s);

            float y = 42 * s;
            PixelFont.DrawText(g, "$", PixelFont.Body, accent, 12 * s, y);
            PixelFont.DrawText(g, "stats", PixelFont.Body, dim, 12 * s + 2 * cw, y);

            y += 26 * s;
            DrawMeterRow(g, cw, "cpu", $"{snap.CpuPercent:0}%", snap.CpuPercent, y);
            y += 24 * s;
            DrawMeterRow(g, cw, "gpu", snap.GpuPercent is null ? "n/a" : $"{snap.GpuPercent:0}%", snap.GpuPercent ?? 0, y);
            y += 24 * s;
            DrawMeterRow(g, cw, "mem", $"{snap.MemoryPercent:0}%", snap.MemoryPercent, y);
            y += 24 * s;

            PixelFont.DrawText(g, "temp", PixelFont.Body, text, 12 * s, y);
            PixelFont.DrawTextRight(g, (snap.TemperatureText ?? "n/a").ToLowerInvariant(), PixelFont.BodyBold, text, (BaseWidth - 12) * s, y);
            y += 24 * s;

            PixelFont.DrawText(g, "net", PixelFont.Body, text, 12 * s, y);
            PixelFont.DrawText(g, "up " + snap.SentText.ToLowerInvariant(), PixelFont.Body, dim, 12 * s + 8 * cw, y);
            y += 20 * s;
            PixelFont.DrawText(g, "dn " + snap.ReceivedText.ToLowerInvariant(), PixelFont.Body, dim, 12 * s + 8 * cw, y);
        }

        private void DrawMeterRow(Graphics g, float cw, string label, string value, float percent, float y)
        {
            float s = ScaleFactor;
            PixelFont.DrawText(g, label, PixelFont.Body, text, 12 * s, y);

            int filled = (int)Math.Round(percent / 100f * 16);
            float bx = 12 * s + 8 * cw;
            PixelFont.DrawText(g, "[", PixelFont.Body, dim, bx, y);
            if (filled > 0)
            {
                PixelFont.DrawText(g, new string('#', filled), PixelFont.Body, percent >= 70 ? hot : accent, bx + cw, y);
            }
            PixelFont.DrawText(g, new string('-', 16 - filled), PixelFont.Body, dim, bx + cw * (1 + filled), y);
            PixelFont.DrawText(g, "]", PixelFont.Body, dim, bx + cw * 17, y);

            PixelFont.DrawTextRight(g, value, PixelFont.BodyBold, text, (BaseWidth - 12) * s, y);
        }
    }
}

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

using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Cozify
{
    internal sealed class PixelFire
    {
        private const int Width = 16;
        private const int Height = 16;
        private const int FlameRows = 11;
        private const int MaxHeat = 45;

        private static readonly int[] Fuel = [0, 0, 1, 4, 9, 16, 24, 30, 30, 24, 16, 9, 4, 1, 0, 0];

        private static readonly Color White = Color.FromArgb(255, 246, 214);
        private static readonly Color Yellow = Color.FromArgb(255, 214, 92);
        private static readonly Color Orange = Color.FromArgb(255, 122, 26);
        private static readonly Color Red = Color.FromArgb(214, 62, 24);
        private static readonly Color LogLight = Color.FromArgb(176, 113, 63);
        private static readonly Color LogDark = Color.FromArgb(122, 74, 38);
        private static readonly Color LogChar = Color.FromArgb(74, 44, 23);

        private readonly int[] heat = new int[Width * FlameRows];
        private readonly Random random = new();
        private double wind;
        private float intensity;

        internal void SetLoad(float percent)
        {
            float target = Math.Clamp(percent, 0f, 100f) / 100f;
            intensity += (target - intensity) * 0.25f;
        }

        internal void Step()
        {
            float scale = 0.95f + 0.475f * intensity;
            for (int x = 0; x < Width; x++)
            {
                int fuel = (int)Math.Round(Fuel[x] * scale) + random.Next(-2, 3);
                heat[(FlameRows - 1) * Width + x] = Math.Clamp(fuel, 0, MaxHeat);
            }

            wind += (random.NextDouble() - 0.5) * 0.12;
            wind = Math.Clamp(wind, -0.55, 0.55);

            for (int y = 1; y < FlameRows; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int source = heat[y * Width + x];
                    int decay = Math.Max(1, (int)Math.Round(random.Next(2, 6) * (1 - 0.25 * intensity))) + (y <= 2 ? 1 : 0);
                    double roll = random.NextDouble();
                    int shift = roll < 0.18 ? -1 : (roll > 0.82 ? 1 : 0);
                    if (random.NextDouble() < Math.Abs(wind))
                    {
                        shift += wind > 0 ? 1 : -1;
                    }
                    int target = Math.Clamp(x + shift, 0, Width - 1);
                    heat[(y - 1) * Width + target] = Math.Max(0, source - decay);
                }
            }
        }

        internal Bitmap Render(FlameStyle style, Theme theme)
        {
            using var art = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
            for (int y = 0; y < FlameRows; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int h = heat[y * Width + x];
                    if (h <= 0) continue;
                    art.SetPixel(x, y, h >= 25 ? White : h >= 17 ? Yellow : h >= 9 ? Orange : Red);
                }
            }
            DrawLogs(art);

            var frame = new Bitmap(Width * 2, Height * 2, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(frame))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(art, 0, 0, Width * 2, Height * 2);
            }

            if (style == FlameStyle.Mono)
            {
                bool dark = theme == Theme.Dark;
                var shaded = frame.RecolorShaded(dark ? 125 : 25, dark ? 255 : 135);
                frame.Dispose();
                return shaded;
            }

            return frame;
        }

        private static void DrawLogs(Bitmap art)
        {
            for (int x = 1; x < 8; x++)
            {
                int top = 13 - (x - 1) / 2;
                for (int y = top; y < Math.Min(top + 3, 16); y++)
                {
                    art.SetPixel(x, y, LogDark);
                }
            }
            for (int x = 8; x < 15; x++)
            {
                int top = 13 - (14 - x) / 2;
                for (int y = top; y < Math.Min(top + 3, 16); y++)
                {
                    if (art.GetPixel(x, y).A == 0) art.SetPixel(x, y, LogDark);
                }
            }
            art.SetPixel(4, 12, LogLight);
            art.SetPixel(5, 13, LogLight);
            art.SetPixel(11, 12, LogLight);
            art.SetPixel(10, 13, LogLight);
            foreach (int x in new[] { 1, 2, 3, 12, 13, 14 })
            {
                for (int y = 12; y < 16; y++)
                {
                    art.SetPixel(x, y, LogLight);
                }
            }
            foreach (int x in new[] { 6, 7, 8 })
            {
                for (int y = 12; y < 16; y++)
                {
                    art.SetPixel(x, y, LogLight);
                }
            }
            art.SetPixel(2, 13, LogChar);
            art.SetPixel(7, 13, LogChar);
            art.SetPixel(13, 13, LogChar);
            art.SetPixel(1, 12, LogChar);
            art.SetPixel(3, 12, LogChar);
            art.SetPixel(12, 12, LogChar);
            art.SetPixel(14, 12, LogChar);
            art.SetPixel(1, 15, LogChar);
            art.SetPixel(3, 15, LogChar);
            art.SetPixel(12, 15, LogChar);
            art.SetPixel(14, 15, LogChar);
            art.SetPixel(6, 11, Orange);
            art.SetPixel(7, 11, Red);
            art.SetPixel(8, 11, Red);
            art.SetPixel(9, 11, Orange);
            art.SetPixel(7, 12, LogChar);
            art.SetPixel(8, 12, LogChar);
            art.SetPixel(4, 15, LogChar);
            art.SetPixel(5, 15, LogChar);
            art.SetPixel(9, 15, LogChar);
            art.SetPixel(10, 15, LogChar);
            art.SetPixel(2, 15, LogLight);
            art.SetPixel(13, 15, LogLight);
        }
    }
}

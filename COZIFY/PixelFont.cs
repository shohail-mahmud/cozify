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
    internal static class PixelFont
    {
        internal static readonly Font Body = new("Consolas", 9f);
        internal static readonly Font BodyBold = new("Consolas", 9f, FontStyle.Bold);
        internal static readonly Font Small = new("Consolas", 8f);
        internal static readonly Font SmallBold = new("Consolas", 8f, FontStyle.Bold);
        internal static readonly Font Tiny = new("Consolas", 7.5f);
        internal static readonly Font Title = new("Consolas", 10f, FontStyle.Bold);
        internal static readonly Font TitleLarge = new("Consolas", 15f, FontStyle.Bold);

        internal static void DrawText(Graphics g, string text, Font font, Color color, float x, float y)
        {
            using var brush = new SolidBrush(color);
            g.DrawString(text, font, brush, x, y, StringFormat.GenericTypographic);
        }

        internal static void DrawTextRight(Graphics g, string text, Font font, Color color, float rightX, float y)
        {
            var size = g.MeasureString(text, font, int.MaxValue, StringFormat.GenericTypographic);
            DrawText(g, text, font, color, rightX - size.Width, y);
        }

        internal static void DrawTextCentered(Graphics g, string text, Font font, Color color, float centerX, float y, float width)
        {
            var size = g.MeasureString(text, font, int.MaxValue, StringFormat.GenericTypographic);
            DrawText(g, text, font, color, centerX + (width - size.Width) / 2f, y);
        }

        internal static void DrawSpacedText(Graphics g, string text, Font font, Color color, float x, float y, float spacing)
        {
            foreach (var ch in text)
            {
                DrawText(g, ch.ToString(), font, color, x, y);
                x += g.MeasureString(ch.ToString(), font, int.MaxValue, StringFormat.GenericTypographic).Width + spacing;
            }
        }

        internal static void DrawSpacedTextCentered(Graphics g, string text, Font font, Color color, float centerX, float y, float width, float spacing)
        {
            float total = -spacing;
            foreach (var ch in text)
            {
                total += g.MeasureString(ch.ToString(), font, int.MaxValue, StringFormat.GenericTypographic).Width + spacing;
            }
            DrawSpacedText(g, text, font, color, centerX + (width - total) / 2f, y, spacing);
        }
    }
}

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
    internal class CustomToolStripMenuItem : ToolStripMenuItem
    {
        internal CustomToolStripMenuItem() : base()
        {
            Font = PixelFont.Body;
            ForeColor = CozifyColorTable.Text;
        }

        internal CustomToolStripMenuItem(string? text) : base(text)
        {
            Font = PixelFont.Body;
            ForeColor = CozifyColorTable.Text;
        }

        private CustomToolStripMenuItem(string? text, Image? image, object? tag, bool isChecked, EventHandler? onClick) : base(text, image, onClick)
        {
            Tag = tag;
            Checked = isChecked;
            Font = PixelFont.Body;
            ForeColor = CozifyColorTable.Text;
        }

        public override Size GetPreferredSize(Size constrainingSize)
        {
            var width = 120;
            if (!string.IsNullOrEmpty(Text))
            {
                using var g = Graphics.FromHwnd(IntPtr.Zero);
                var measured = g.MeasureString(Text, Font, int.MaxValue, StringFormat.GenericTypographic);
                width = (int)Math.Ceiling(measured.Width) + 52;
            }
            return new Size(width, 26);
        }

        internal void SetupSubMenusFromEnum<T>(
            Func<T, string> getTitle,
            Action<CustomToolStripMenuItem, object?, EventArgs> onClick,
            Func<T, bool> isChecked,
            Func<T, bool>? isVisible = null
        ) where T : Enum
        {
            isVisible ??= _ => true;
            var items = new List<CustomToolStripMenuItem>();
            foreach (T value in Enum.GetValues(typeof(T)))
            {
                if (!isVisible(value)) continue;
                var entityName = getTitle(value);
                var item = new CustomToolStripMenuItem(
                    entityName,
                    null,
                    value,
                    isChecked(value),
                    (sender, e) => onClick(this, sender, e)
                );
                items.Add(item);
            }
            DropDownItems.AddRange([.. items]);
        }
    }
}

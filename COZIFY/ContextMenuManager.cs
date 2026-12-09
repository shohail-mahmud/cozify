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

using Cozify.Properties;
using System.ComponentModel;

namespace Cozify
{
    internal class ContextMenuManager : IDisposable
    {
        private readonly StatsPanel statsPanel = new();
        private readonly NotifyIcon notifyIcon = new();
        private readonly ContextMenuStrip contextMenuStrip;
        private readonly PixelFire fire = new();
        private readonly object fireLock = new();
        private Icon? shownIcon;
        private DateTime lastMenuClose = DateTime.MinValue;
        private readonly Func<Theme> getSystemTheme;
        private readonly Func<FlameStyle> getFlameStyle;
        private AboutForm? aboutForm;

        internal ContextMenuManager(
            Func<Theme> getSystemTheme,
            Func<FlameStyle> getFlameStyle,
            Action<FlameStyle> setFlameStyle,
            Func<SpeedSource> getSpeedSource,
            Action<SpeedSource> setSpeedSource,
            Func<SpeedSource, bool> isSpeedSourceAvailable,
            Func<FPSMaxLimit> getFPSMaxLimit,
            Action<FPSMaxLimit> setFPSMaxLimit,
            Func<TemperatureUnit> getTemperatureUnit,
            Action<TemperatureUnit> setTemperatureUnit,
            Func<bool> getLaunchAtStartup,
            Func<bool, bool> toggleLaunchAtStartup,
            Action uninstall,
            Action onExit
        )
        {
            this.getSystemTheme = getSystemTheme;
            this.getFlameStyle = getFlameStyle;

            var statsHost = new ToolStripControlHost(statsPanel);

            var speedSourceMenu = new CustomToolStripMenuItem(Strings.Menu_SpeedSource);
            speedSourceMenu.SetupSubMenusFromEnum<SpeedSource>(
                s => s.GetLocalizedString(),
                (parent, sender, e) =>
                {
                    HandleMenuItemSelection<SpeedSource>(
                        parent,
                        sender,
                        (string? s, out SpeedSource ss) => SpeedSourceExtension.TryParse(s, out ss),
                        s => setSpeedSource(s)
                    );
                },
                s => getSpeedSource() == s,
                isSpeedSourceAvailable
            );

            var fpsMaxLimitMenu = new CustomToolStripMenuItem(Strings.Menu_FPSMaxLimit);
            fpsMaxLimitMenu.SetupSubMenusFromEnum<FPSMaxLimit>(
                f => f.GetString(),
                (parent, sender, e) =>
                {
                    HandleMenuItemSelection<FPSMaxLimit>(
                        parent,
                        sender,
                        (string? s, out FPSMaxLimit f) => FPSMaxLimitExtension.TryParse(s, out f),
                        f => setFPSMaxLimit(f)
                    );
                },
                f => getFPSMaxLimit() == f
            );

            var temperatureUnitMenu = new CustomToolStripMenuItem(Strings.Menu_TemperatureUnit);
            temperatureUnitMenu.SetupSubMenusFromEnum<TemperatureUnit>(
                u => u.GetLocalizedString(),
                (parent, sender, e) =>
                {
                    HandleMenuItemSelection<TemperatureUnit>(
                        parent,
                        sender,
                        (string? s, out TemperatureUnit u) => Enum.TryParse(s, out u),
                        u => setTemperatureUnit(u)
                    );
                },
                u => getTemperatureUnit() == u
            );

            var launchAtStartupMenu = new CustomToolStripMenuItem(Strings.Menu_LaunchAtStartup)
            {
                Checked = getLaunchAtStartup()
            };
            launchAtStartupMenu.Click += (sender, e) => HandleStartupMenuClick(sender, toggleLaunchAtStartup);

            var flameStyleMenu = new CustomToolStripMenuItem(Strings.Menu_FlameStyle);
            flameStyleMenu.SetupSubMenusFromEnum<FlameStyle>(
                f => f.GetLocalizedString(),
                (parent, sender, e) =>
                {
                    HandleMenuItemSelection<FlameStyle>(
                        parent,
                        sender,
                        (string? s, out FlameStyle f) => FlameStyleExtension.TryParse(s, out f),
                        f => setFlameStyle(f)
                    );
                    RefreshIcons();
                },
                f => getFlameStyle() == f
            );

            var settingsMenu = new CustomToolStripMenuItem(Strings.Menu_Settings);
            settingsMenu.DropDownItems.AddRange(
                speedSourceMenu,
                fpsMaxLimitMenu,
                temperatureUnitMenu,
                flameStyleMenu,
                launchAtStartupMenu
            );

            var aboutMenu = new CustomToolStripMenuItem(Strings.Menu_About);
            aboutMenu.Click += (sender, e) => ShowOrActivateAboutWindow();

            var uninstallMenu = new CustomToolStripMenuItem(Strings.Menu_Uninstall);
            uninstallMenu.Click += (sender, e) => uninstall();

            var exitMenu = new CustomToolStripMenuItem(Strings.Menu_Exit);
            exitMenu.Click += (sender, e) => onExit();

            contextMenuStrip = new ContextMenuStrip(new Container())
            {
                ShowImageMargin = false,
                ShowCheckMargin = true,
                Padding = new Padding(2),
            };
            contextMenuStrip.Items.AddRange(
                statsHost,
                new ToolStripSeparator(),
                aboutMenu,
                settingsMenu,
                uninstallMenu,
                exitMenu
            );
            contextMenuStrip.Renderer = new ContextMenuRenderer();
            contextMenuStrip.Closing += (_, _) => lastMenuClose = DateTime.Now;

            for (int i = 0; i < 10; i++) fire.Step();
            RenderFrame();

            notifyIcon.MouseClick += NotifyIcon_MouseClick;
            notifyIcon.Visible = true;
        }

        private void NotifyIcon_MouseClick(object? sender, MouseEventArgs e)
        {
            if (contextMenuStrip.Visible)
            {
                contextMenuStrip.Close();
                return;
            }
            if ((DateTime.Now - lastMenuClose).TotalMilliseconds < 350) return;
            var cursor = Cursor.Position;
            contextMenuStrip.Size = contextMenuStrip.GetPreferredSize(Size.Empty);
            var size = contextMenuStrip.Size;
            var area = Screen.FromPoint(cursor).WorkingArea;
            var x = Math.Clamp(cursor.X - size.Width - 12, area.Left, area.Right - size.Width);
            var y = Math.Clamp(cursor.Y - size.Height - 12, area.Top, area.Bottom - size.Height);
            contextMenuStrip.Show(new Point(x, y));
        }

        private static void HandleMenuItemSelection<T>(
            ToolStripMenuItem parentMenu,
            object? sender,
            CustomTryParseDelegate<T> tryParseMethod,
            Action<T> assignValueAction
        )
        {
            if (sender is null) return;
            var item = (ToolStripMenuItem)sender;
            foreach (ToolStripItem childItem in parentMenu.DropDownItems)
            {
                if (childItem is ToolStripMenuItem menuItem)
                {
                    menuItem.Checked = false;
                }
            }
            item.Checked = true;

            if (item.Tag is T tagValue)
            {
                assignValueAction(tagValue);
            }
            else if (tryParseMethod(item.Text, out T parsedValue))
            {
                assignValueAction(parsedValue);
            }
        }

        private static void HandleStartupMenuClick(object? sender, Func<bool, bool> toggleLaunchAtStartup)
        {
            if (sender is null) return;
            var item = (ToolStripMenuItem)sender;
            try
            {
                if (toggleLaunchAtStartup(item.Checked))
                {
                    item.Checked = !item.Checked;
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, Strings.Message_Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowOrActivateAboutWindow()
        {
            if (aboutForm is null)
            {
                aboutForm = new AboutForm();
                aboutForm.FormClosed += (sender, e) =>
                {
                    aboutForm = null;
                };
                aboutForm.Show();
            }
            else
            {
                aboutForm.Activate();
            }
        }

        internal void ShowBalloonTip(BalloonTipType balloonTipType)
        {
            var info = balloonTipType.GetInfo();
            notifyIcon.ShowBalloonTip(5000, info.Title, info.Text, info.Icon);
        }

        internal void AdvanceFrame(float loadPercent)
        {
            lock (fireLock)
            {
                fire.SetLoad(loadPercent);
                fire.Step();
                RenderFrame();
            }
        }

        internal void SetStats(StatsSnapshot snapshot)
        {
            statsPanel.UpdateStats(snapshot);
        }

        internal void SetNotifyIconText(string text)
        {
            notifyIcon.Text = text;
        }

        internal void HideNotifyIcon()
        {
            notifyIcon.Visible = false;
        }

        internal void RefreshIcons()
        {
            lock (fireLock)
            {
                RenderFrame();
            }
        }

        private void RenderFrame()
        {
            using var frame = fire.Render(getFlameStyle(), getSystemTheme());
            var icon = frame.ToIcon();
            notifyIcon.Icon = icon;
            shownIcon?.Dispose();
            shownIcon = icon;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                shownIcon?.Dispose();

                if (notifyIcon is not null)
                {
                    notifyIcon.ContextMenuStrip?.Dispose();
                    notifyIcon.Dispose();
                }

                aboutForm?.Dispose();
            }
        }

        private delegate bool CustomTryParseDelegate<T>(string? value, out T result);
    }
}

using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Reflection;

namespace MultiMonitorSwitcher
{
    public class TrayApp : ApplicationContext
    {
        private NotifyIcon trayIcon;

        public TrayApp()
        {
            trayIcon = new NotifyIcon()
            {
                Icon = SystemIcons.Application,
                Visible = true,
                Text = "多显示器控制"
            };

            trayIcon.ContextMenuStrip = BuildMenu();
        }

        private ContextMenuStrip BuildMenu()
        {
            var menu = new ContextMenuStrip();

            menu.Items.Add("📺 显示器信息", null, (s, e) => ShowMonitorInfo());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("🔁 复制模式", null, (s, e) => RunSwitch("/clone"));
            menu.Items.Add("🖥️ 扩展模式", null, (s, e) => RunSwitch("/extend"));
            menu.Items.Add("💻 仅主屏", null, (s, e) => RunSwitch("/internal"));
            menu.Items.Add("🖥️ 仅外接屏", null, (s, e) => RunSwitch("/external"));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("❌ 退出", null, (s, e) => ExitThread());

            return menu;
        }

        private void RunSwitch(string arg)
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = "displayswitch.exe",
                Arguments = arg,
                UseShellExecute = true
            });
        }

        private void ShowMonitorInfo()
        {
            string msg = MonitorInfo.GetAllMonitorInfo();
            MessageBox.Show(msg, "显示器信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public static class MonitorInfo
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct DEVMODE
        {
            private const int CCHDEVICENAME = 32;
            private const int CCHFORMNAME = 32;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHDEVICENAME)]
            public string dmDeviceName;

            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;

            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;

            public int dmColor;
            public int dmDuplex;
            public int dmYResolution;
            public int dmTTOption;
            public int dmCollate;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHFORMNAME)]
            public string dmFormName;

            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

        public static string GetAllMonitorInfo()
        {
            string result = "";

            foreach (var scr in Screen.AllScreens)
            {
                DEVMODE dm = new DEVMODE();
                dm.dmSize = (short)Marshal.SizeOf(dm);

                if (EnumDisplaySettings(scr.DeviceName, -1, ref dm))
                {
                    result +=
                        $"显示器：{scr.DeviceName}\n" +
                        $"主屏：{scr.Primary}\n" +
                        $"分辨率：{dm.dmPelsWidth} x {dm.dmPelsHeight}\n" +
                        $"刷新率：{dm.dmDisplayFrequency} Hz\n\n";
                }
            }

            return result;
        }

        public static class AutoStart
        {
            private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

            public static void SetAutoStart(bool enable)
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, true)!;

                string exePath = Application.ExecutablePath;
                string name = Application.ProductName;

                if (enable)
                {
                    key.SetValue(name, exePath);
                }
                else
                {
                    if (key.GetValue(name) != null)
                        key.DeleteValue(name);
                }
            }

            public static bool IsAutoStartEnabled()
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, false)!;
                string name = Application.ProductName;

                return key.GetValue(name) != null;
            }
        }
    }
}

using System;
using System.Windows.Forms;
using MultiMonitorSwitcher;

namespace MultiMonitorSwitcher
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new TrayApp());
        }
    }
}

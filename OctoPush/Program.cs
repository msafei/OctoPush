// Program.cs
using System;
using System.Windows.Forms;
using OctoPush.Forms;

namespace OctoPush
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm()); 
        }
    }
}

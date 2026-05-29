using System;
using System.Windows.Forms;

namespace CyberSecAssistant
{
    internal static class MainApp
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new MainForm());
        }
    }
}
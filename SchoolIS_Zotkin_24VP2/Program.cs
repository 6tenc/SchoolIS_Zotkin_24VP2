using System;
using System.Windows.Forms;

namespace SchoolIS_Zotkin_24VP2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            Application.Run(new StartForm()); 
        }
    }
}
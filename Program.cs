using System;
using System.Windows.Forms;

namespace MaquinaExpendedora_AVVR
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMaquinaExpendedora());
        }
    }
}
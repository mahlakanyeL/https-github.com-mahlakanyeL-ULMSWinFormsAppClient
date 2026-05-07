using System;
using System.Windows.Forms;

namespace ULMSWinFormsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Forms.FrmLogin());
        }
    }
}

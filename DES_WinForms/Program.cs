using System;
using System.Windows.Forms;

namespace DES_Encryption
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Nhom3());
        }
    }
}

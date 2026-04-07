using System;
using System.Windows.Forms;

namespace PasswordGenerator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new form());
        }
    }
}
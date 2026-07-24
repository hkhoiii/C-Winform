using System;
using System.Windows.Forms;
using PhoneStore.Forms;

namespace PhoneStore
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}

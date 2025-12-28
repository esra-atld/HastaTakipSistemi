using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    static class Program
    {
        /// <summary>
        /// Uygulamanýn ana girdi noktasý.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ÖNEMLÝ DEÐÝÞÝKLÝK BURADA:
            // Program artýk LoginForm ile deðil, Form1 (Ana Form) ile baþlayacak.
            Application.Run(new Form1());
        }
    }
}
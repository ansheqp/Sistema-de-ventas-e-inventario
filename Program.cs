using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SYSVENTAS_LURDFER
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
         
            frmLogin login = new frmLogin();

            if (login.ShowDialog() == DialogResult.OK)
            {
                frmPrincipal principal = new frmPrincipal();
                principal.usuarioActual = login.usuarioLogueado;
                Application.Run(principal);
            }
        }
    }
}

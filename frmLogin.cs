using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SYSVENTAS_LURDFER
{
    public partial class frmLogin : Form
    {
        public string usuarioLogueado = "";

        public frmLogin()
        {
            InitializeComponent();
            txtClave.PasswordChar = '*';
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string ruta = Application.StartupPath + "\\usuarios.txt";

            if (!File.Exists(ruta))
            {
                MessageBox.Show("No existe el archivo de usuarios.");
                return;
            }

            if (txtUsuario.Text == "" || txtClave.Text == "")
            {
                MessageBox.Show("Ingrese usuario y clave.");
                return;
            }

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                string[] datos = linea.Split('|');

                if (datos.Length == 3)
                {
                    if (datos[0].ToUpper() == txtUsuario.Text.ToUpper() && datos[1] == txtClave.Text)
                    {
                        usuarioLogueado = datos[2];
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        return;
                    }
                }
            }

            MessageBox.Show("Usuario o clave incorrectos.");
            txtClave.Clear();
            txtClave.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

       
    }
    
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SYSVENTAS_LURDFER
{ 
    public partial class frmProductos : Form
    {
        List<string[]> productos = new List<string[]>();
        
        string ruta = Application.StartupPath + "\\productos.txt";

        int filaElegida = -1;  // -1 = ninguno

        public frmProductos()
        {
            InitializeComponent();

            dgvListaProductos.ColumnCount = 7;
            dgvListaProductos.Columns[0].Name = "CÓDIGO";
            dgvListaProductos.Columns[1].Name = "PRODUCTO";
            dgvListaProductos.Columns[2].Name = "CATEGORÍA";
            dgvListaProductos.Columns[3].Name = "UNIDAD";
            dgvListaProductos.Columns[4].Name = "STOCK";
            dgvListaProductos.Columns[5].Name = "PRECIO";
            dgvListaProductos.Columns[6].Name = "STOCK MÍNIMO";

            dgvListaProductos.Columns[0].Width = 100;
            dgvListaProductos.Columns[1].Width = 250;
            dgvListaProductos.Columns[2].Width = 110;
            dgvListaProductos.Columns[3].Width = 90;
            dgvListaProductos.Columns[4].Width = 70;
            dgvListaProductos.Columns[5].Width = 80;
            dgvListaProductos.Columns[6].Width = 100;
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            cboCategoria.Items.Add("LÁCTEOS");
            cboCategoria.Items.Add("ABARROTES");
            cboCategoria.Items.Add("LEGUMBRES");
            cboCategoria.Items.Add("BEBIDAS");
            cboCategoria.Items.Add("CONDIMENTOS");
            cboCategoria.Items.Add("LIMPIEZA");
            cboCategoria.Items.Add("MASCOTAS");
            cboCategoria.Items.Add("INFUSIONES");

            cboUnidad.Items.Add("Unidad");
            cboUnidad.Items.Add("Kg");
            cboUnidad.Items.Add("Saco");
            cboUnidad.Items.Add("Caja");
            cboUnidad.Items.Add("Jaba");
            cboUnidad.Items.Add("Paquete");

            MostrarCampos(false); // mostrar al hacer clic en nuevo/editar

            Utilitario.cargarLista(ruta, productos); // cargar del archivo

            // mostrar en la tabla
            foreach (string[] p in productos)
                dgvListaProductos.Rows.Add(p);
        }


        private void btnNuevo_Click(object sender, EventArgs e)
        {
            filaElegida = -1;

            MostrarCampos(true);

            txtCodigo.Clear();
            txtProducto.Clear();
            cboCategoria.SelectedIndex = -1;
            cboUnidad.SelectedIndex = -1;
            txtStock.Clear();
            txtPrecio.Clear();
            txtStockMinimo.Clear();

            txtCodigo.ReadOnly = false;
            txtCodigo.Focus();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            
            if (txtCodigo.Text == "" || txtProducto.Text == "" ||
                cboCategoria.Text == "" || cboUnidad.Text == "" ||
                txtStock.Text == "" || txtPrecio.Text == "" ||
                txtStockMinimo.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            
            int stock, stockMin;
            decimal precio;

            if (!int.TryParse(txtStock.Text, out stock)) //texto a número
            { MessageBox.Show("El stock debe ser un número entero."); return; }

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            { MessageBox.Show("El precio debe ser un número."); return; }

            if (!int.TryParse(txtStockMinimo.Text, out stockMin))
            { MessageBox.Show("El stock mínimo debe ser un número entero."); return; }

            if (filaElegida >= 0)
            {
                
                productos[filaElegida][1] = txtProducto.Text;
                productos[filaElegida][2] = cboCategoria.Text;
                productos[filaElegida][3] = cboUnidad.Text;
                productos[filaElegida][4] = txtStock.Text;
                productos[filaElegida][5] = txtPrecio.Text;
                productos[filaElegida][6] = txtStockMinimo.Text;

                Utilitario.guardarLista(ruta, productos);

                dgvListaProductos.Rows.Clear();
                foreach (string[] p in productos)
                    dgvListaProductos.Rows.Add(p);

                MessageBox.Show("Producto actualizado correctamente.");
                filaElegida = -1;
            }
            else
            {
                foreach (string[] p in productos) //nuevo producto
                {
                    if (p[0].ToUpper() == txtCodigo.Text.ToUpper())
                    {
                        MessageBox.Show("Ya existe un producto con ese código.");
                        return;
                    }
                }

                string[] nuevo = new string[7];
                nuevo[0] = txtCodigo.Text;
                nuevo[1] = txtProducto.Text;
                nuevo[2] = cboCategoria.Text;
                nuevo[3] = cboUnidad.Text;
                nuevo[4] = txtStock.Text;
                nuevo[5] = txtPrecio.Text;
                nuevo[6] = txtStockMinimo.Text;

                productos.Add(nuevo);

                using (StreamWriter sw = new StreamWriter(ruta, true)) //guardar permanentemente
                    sw.WriteLine(nuevo[0] + "|" + nuevo[1] + "|" + nuevo[2] + "|" +
                                 nuevo[3] + "|" + nuevo[4] + "|" + nuevo[5] + "|" + nuevo[6]);

                dgvListaProductos.Rows.Add(nuevo[0], nuevo[1], nuevo[2],
                                           nuevo[3], nuevo[4], nuevo[5], nuevo[6]);

                MessageBox.Show("Producto agregado correctamente.");
            }


            if (stock <= stockMin)
                MessageBox.Show(" El stock está por debajo del mínimo.", "Alerta");

            MostrarCampos(false);
            txtCodigo.Clear();
            txtProducto.Clear();
            cboCategoria.SelectedIndex = -1;
            cboUnidad.SelectedIndex = -1;
            txtStock.Clear();
            txtPrecio.Clear();
            txtStockMinimo.Clear();
            txtCodigo.ReadOnly = false;
        }


        private void dgvListaProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string codigo = dgvListaProductos.Rows[e.RowIndex].Cells[0].Value.ToString();

            for (int i = 0; i < productos.Count; i++)
            {
                if (productos[i][0] == codigo)
                {
                    filaElegida = i;
                    break;
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (filaElegida < 0)
            {
                MessageBox.Show("Primero haz clic en un producto de la tabla.");
                return;
            }

            MostrarCampos(true); //cargar datos

            string[] p = productos[filaElegida];
            txtCodigo.Text            = p[0];
            txtProducto.Text          = p[1];
            cboCategoria.SelectedItem = p[2];
            cboUnidad.SelectedItem    = p[3];
            txtStock.Text             = p[4];
            txtPrecio.Text            = p[5];
            txtStockMinimo.Text       = p[6];

            txtCodigo.ReadOnly = true;
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (filaElegida < 0)
            {
                MessageBox.Show("Primero haz clic en un producto de la tabla.");
                return;
            }

            string nombre = productos[filaElegida][1];

            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar '" + nombre + "'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                productos.RemoveAt(filaElegida);
                Utilitario.guardarLista(ruta, productos); //actualizar txt

                dgvListaProductos.Rows.Clear();
                foreach (string[] p in productos)
                    dgvListaProductos.Rows.Add(p);

                filaElegida = -1;
                MessageBox.Show("Producto eliminado correctamente.");
            }
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {

            string texto = txtBuscar.Text.ToLower();

            dgvListaProductos.Rows.Clear();

            foreach (string[] p in productos) 
            {
                if (texto == "" || p[0].ToLower().Contains(texto) || p[1].ToLower().Contains(texto))
                    dgvListaProductos.Rows.Add(p);
            }
        }


        private void btnAlertas_Click(object sender, EventArgs e)
        {
            dgvListaProductos.Rows.Clear();
            int cuantos = 0;

            foreach (string[] p in productos)
            {
                int stock = 0, stockMin = 0;
                int.TryParse(p[4], out stock);
                int.TryParse(p[6], out stockMin);

                if (stock <= stockMin)
                {
                    int fila = dgvListaProductos.Rows.Add(p);
                    dgvListaProductos.Rows[fila].DefaultCellStyle.BackColor = Color.Red;
                    dgvListaProductos.Rows[fila].DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                    cuantos++;
                }
            }

            if (cuantos == 0)
            {
                btnAlerta.BackColor = Color.SteelBlue;
                MessageBox.Show("Todos los productos tienen stock suficiente.");
            }
            else
            {
                btnAlerta.BackColor = Color.Red;
                MessageBox.Show("Hay " + cuantos + " producto(s) con stock bajo.");
            }
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            filaElegida = -1;
            MostrarCampos(false);
            txtCodigo.Clear();
            txtProducto.Clear();
            cboCategoria.SelectedIndex = -1;
            cboUnidad.SelectedIndex = -1;
            txtStock.Clear();
            txtPrecio.Clear();
            txtStockMinimo.Clear();
            txtCodigo.ReadOnly = false;
        }


        private void MostrarCampos(bool mostrar)
        {
            lblCodigo.Visible      = mostrar;
            lblProducto.Visible    = mostrar;
            lblCategoria.Visible   = mostrar;
            lblUnidad.Visible      = mostrar;
            lblStock.Visible       = mostrar;
            lblPrecio.Visible      = mostrar;
            lblStockMinimo.Visible = mostrar;
            txtCodigo.Visible      = mostrar;
            txtProducto.Visible    = mostrar;
            cboCategoria.Visible   = mostrar;
            cboUnidad.Visible      = mostrar;
            txtStock.Visible       = mostrar;
            txtPrecio.Visible      = mostrar;
            txtStockMinimo.Visible = mostrar;
            btnGuardar.Visible     = mostrar;
            btnCancelar.Visible    = mostrar;
        }

        

      
    }
    
    
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SYSVENTAS_LURDFER
{
    public partial class frmVentas : Form
    {
        List<string[]> productos = new List<string[]>();
        string rutaProductos = Application.StartupPath + "\\productos.txt";
        string rutaVentas = Application.StartupPath + "\\ventas.txt";

        public frmVentas()
        {
            InitializeComponent();

            dgvVentas.ColumnCount = 4;
            dgvVentas.Columns[0].Name = "PRODUCTO";
            dgvVentas.Columns[1].Name = "CANTIDAD";
            dgvVentas.Columns[2].Name = "PRECIO UNIT.";
            dgvVentas.Columns[3].Name = "SUBTOTAL";

            dgvVentas.Columns[0].Width = 250;
            dgvVentas.Columns[1].Width = 80;
            dgvVentas.Columns[2].Width = 100;
            dgvVentas.Columns[3].Width = 100;
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            Utilitario.cargarLista(rutaProductos, productos);

            foreach (string[] p in productos)
                cboProducto.Items.Add(p[0] + " - " + p[1]);

            CargarVentasDelDia();
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = cboProducto.SelectedIndex;
            if (i < 0) return;

            txtPrecio.Text = productos[i][5];
            lblStockdispo.Text = "Stock disponible: " + productos[i][4];
            lblSub.Text = "Subtotal: S/. 0.00";
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            int cantidad;
            decimal precio;

            if (int.TryParse(txtCantidad.Text, out cantidad) &&
                decimal.TryParse(txtPrecio.Text, out precio))
            {
                lblSub.Text = "Subtotal: S/. " + (cantidad * precio).ToString("0.00");
            }
            else
            {
                lblSub.Text = "Subtotal: S/. 0.00";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex < 0)
            { MessageBox.Show("Elige un producto."); return; }

            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            { MessageBox.Show("Ingresa una cantidad válida."); return; }

            int i = cboProducto.SelectedIndex;
            int stockActual;
            int.TryParse(productos[i][4], out stockActual);

            if (cantidad > stockActual)
            {
                MessageBox.Show("No hay suficiente stock. Stock disponible: " + stockActual);
                return;
            }

            decimal precio;
            decimal.TryParse(productos[i][5], out precio);
            decimal subtotal = precio * cantidad;

            dgvVentas.Rows.Add(
                productos[i][1],
                cantidad,
                precio.ToString("0.00"),
                subtotal.ToString("0.00")
            );

            // Descontar stock
            productos[i][4] = (stockActual - cantidad).ToString();
            Utilitario.guardarLista(rutaProductos, productos);

            // Actualizar labels
            lblStockdispo.Text = "Stock disponible: " + productos[i][4];
            lblSub.Text = "Subtotal: S/. 0.00";

            // Guardar venta en archivo
            using (StreamWriter sw = new StreamWriter(rutaVentas, true))
                sw.WriteLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "|" +
                             productos[i][1] + "|" + cantidad + "|" +
                             precio.ToString("0.00") + "|" + subtotal.ToString("0.00"));

            ActualizarTotal();

            // Limpiar campos
            cboProducto.SelectedIndex = -1;
            txtCantidad.Clear();
            txtPrecio.Clear();
            lblStockdispo.Text = "Stock disponible: -";
        }

       
        private void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            dgvVentas.Rows.Clear();
            lblTotal.Text = "TOTAL: S/. 0.00";
            lblSub.Text = "Subtotal: S/. 0.00";
            lblStockdispo.Text = "Stock disponible: -";
            cboProducto.SelectedIndex = -1;
            txtCantidad.Clear();
            txtPrecio.Clear();
        }

        
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            CargarVentasDelDia(); // desde el archivo
        }

        private void CargarVentasDelDia()
        {
            dgvVentas.Rows.Clear();

            if (!File.Exists(rutaVentas)) return;

            string hoy = DateTime.Now.ToString("dd/MM/yyyy");
            string[] lineas = File.ReadAllLines(rutaVentas);

            foreach (string linea in lineas)
            {
                if (linea == "") continue;
                string[] campos = linea.Split('|');

                if (campos.Length == 5 && campos[0].StartsWith(hoy))
                    dgvVentas.Rows.Add(campos[1], campos[2], campos[3], campos[4]);
            }

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow fila in dgvVentas.Rows)
            {
                decimal subtotal;
                if (decimal.TryParse(fila.Cells[3].Value?.ToString(), out subtotal))
                    total += subtotal;
            }

            lblTotal.Text = "TOTAL: S/. " + total.ToString("0.00");
        }

      
    }
}
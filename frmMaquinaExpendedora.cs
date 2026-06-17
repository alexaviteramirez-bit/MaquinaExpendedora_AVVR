using System;
using System.Windows.Forms;
using MaquinaExpendedora_AVVR.Negocio;

namespace MaquinaExpendedora_AVVR
{
    public partial class frmMaquinaExpendedora : Form
    {
        // Arreglo de productos
        private PRODUCTO[] productos;
        private string[] nombresProductos = { "Papas Fritas", "Refresco Cola", "Galletas", "Sándwich" };
        private double[] precios = { 15.50, 18.00, 12.00, 35.00 };
        private int[] stocksIniciales = { 10, 8, 5, 3 };

        public frmMaquinaExpendedora()
        {
            InitializeComponent();
        }

        private void frmMaquinaExpendedora_Load(object sender, EventArgs e)
        {
            // Inicializar productos
            productos = new PRODUCTO[4];
            for (int i = 0; i < 4; i++)
            {
                productos[i] = new PRODUCTO(nombresProductos[i], precios[i], stocksIniciales[i]);
            }

            // Seleccionar primer producto por defecto
            cmbProductos.SelectedIndex = 0;

            // Actualizar vitrina
            ActualizarVitrina();
            ActualizarStockSeleccionado();
        }

        private void ActualizarVitrina()
        {
            Label[] labelsVitrina = { lblProducto1, lblProducto2, lblProducto3, lblProducto4 };

            for (int i = 0; i < 4; i++)
            {
                string stockInfo = productos[i].ObtenerInventario() > 0
                    ? productos[i].ObtenerInventario() + " disponibles"
                    : "AGOTADO";

                labelsVitrina[i].Text = string.Format("{0} - ${1:F2} - Stock: {2}",
                    productos[i].ObtenerNombre(),
                    productos[i].ObtenerPrecio(),
                    stockInfo);

                // Cambiar color si está agotado
                if (productos[i].ObtenerInventario() == 0)
                {
                    labelsVitrina[i].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    labelsVitrina[i].ForeColor = System.Drawing.Color.Black;
                }
            }

            // Actualizar contador total
            int totalStock = 0;
            foreach (var p in productos)
                totalStock += p.ObtenerInventario();
            lblStockActual.Text = "Stock total: " + totalStock + " unidades";
        }

        private void ActualizarStockSeleccionado()
        {
            int index = cmbProductos.SelectedIndex;
            if (index >= 0 && index < productos.Length)
            {
                int stock = productos[index].ObtenerInventario();
                string nombre = productos[index].ObtenerNombre();
                lblInfoStock.Text = string.Format("{0}: {1} unidades disponibles",
                    nombre, stock);

                if (stock == 0)
                {
                    lblInfoStock.ForeColor = System.Drawing.Color.Red;
                    lblInfoStock.Text += " ⚠️ AGOTADO";
                }
                else
                {
                    lblInfoStock.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
        }

        private void cmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarStockSeleccionado();
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            int index = cmbProductos.SelectedIndex;
            int cantidad = (int)nudCantidad.Value;

            if (index < 0 || index >= productos.Length)
            {
                MessageBox.Show("Selecciona un producto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PRODUCTO producto = productos[index];

            // Validar stock antes de comprar
            if (cantidad > producto.ObtenerInventario())
            {
                MessageBox.Show(string.Format("No hay suficiente stock de {0}.\nDisponible: {1} unidades.",
                    producto.ObtenerNombre(),
                    producto.ObtenerInventario()),
                    "Sin stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Calcular total antes de comprar
            double total = producto.ObtenerPrecio() * cantidad;

            // Realizar la compra
            bool exito = producto.Comprar(cantidad);

            if (exito)
            {
                MessageBox.Show(string.Format("COMPRA EXITOSA!\n\nProducto: {0}\nCantidad: {1}\nTotal a pagar: ${2:F2}\n\n¡Gracias por tu compra!",
                    producto.ObtenerNombre(),
                    cantidad,
                    total),
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Actualizar vitrina
                ActualizarVitrina();
                ActualizarStockSeleccionado();

                // Resetear cantidad a 1
                nudCantidad.Value = 1;
            }
            else
            {
                MessageBox.Show("Ocurrió un error al procesar la compra.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAbastecer_Click(object sender, EventArgs e)
        {
            int index = cmbProductos.SelectedIndex;
            int cantidad = (int)nudCantidad.Value;

            if (index < 0 || index >= productos.Length)
            {
                MessageBox.Show("Selecciona un producto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PRODUCTO producto = productos[index];

            // Guardar stock anterior para mostrar
            int stockAnterior = producto.ObtenerInventario();

            // Abastecer
            producto.Abastecer(cantidad);

            int stockNuevo = producto.ObtenerInventario();

            MessageBox.Show(string.Format("ABASTECIMIENTO EXITOSO!\n\nProducto: {0}\nCantidad agregada: {1}\nStock anterior: {2}\nStock actual: {3}",
                producto.ObtenerNombre(),
                cantidad,
                stockAnterior,
                stockNuevo),
                "Abastecimiento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Actualizar vitrina
            ActualizarVitrina();
            ActualizarStockSeleccionado();

            // Resetear cantidad a 1
            nudCantidad.Value = 1;
        }

        private void grpCompra_Enter(object sender, EventArgs e)
        {

        }

        private void lblStockActual_Click(object sender, EventArgs e)
        {

        }

        private void grpVitrina_Enter(object sender, EventArgs e)
        {

        }
    }
}
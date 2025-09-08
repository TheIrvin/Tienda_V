using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionRestauranteApp
{
    public partial class carritoForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private decimal total = 0;
        private decimal totalIVA = 0;
        private decimal totalDescuento = 0;

        public carritoForm()
        {
            InitializeComponent();
        }

        private void carritoForm_Load(object sender, EventArgs e)
        {
            timer.Interval = 1000;
            timer.Tick += new EventHandler(timer_Tick);
            timer.Start();
            CargarCarrito();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            lblMostarFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            int cantidadTotalProductos = CalcularCantidadTotalProductos();
            decimal totalPagar = CalcularTotales();
            List<Tuple<int, int>> productosConCantidad = new List<Tuple<int, int>>();

            foreach (DataGridViewRow row in dgvDetallePedido.Rows)
            {
                int idProducto = Convert.ToInt32(row.Cells["ID_Producto"].Value);
                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                productosConCantidad.Add(new Tuple<int, int>(idProducto, cantidad));
            }

            compraForm compra = new compraForm(productosConCantidad, cantidadTotalProductos, total, totalIVA, totalDescuento, totalPagar);
            compra.ShowDialog();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetallePedido.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione al menos un producto para eliminar.");
                }
                else
                {
                    var dialogResult = MessageBox.Show("¿Está seguro de que desea eliminar el producto del carrito?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        foreach (DataGridViewRow row in dgvDetallePedido.SelectedRows)
                        {
                            int idProducto = Convert.ToInt32(row.Cells["ID_Producto"].Value);
                            string deleteQuery = "DELETE FROM Carrito WHERE ID_Producto = @idProducto";
                            SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@idProducto", idProducto) };

                            conexion.EjecutarComando(deleteQuery, parametros);
                            dgvDetallePedido.Rows.Remove(row);
                        }

                        CalcularTotales();

                        if (dgvDetallePedido.Rows.Count > 0)
                        {
                            dgvDetallePedido.Rows[0].Selected = true;
                            int idPrimerProducto = Convert.ToInt32(dgvDetallePedido.Rows[0].Cells["ID_Producto"].Value);
                            ObtenerInfoProductoSeleccionado(idPrimerProducto);
                        }
                        else
                        {
                            RestablecerInfoProductoSeleccionado();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetallePedido.Rows.Count == 0)
                {
                    MessageBox.Show("No hay productos en el carrito para vaciar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var dialogResult = MessageBox.Show("¿Está seguro de que desea vaciar todo el carrito?", "Confirmar vaciado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        VaciarCarrito();
                        CalcularTotales();
                        MessageBox.Show("Carrito vacío correctamente.");
                    }

                    RestablecerInfoProductoSeleccionado();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al vaciar el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void CargarCarrito()
        {
            try
            {
                string consulta = "SELECT ID_Producto, Descripcion, Cantidad, Precio, Subtotal FROM Carrito";
                DataTable dtCarrito = conexion.ObtenerDatos(consulta);

                dgvDetallePedido.DataSource = dtCarrito;

                CalcularTotales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VaciarCarrito()
        {
            try
            {
                string deleteQuery = "DELETE FROM Carrito";
                conexion.EjecutarComando(deleteQuery);

                ActualizarCarritoEnPantalla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al vaciar el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarCarritoEnPantalla()
        {
            try
            {
                string selectQuery = "SELECT * FROM Carrito";
                DataTable carritoData = conexion.ObtenerDatos(selectQuery);

                dgvDetallePedido.DataSource = carritoData;
                dgvDetallePedido.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalcularTotales()
        {
            total = 0;
            totalIVA = 0;
            totalDescuento = 0;

            foreach (DataGridViewRow row in dgvDetallePedido.Rows)
            {
                int idProducto = Convert.ToInt32(row.Cells["ID_Producto"].Value);
                decimal subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                string query = "SELECT IVA, Descuento FROM Productos WHERE ID_Producto = @idProducto";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@idProducto", idProducto) };
                DataTable dtProducto = conexion.ObtenerDatos(query, parametros);

                if (dtProducto.Rows.Count > 0)
                {
                    DataRow producto = dtProducto.Rows[0];

                    decimal iva = Convert.ToDecimal(producto["IVA"]);
                    decimal descuento = producto["Descuento"] == DBNull.Value ? 0 : Convert.ToDecimal(producto["Descuento"]);

                    decimal ivaCalculado = subtotal * (iva / 100);
                    decimal descuentoCalculado = subtotal * (descuento / 100);

                    ivaCalculado = Math.Round(ivaCalculado, 2, MidpointRounding.AwayFromZero);
                    descuentoCalculado = Math.Round(descuentoCalculado, 2, MidpointRounding.AwayFromZero);

                    totalIVA += ivaCalculado;
                    totalDescuento += descuentoCalculado;
                    total += subtotal;
                }
            }
            totalIVA = Math.Round(totalIVA, 2, MidpointRounding.AwayFromZero);
            totalDescuento = Math.Round(totalDescuento, 2, MidpointRounding.AwayFromZero);
            total = Math.Round(total, 2, MidpointRounding.AwayFromZero);

            lblMostrarTotal.Text = total.ToString("C2");
            lblMostrarIVA.Text = totalIVA.ToString("C2");
            lblMostrarDescuento.Text = totalDescuento.ToString("C2");

            decimal totalPagar = Math.Round(total + totalIVA - totalDescuento, 2, MidpointRounding.AwayFromZero);
            lblMostrarTotalPagar.Text = totalPagar.ToString("C2");

            return totalPagar;
        }

        private int CalcularCantidadTotalProductos()
        {
            int cantidadTotal = 0;
            foreach (DataGridViewRow row in dgvDetallePedido.Rows)
            {
                cantidadTotal += Convert.ToInt32(row.Cells["Cantidad"].Value);
            }
            return cantidadTotal;
        }

        private void dgvDetallePedido_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDetallePedido.SelectedRows.Count > 0)
            {
                int idProducto = Convert.ToInt32(dgvDetallePedido.SelectedRows[0].Cells["ID_Producto"].Value);
                ObtenerInfoProductoSeleccionado(idProducto);
            }
            else
            {
                RestablecerInfoProductoSeleccionado();
            }
        }

        private void ObtenerInfoProductoSeleccionado(int idProducto)
        {
            if (dgvDetallePedido.SelectedRows.Count > 0)
            {
                int cantidad = Convert.ToInt32(dgvDetallePedido.SelectedRows[0].Cells["Cantidad"].Value);
                decimal precio = Convert.ToDecimal(dgvDetallePedido.SelectedRows[0].Cells["Precio"].Value);

                string consulta = "SELECT IVA, Descuento FROM Productos WHERE ID_Producto = @idProducto";
                SqlParameter[] parametros = { new SqlParameter("@idProducto", idProducto) };

                DataTable dtProducto = conexion.ObtenerDatos(consulta, parametros);

                if (dtProducto.Rows.Count > 0)
                {
                    decimal ivaPorcentaje = Convert.ToDecimal(dtProducto.Rows[0]["IVA"]);
                    decimal descuentoPorcentaje = dtProducto.Rows[0]["Descuento"] == DBNull.Value ? 0 : Convert.ToDecimal(dtProducto.Rows[0]["Descuento"]);

                    decimal ivaCalculado = (ivaPorcentaje / 100) * precio * cantidad;
                    decimal descuentoCalculado = (descuentoPorcentaje / 100) * precio * cantidad;

                    ivaCalculado = Math.Round(ivaCalculado, 2, MidpointRounding.AwayFromZero);
                    descuentoCalculado = Math.Round(descuentoCalculado, 2, MidpointRounding.AwayFromZero);

                    lblMostrarIVA.Text = ivaCalculado.ToString("C2");
                    lblMostrarDescuento.Text = descuentoCalculado.ToString("C2");
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.");
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un producto.");
            }
        }

        private void RestablecerInfoProductoSeleccionado()
        {
            lblMostrarIVA.Text = "0,00";
            lblMostrarDescuento.Text = "0,00";
        }
    }
}

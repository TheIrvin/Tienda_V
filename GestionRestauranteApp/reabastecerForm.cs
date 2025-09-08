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
    public partial class reabastecerForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private seleccionForm formSeleccionActual = null;

        private List<Tuple<int, decimal>> productosSeleccionados = new List<Tuple<int, decimal>>();
        private List<Tuple<int, int>> CantidadProductoSeleccionado = new List<Tuple<int, int>>();

        public reabastecerForm()
        {
            InitializeComponent();
        }

        private void reabastecerForm_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            CargarDatosReabastecer();
        }

        public int idProductoSeleccionado;
        public void AgregarProducto(int idProducto)
        {
            decimal totalProducto = ActualizarTotal();
            var productoExistente = productosSeleccionados.FirstOrDefault(p => p.Item1 == idProducto);

            if (productoExistente != null)
            {
                productosSeleccionados.Remove(productoExistente);
            }

            productosSeleccionados.Add(new Tuple<int, decimal>(idProducto, totalProducto));

            ActualizarTotalAcumulado();
            ActualizarCantidadTotalAcumulada();
        }

        private void ActualizarTotalAcumulado()
        {
            decimal totalAcumulado = 0;

            foreach (var producto in productosSeleccionados)
            {
                totalAcumulado += producto.Item2;
            }

            txtTotalAcumulado.Text = totalAcumulado.ToString("F2");
        }
        public void ActualizarDataGridView()
        {
            dgvMostarPoductos.Columns.Clear();
            dgvMostarPoductos.Columns.Add("ID", "ID");
            dgvMostarPoductos.Columns.Add("Nombre", "Nombre");
            dgvMostarPoductos.Columns.Add("Cantidad", "Cantidad");
            dgvMostarPoductos.Columns.Add("Total", "Total");
            dgvMostarPoductos.Rows.Clear();

            foreach (var producto in productosSeleccionados)
            {
                int idProducto = producto.Item1;
                decimal totalProducto = producto.Item2;
                int cantidadProducto = CantidadProductoSeleccionado.FirstOrDefault(p => p.Item1 == idProducto)?.Item2 ?? 0;
                string nombreProducto = ObtenerNombreProducto(idProducto); 

                dgvMostarPoductos.Rows.Add(idProducto, nombreProducto, cantidadProducto, totalProducto);
            }
        }
        private string ObtenerNombreProducto(int idProducto)
        {
            string nombreProducto = "";
            try
            {
                string consulta = "SELECT Nombre FROM Otros WHERE ID_Otro = " + idProducto;
                DataTable dt = conexion.ObtenerDatos(consulta);

                if (dt.Rows.Count > 0)
                {
                    nombreProducto = dt.Rows[0]["Nombre"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el nombre del producto: " + ex.Message);
            }
            return nombreProducto;
        }

        private void ActualizarCantidadTotalAcumulada()
        {
            int cantidadAcumulada = 0;

            foreach (var producto in CantidadProductoSeleccionado)
            {
                cantidadAcumulada += producto.Item2;
            }

            txtCantidadAcumulada.Text = cantidadAcumulada.ToString();
        }

        private void CargarProveedores()
        {
            try
            {
                string consulta = "SELECT ID_Proveedor, Compania FROM Proveedores WHERE Estado = 'Activo'";
                DataTable dt = conexion.ObtenerDatos(consulta);
                txtCompaniaProveedor.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los proveedores: " + ex.Message);
            }
        }

        private void CargarDatosReabastecer()
        {
            txtIDProveedor.Text = "";
            txtDescripcion.Text = "";
            nudPrecio.Value = 0;
            nudCantidad.Value = 0;
            txtTotal.Text = "0,00";
            txtCompaniaProveedor.Text = "";
            txtTotalAcumulado.Text = "0,00";
            txtProducto.Text = "";
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    string descripcion = txtDescripcion.Text;
                    int cantidadAcumulada = Convert.ToInt32(txtCantidadAcumulada.Text); 
                    decimal totalAcumulado = Convert.ToDecimal(txtTotalAcumulado.Text);
                    int idProveedor = Convert.ToInt32(txtIDProveedor.Text);

                    InsertarReabastecimiento(descripcion, cantidadAcumulada, totalAcumulado, idProveedor);

                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el reabastecimiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtIDProveedor.Text))
            {
                MessageBox.Show("Debe seleccionar un proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("El campo de descripción no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtCantidadAcumulada.Text) || !int.TryParse(txtCantidadAcumulada.Text, out int cantidadAcumulada) || cantidadAcumulada <= 0)
            {
                MessageBox.Show("La cantidad acumulada debe ser un número mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtTotalAcumulado.Text) || !decimal.TryParse(txtTotalAcumulado.Text, out decimal totalAcumulado) || totalAcumulado <= 0)
            {
                MessageBox.Show("El total acumulado debe ser un número mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void InsertarReabastecimiento(string descripcion, int cantidadAcumulada, decimal totalAcumulado, int idProveedor)
        {
            string consulta = "INSERT INTO Reabastecer (Descripcion, Cantidad, Total, ID_Proveedor) " +
                              "VALUES (@Descripcion, @Cantidad, @Total, @ID_Proveedor)";

            SqlParameter[] parametros = {
                new SqlParameter("@Descripcion", descripcion),
                new SqlParameter("@Cantidad", cantidadAcumulada),
                new SqlParameter("@Total", totalAcumulado),
                new SqlParameter("@ID_Proveedor", idProveedor)
            };

            if (conexion.EjecutarComando(consulta, parametros))
            {
                // Actualizar el stock de cada producto comprado
                foreach (var producto in productosSeleccionados)
                {
                    int idProducto = producto.Item1;
                    int cantidad = CantidadProductoSeleccionado.FirstOrDefault(p => p.Item1 == idProducto)?.Item2 ?? 0;

                    string updateStock = "UPDATE Productos SET Stock = Stock + @Cantidad WHERE ID_Producto = @ID_Producto";
                    SqlParameter[] parametrosStock = {
                        new SqlParameter("@Cantidad", cantidad),
                        new SqlParameter("@ID_Producto", idProducto)
                    };
                    conexion.EjecutarComando(updateStock, parametrosStock);
                }

                MessageBox.Show("Reabastecimiento guardado correctamente y stock actualizado.");
            }
            else
            {
                MessageBox.Show("Error al guardar el reabastecimiento.");
            }
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nudPrecio_ValueChanged(object sender, EventArgs e)
        {
            ActualizarTotal();
            AgregarProducto(idProductoSeleccionado);
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            ActualizarTotal();

            var productoExistente = CantidadProductoSeleccionado.FirstOrDefault(p => p.Item1 == idProductoSeleccionado);

            if (productoExistente != null)
            {
                CantidadProductoSeleccionado.Remove(productoExistente);
                CantidadProductoSeleccionado.Add(new Tuple<int, int>(idProductoSeleccionado, (int)nudCantidad.Value)); // Agregar el nuevo valor
            }
            else
            {
                CantidadProductoSeleccionado.Add(new Tuple<int, int>(idProductoSeleccionado, (int)nudCantidad.Value));
            }

            AgregarProducto(idProductoSeleccionado);

            ActualizarDataGridView();
        }

        private decimal ActualizarTotal()
        {
            decimal totalPagar = nudPrecio.Value;
            int cantidad = (int)nudCantidad.Value;
            decimal total = totalPagar * cantidad;
            txtTotal.Text = total.ToString("F2");
            return total;
        }

        private void nudPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.')
            {
                e.Handled = true;
                SendKeys.Send(",");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvMostarProvee_ProductosSeleccionar.Columns.Clear();
            dgvMostarProvee_ProductosSeleccionar.Rows.Clear();

            dgvMostarProvee_ProductosSeleccionar.Columns.Add("ID_Proveedor", "ID Proveedor");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("Compania", "Compañía");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("Estado", "Estado");

            string consulta = "SELECT ID_Proveedor, Compania, Estado FROM Proveedores WHERE Estado = 'Activo'";
            DataTable dt = conexion.ObtenerDatos(consulta);

            foreach (DataRow row in dt.Rows)
            {
                dgvMostarProvee_ProductosSeleccionar.Rows.Add(
                    row["ID_Proveedor"],
                    row["Compania"],
                    row["Estado"]
                );
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            dgvMostarProvee_ProductosSeleccionar.Columns.Clear();
            dgvMostarProvee_ProductosSeleccionar.Rows.Clear();

            dgvMostarProvee_ProductosSeleccionar.Columns.Add("ID_Producto", "ID Producto");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("Nombre", "Nombre");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("Precio", "Precio");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("IVA", "IVA");
            dgvMostarProvee_ProductosSeleccionar.Columns.Add("Total_Pagar", "Total Pagar");

            string consulta = @"
                SELECT 
                    p.ID_Producto,
                    p.NombreProducto AS Nombre,
                    p.Precio,
                    p.IVA,
                    (p.Precio + (p.Precio * p.IVA) / 100.0) AS Total_Pagar
                FROM Productos p
                LEFT JOIN Otros o ON p.ID_Producto = o.ID_Producto
                WHERE p.Estado = 'Activo'
            ";
            DataTable dt = conexion.ObtenerDatos(consulta);

            foreach (DataRow row in dt.Rows)
            {
                dgvMostarProvee_ProductosSeleccionar.Rows.Add(
                    row["ID_Producto"],
                    row["Nombre"],
                    row["Precio"],
                    row["IVA"],
                    row["Total_Pagar"]
                );
            }
        }

        private void dgvMostarProvee_ProductosSeleccionar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvMostarProvee_ProductosSeleccionar.Rows[e.RowIndex];

                // Si está mostrando proveedores
                if (dgvMostarProvee_ProductosSeleccionar.Columns.Contains("ID_Proveedor"))
                {
                    txtIDProveedor.Text = row.Cells["ID_Proveedor"].Value?.ToString();
                    txtCompaniaProveedor.Text = row.Cells["Compania"].Value?.ToString();
                }
                // Si está mostrando productos
                else if (dgvMostarProvee_ProductosSeleccionar.Columns.Contains("ID_Producto"))
                {
                    txtProducto.Text = row.Cells["Nombre"].Value?.ToString();

                    int idProducto = Convert.ToInt32(row.Cells["ID_Producto"].Value);
                    nudCantidadProductoAgregados.Value = idProducto;

                    decimal totalPagar = 0;
                    decimal.TryParse(row.Cells["Total_Pagar"].Value?.ToString(), out totalPagar);
                    nudPrecio.Value = totalPagar;

                    idProductoSeleccionado = idProducto;
                    nudCantidad.Value = 1; // Valor inicial

                    // Agregar producto y actualizar el DataGridView de productos seleccionados
                    AgregarProducto(idProductoSeleccionado);
                    ActualizarDataGridView();

                    MessageBox.Show("Producto agregado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public void ActualizarCantidadProducto(int idOtro)
        {
            var productoExistente = CantidadProductoSeleccionado.FirstOrDefault(p => p.Item1 == idOtro);

            if (productoExistente != null)
            {
                nudCantidad.Value = productoExistente.Item2;
            }
            else
            {
                nudCantidad.Value = 0;
            }
        }

        private void pnlArriba_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

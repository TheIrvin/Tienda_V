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
    public partial class gestionForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private string tipoGestion;

        public gestionForm()
        {
            InitializeComponent();
        }

        public gestionForm(string tipoGestion)
        {
            InitializeComponent();
            this.tipoGestion = tipoGestion;
        }

        private void gestionForm_Load(object sender, EventArgs e)
        {
            if (tipoGestion != "Producto")
            {
                tsbDescuento.Visible = false;
                tsbReabastecer.Visible = false;
                toolStripSeparator5.Visible = false;
                toolStripSeparator6.Visible = false;
            }

            if (tipoGestion != "Cliente")
            {
                toolStripSeparator10.Visible = false;
            }

            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                string consulta = "";

                if (tipoGestion == "Producto")
                {
                    consulta = "SELECT ID_Producto, Descripcion, Precio, Categoria, IVA, Descuento, Fecha_Alta, Fecha_Modificacion FROM Productos WHERE Estado = 'Activo'";
                }
                else if (tipoGestion == "Cliente")
                {
                    consulta = "SELECT ID_Cliente, Codigo_Cliente, Nombre, Apellido, Cedula, Telefono, Correo, Pais, Direccion, Fecha_Registro_Cliente, Fecha_Modificacion_Cliente FROM Clientes WHERE Estado = 'Activo'";
                }
                else if (tipoGestion == "Proveedor")
                {
                    consulta = "SELECT ID_Proveedor, Compania, Nombre, PersonaContacto, Telefono, Pais, Direccion, Fecha_Registro_Proveedor, Fecha_Modificacion_Proveedor FROM Proveedores WHERE Estado = 'Activo'";
                }
                else if (tipoGestion == "Empleado")
                {
                    consulta = "SELECT ID_Empleado, Nombre, Apellido, Usuario, Contrasena, Fecha_Registro, Fecha_Modificacion FROM Empleados WHERE Estado = 'Activo'";
                }

                DataTable dt = conexion.ObtenerDatos(consulta);
                dgvGestion.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbNuevo_Click(object sender, EventArgs e)
        {
            if (tipoGestion == "Producto")
            {
                productoForm producto = new productoForm();
                producto.Modo = "Nuevo";
                producto.ShowDialog();

                CargarDatos();

                if (dgvGestion.Rows.Count > 0)
                {
                    SeleccionarFila();
                }
            }
            else if (tipoGestion == "Cliente")
            {
                clienteForm cliente = new clienteForm();
                cliente.Modo = "Nuevo";
                cliente.ShowDialog();

                CargarDatos();

                if (dgvGestion.Rows.Count > 0)
                {
                    SeleccionarFila();
                }
            }
            else if (tipoGestion == "Proveedor")
            {
                proveedorForm proveedor = new proveedorForm();
                proveedor.Modo = "Nuevo";
                proveedor.ShowDialog();

                CargarDatos();

                if (dgvGestion.Rows.Count > 0)
                {
                    SeleccionarFila();
                }
            }
        }

        private void tsbModificar_Click(object sender, EventArgs e)
        {
            if (tipoGestion == "Cliente")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un cliente para modificar.");
                    return;
                }

                string idCliente = dgvGestion.SelectedRows[0].Cells["ID_Cliente"].Value.ToString();

                clienteForm cliente = new clienteForm();
                cliente.Modo = "Modificar";
                cliente.ID_Cliente = idCliente;
                cliente.ShowDialog();

                CargarDatos();

                if (idCliente != "")
                {
                    SeleccionarFilaPorId("ID_Cliente", idCliente);
                }
            }
            else if (tipoGestion == "Proveedor")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un proveedor para modificar.");
                    return;
                }

                int idProveedor = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Proveedor"].Value);

                proveedorForm proveedor = new proveedorForm();
                proveedor.Modo = "Modificar";
                proveedor.ID_Proveedor = idProveedor;

                proveedor.ShowDialog();

                CargarDatos();

                if (idProveedor > 0)
                {
                    SeleccionarFilaPorId("ID_Proveedor", idProveedor);
                }
            }
            else if (tipoGestion == "Cliente")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un Cliente para modificar.");
                    return;
                }

                int idEmpleado = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Empleado"].Value);


                CargarDatos();
                if (idEmpleado > 0)
                {
                    SeleccionarFilaPorId("ID_Empleado", idEmpleado);
                }
            }
        }

        private void tsbEliminar_Click(object sender, EventArgs e)
        {
            if (tipoGestion == "Producto")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un producto para eliminar.");
                    return;
                }

                int idProducto = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Producto"].Value);

                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string consulta = "UPDATE Productos SET Estado = 'Inactivo' WHERE ID_Producto = @ID_Producto";
                    SqlParameter[] parametros = { new SqlParameter("@ID_Producto", idProducto) };

                    if (conexion.EjecutarComando(consulta, parametros))
                    {
                        MessageBox.Show("Producto eliminado correctamente.");
                        CargarDatos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el producto.");
                    }
                }
            }
            else if (tipoGestion == "Cliente")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un cliente para eliminar.");
                    return;
                }

                string idCliente = dgvGestion.SelectedRows[0].Cells["ID_Cliente"].Value.ToString();

                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string consulta = "UPDATE Clientes SET Estado = 'Inactivo' WHERE ID_Cliente = @ID_Cliente";
                    SqlParameter[] parametros = { new SqlParameter("@ID_Cliente", idCliente) };

                    if (conexion.EjecutarComando(consulta, parametros))
                    {
                        MessageBox.Show("Cliente eliminado correctamente.");
                        CargarDatos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el cliente.");
                    }
                }
            }
            else if (tipoGestion == "Proveedor")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un proveedor para eliminar.");
                    return;
                }

                int idProveedor = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Proveedor"].Value);

                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este proveedor?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string consulta = "UPDATE Proveedores SET Estado = 'Inactivo' WHERE ID_Proveedor = @ID_Proveedor";
                    SqlParameter[] parametros = { new SqlParameter("@ID_Proveedor", idProveedor) };
                    if (conexion.EjecutarComando(consulta, parametros))
                    {
                        MessageBox.Show("Proveedor eliminado correctamente.");
                        CargarDatos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el proveedor.");
                    }
                }
            }
            else if (tipoGestion == "Cliente")
            {
                if (dgvGestion.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona un empleado para eliminar.");
                    return;
                }

                int idEmpleado = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Empleado"].Value);

                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este empleado?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string consulta = "UPDATE Empleados SET Estado = 'Inactivo' WHERE ID_Empleado = @ID_Empleado";
                    SqlParameter[] parametros = { new SqlParameter("@ID_Empleado", idEmpleado) };
                    if (conexion.EjecutarComando(consulta, parametros))
                    {
                        MessageBox.Show("Empleado eliminado correctamente.");
                        CargarDatos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el empleado.");
                    }
                }
            }
        }

        private void tsbFiltro_Click(object sender, EventArgs e)
        {
            string filtro = tstFiltro.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                MessageBox.Show("Escribe Algo Para Tratar de Buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                FiltrarDatos(filtro);
            }
        }

        private void tstFiltro_TextChanged(object sender, EventArgs e)
        {
            string filtro = tstFiltro.Text.Trim();

            if (filtro.Length == 0)
            {
                CargarDatos();
            }
            else if (filtro.Length >= 4)
            {
                FiltrarDatos(filtro);
            }
        }

        private void FiltrarDatos(string filtro)
        {
            try
            {
                string consulta = "";

                if (tipoGestion == "Producto")
                {
                    consulta = "SELECT * FROM Productos " +
                               "WHERE LTRIM(RTRIM(CONVERT(VARCHAR, ID_Producto))) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Descripcion)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Categoria)) LIKE @Filtro";
                }
                else if (tipoGestion == "Cliente")
                {
                    consulta = "SELECT * FROM Clientes " +
                               "WHERE LTRIM(RTRIM(ID_Cliente)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Nombre)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Apellido)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Telefono)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Correo)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Pais)) LIKE @Filtro";
                }
                else if (tipoGestion == "Proveedor")
                {
                    consulta = "SELECT * FROM Proveedores " +
                               "WHERE LTRIM(RTRIM(CONVERT(VARCHAR, ID_Proveedor))) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Compania)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Nombre)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Contacto)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Telefono)) LIKE @Filtro " +
                               "OR LTRIM(RTRIM(Pais)) LIKE @Filtro ";
                }

                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@Filtro", "%" + filtro + "%") };

                DataTable dt = conexion.ObtenerDatos(consulta, parametros);
                dgvGestion.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbVolver_Click(object sender, EventArgs e)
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

        private void tsbDescuento_Click(object sender, EventArgs e)
        {
            if (dgvGestion.SelectedRows.Count != 0)
            {
                int idProducto = Convert.ToInt32(dgvGestion.SelectedRows[0].Cells["ID_Producto"].Value);

                descuentoForm descuento = new descuentoForm();
                descuento.ID_Producto = idProducto;
                descuento.ShowDialog();

                CargarDatos();

                if (idProducto > 0)
                {
                    SeleccionarFilaPorId("ID_Producto", idProducto);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un producto para añadir descuento.");
            }
        }

        private void tsbReabastecer_Click(object sender, EventArgs e)
        {
            reabastecerForm reabastecer = new reabastecerForm();
            reabastecer.ShowDialog();
        }

        private void SeleccionarFila()
        {
            dgvGestion.ClearSelection();
            dgvGestion.Rows[dgvGestion.Rows.Count - 1].Selected = true;
            dgvGestion.CurrentCell = dgvGestion.Rows[dgvGestion.Rows.Count - 1].Cells[0];
        }

        private void SeleccionarFilaPorId(string columnaId, object valorId)
        {
            foreach (DataGridViewRow row in dgvGestion.Rows)
            {
                if (valorId is int && Convert.ToInt32(row.Cells[columnaId].Value) == (int)valorId)
                {
                    dgvGestion.ClearSelection();
                    dgvGestion.Rows[row.Index].Selected = true;
                    dgvGestion.CurrentCell = row.Cells[0];
                    break;
                }
                else if (valorId is string && Convert.ToString(row.Cells[columnaId].Value) == (string)valorId)
                {
                    dgvGestion.ClearSelection();
                    dgvGestion.Rows[row.Index].Selected = true;
                    dgvGestion.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }
    }
}

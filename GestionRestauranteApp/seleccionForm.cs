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
    public partial class seleccionForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private reabastecerForm formReabstecerActual;
        private compraForm formCompraActual;
        public string Modo { get; set; }
        public int ID_Seleccionar { get; private set; }
        public string Celda_Seleccionar { get; private set; }
        private List<int> productosSeleccionados = new List<int>();

        public seleccionForm()
        {
            InitializeComponent();
        }

        public seleccionForm(reabastecerForm formReabastecerActual)
        {
            InitializeComponent();
            this.formReabstecerActual = formReabastecerActual;
        }

        public seleccionForm(compraForm formCompraActual)
        {
            InitializeComponent();
            this.formCompraActual = formCompraActual;
        }

        private void seleccionForm_Load(object sender, EventArgs e)
        {
            tslSeleccion.Text = "Filtro:";
            if (Modo == "Clientes")
            {
                tslTipo.Text = "Cliente:";
            }
            else if (Modo == "Proveedores")
            {
                tslTipo.Text = "Nombre:";
            }
            else if (Modo == "Productos")
            {
                tslTipo.Text = "Producto:";
            }
            else if (Modo == "ProductosInventario")
            {
                tslTipo.Text = "Producto:";
            }
            CargarDatos();
        }

        private void dgvMostrarInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string nombre = "";
            string apellido = "";
            string cedula = "";

            if (Modo == "Clientes")
            {
                if (e.RowIndex >= 0)
                {
                    ID_Seleccionar = Convert.ToInt32(dgvMostrarInfo.Rows[e.RowIndex].Cells["ID_Cliente"].Value);
                    nombre = dgvMostrarInfo.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                    apellido = dgvMostrarInfo.Rows[e.RowIndex].Cells["Apellido"].Value.ToString();
                    cedula = dgvMostrarInfo.Rows[e.RowIndex].Cells["Cedula"].Value.ToString();

                    tstCliente.Text = $"{nombre} {apellido}";
                    formCompraActual.txtNombre.Text = $"{nombre} {apellido}";
                    formCompraActual.txtCedula.Text = cedula;
                }
            }
            else if (Modo == "Proveedores")
            {
                if (e.RowIndex >= 0)
                {
                    ID_Seleccionar = Convert.ToInt32(dgvMostrarInfo.Rows[e.RowIndex].Cells["ID_Proveedor"].Value);
                    Celda_Seleccionar = dgvMostrarInfo.Rows[e.RowIndex].Cells["Compania"].Value.ToString();
                    nombre = dgvMostrarInfo.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();

                    tstCliente.Text = $"{nombre}";
                    formReabstecerActual.txtIDProveedor.Text = dgvMostrarInfo.Rows[e.RowIndex].Cells["ID_Proveedor"].Value.ToString();
                    formReabstecerActual.txtCompaniaProveedor.Text = dgvMostrarInfo.Rows[e.RowIndex].Cells["Compania"].Value.ToString();
                }
            }
            else if (Modo == "Productos")
            {
                if (e.RowIndex >= 0)
                {
                    int idProductoSeleccionado = Convert.ToInt32(dgvMostrarInfo.Rows[e.RowIndex].Cells["ID_Otro"].Value);
                    string nombreProducto = dgvMostrarInfo.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();

                    if (productosSeleccionados.Contains(idProductoSeleccionado))
                    {
                        MessageBox.Show("Este producto ya ha sido agregado previamente.", "Producto Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        formReabstecerActual.idProductoSeleccionado = idProductoSeleccionado;

                        nombre = dgvMostrarInfo.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                        tstCliente.Text = $"{nombre}";
                        formReabstecerActual.txtProducto.Text = $"{nombre}";
                        formReabstecerActual.nudPrecio.Value = Convert.ToDecimal(dgvMostrarInfo.Rows[e.RowIndex].Cells["Total_Pagar"].Value);
                        formReabstecerActual.ActualizarCantidadProducto(idProductoSeleccionado);
                    }
                    else
                    {
                        DialogResult dialogResult = MessageBox.Show("¿Deseas agregar este producto?", "Confirmar Producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (dialogResult == DialogResult.Yes)
                        {
                            formReabstecerActual.idProductoSeleccionado = idProductoSeleccionado;

                            productosSeleccionados.Add(idProductoSeleccionado);
                            nombre = dgvMostrarInfo.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                            tstCliente.Text = $"{nombre}";
                            formReabstecerActual.txtProducto.Text = $"{nombre}";
                            formReabstecerActual.nudPrecio.Value = Convert.ToDecimal(dgvMostrarInfo.Rows[e.RowIndex].Cells["Total_Pagar"].Value);
                            formReabstecerActual.nudCantidad.Value = 0;
                            formReabstecerActual.nudCantidadProductoAgregados.Value += 1;
                        }
                    }

                    formReabstecerActual.ActualizarDataGridView();
                }
            }
        }

        private void tsbFiltro_Click(object sender, EventArgs e)
        {
            string filtro = tstFiltro.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                MessageBox.Show("Debes escribir al menos un carácter para realizar la búsqueda.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void CargarDatos()
        {
            try
            {
                DataTable dt;
                string consulta = "";

                if (Modo == "Clientes")
                {
                    consulta = "SELECT ID_Cliente, Nombre, Apellido, Cedula FROM Clientes WHERE Estado = 'Activo'";
                }
                else if (Modo == "Proveedores")
                {
                    consulta = "SELECT ID_Proveedor, Compania, Nombre, Contacto FROM Proveedores WHERE Estado = 'Activo'";
                }
                else if (Modo == "Productos")
                {
                    consulta = "SELECT ID_Otro, Nombre, Unidad, Precio, IVA, Total_Pagar FROM Otros";
                }
                else if (Modo == "ProductosInventario")
                {
                    consulta = "SELECT ID_Producto, Descripcion, Precio, Categoria FROM Productos WHERE Estado = 'Activo'";
                }

                dt = conexion.ObtenerDatos(consulta);
                dgvMostrarInfo.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarDatos(string filtro)
        {
            try
            {
                string consulta = "";
                if (Modo == "Clientes")
                {
                    consulta = "SELECT ID_Cliente, Codigo_Cliente, Nombre, Apellido FROM Clientes " +
                           "WHERE LTRIM(RTRIM(ID_Cliente)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Codigo_Cliente)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Nombre)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Apellido)) LIKE @Filtro ";
                }
                else if (Modo == "Proveedores")
                {
                    consulta = "SELECT ID_Proveedor, Compania, Nombre, Contacto FROM Proveedores " +
                           "WHERE LTRIM(RTRIM(ID_Proveedor)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Compania)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Nombre)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Contacto)) LIKE @Filtro ";
                }
                else if (Modo == "Productos")
                {
                    consulta = "SELECT ID_Otro, Nombre, Unidad, Precio FROM Otros " +
                           "WHERE LTRIM(RTRIM(ID_Otro)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Nombre)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Unidad)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Precio)) LIKE @Filtro ";
                }
                else if (Modo == "ProductosInventario")
                {
                    consulta = "SELECT ID_Producto, Descripcion, Precio, Categoria FROM Productos " +
                           "WHERE LTRIM(RTRIM(ID_Producto)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Descripcion)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Precio)) LIKE @Filtro " +
                           "OR LTRIM(RTRIM(Categoria)) LIKE @Filtro ";
                }
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@Filtro", "%" + filtro + "%") };

                DataTable dt = conexion.ObtenerDatos(consulta, parametros);
                dgvMostrarInfo.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

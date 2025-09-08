using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace GestionRestauranteApp
{
    public partial class productoForm : Form
    {
        conexionSQL conexion = new conexionSQL();
        public string Modo { get; set; }
        public int ID_Producto { get; set; }

        public productoForm()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        public productoForm(string modo, int idProducto = 0)
        {
            InitializeComponent();
            Modo = modo;
            ID_Producto = idProducto;
        }

        private void productoForm_Load(object sender, EventArgs e)
        {
            if (Modo == "Modificar")
            {
                CargarProductoGuardado(ID_Producto);
            }
        }

        private void cmbCategoria_Click(object sender, EventArgs e)
        {
            cmbCategoria.DroppedDown = true;
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    if (Modo == "Nuevo")
                    {
                        InsertarProducto();
                    }
                    else if (Modo == "Modificar")
                    {
                        ModificarProducto();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Se ha producido un error al guardar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InsertarProducto()
        {
            try
            {
                string consulta = "INSERT INTO Productos " +
                    "(Descripcion, Precio, Categoria, IVA, Descuento, Descontinuado, Fecha_Alta, Fecha_Modificacion, Estado, Ruta_Imagen, NombreProducto, TipoProducto) " +
                    "VALUES (@Descripcion, @Precio, @Categoria, @IVA, @Descuento, @Descontinuado, GETDATE(), GETDATE(), @Estado, @Ruta_Imagen, @NombreProducto, @TipoProducto)";

                SqlParameter[] parametros = {
                    new SqlParameter("@Descripcion", SqlDbType.VarChar, 255) { Value = txtDescripcion.Text },
                    new SqlParameter("@Precio", SqlDbType.Decimal) { Value = nudPrecio.Value },
                    new SqlParameter("@Categoria", SqlDbType.VarChar, 100) { Value = cmbCategoria.SelectedItem?.ToString() ?? "" },
                    new SqlParameter("@IVA", SqlDbType.Int) { Value = Convert.ToInt32(nudIVA.Value) },
                    new SqlParameter("@Descuento", SqlDbType.Int) { Value = 0 }, // int, valor por defecto
                    new SqlParameter("@Descontinuado", SqlDbType.Bit) { Value = 0 }, // bit, valor por defecto
                    new SqlParameter("@Estado", SqlDbType.NVarChar, 10) { Value = "Activo" },
                    new SqlParameter("@Ruta_Imagen", SqlDbType.VarChar, -1) { Value = txtRutaImagen.Text },
                    new SqlParameter("@NombreProducto", SqlDbType.NVarChar, 75) { Value = txtNombre.Text },
                    new SqlParameter("@TipoProducto", SqlDbType.NVarChar, 20) { Value = cmbTipo.SelectedItem?.ToString() ?? "" }
                };

                if (conexion.EjecutarComando(consulta, parametros))
                {
                    MessageBox.Show("Producto guardado correctamente.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar el producto. Verifica que todos los campos estén llenos y que los tipos de datos sean correctos.");
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Error en el formato de uno de los campos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error SQL: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModificarProducto()
        {
            try
            {
                string consulta = "SELECT Descripcion, Precio, Categoria, IVA, Ruta_Imagen FROM Productos WHERE ID_Producto = @ID_Producto";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Producto", Convert.ToInt32(txtID.Text)) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string descripcionActual = row["Descripcion"].ToString();
                    decimal precioActual = Convert.ToDecimal(row["Precio"]);
                    string categoriaActual = row["Categoria"].ToString();
                    int ivaActual = Convert.ToInt32(row["IVA"]);
                    string rutaImagenActual = row["Ruta_Imagen"].ToString();

                    bool cambiosRealizados = false;

                    if (txtDescripcion.Text != descripcionActual) cambiosRealizados = true;
                    if (nudPrecio.Value != precioActual) cambiosRealizados = true;
                    if (cmbCategoria.SelectedItem.ToString() != categoriaActual) cambiosRealizados = true;
                    if (nudIVA.Value != ivaActual) cambiosRealizados = true;
                    if (txtRutaImagen.Text != rutaImagenActual) cambiosRealizados = true;

                    if (cambiosRealizados)
                    {
                        string consultaActualizar = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio, Categoria = @Categoria, IVA = @IVA, " +
                                          "Ruta_Imagen = @Ruta_Imagen, Fecha_Modificacion = GETDATE() WHERE ID_Producto = @ID_Producto";

                        SqlParameter[] parametrosActualizar = {
                            new SqlParameter("@Descripcion", txtDescripcion.Text),
                            new SqlParameter("@Precio", nudPrecio.Value),
                            new SqlParameter("@Categoria", cmbCategoria.SelectedItem.ToString()),
                            new SqlParameter("@IVA", nudIVA.Value),
                            new SqlParameter("@Ruta_Imagen", txtRutaImagen.Text),
                            new SqlParameter("@ID_Producto", Convert.ToInt32(txtID.Text))
                        };

                        if (conexion.EjecutarComando(consultaActualizar, parametrosActualizar))
                        {
                            MessageBox.Show("Producto modificado correctamente.");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Error al modificar el producto.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se realizaron cambios en los datos del producto.");
                    }
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.");
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Error en el formato de uno de los campos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error al modificar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de imagen (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtRutaImagen.Text = openFileDialog.FileName;
                picImagen.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void CargarProductoGuardado(int idProducto)
        {
            try
            {
                string consulta = "SELECT ID_Producto, Descripcion, Precio, Categoria, IVA, Ruta_Imagen FROM Productos WHERE ID_Producto = @ID_Producto";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Producto", idProducto) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtID.Text = row["ID_Producto"].ToString();
                    txtDescripcion.Text = row["Descripcion"].ToString();
                    nudPrecio.Value = Convert.ToDecimal(row["Precio"]);
                    cmbCategoria.SelectedItem = row["Categoria"].ToString();
                    nudIVA.Value = Convert.ToInt32(row["IVA"]);

                    string rutaImagen = row["Ruta_Imagen"].ToString();
                    if (!string.IsNullOrEmpty(rutaImagen))
                    {
                        picImagen.Image = Image.FromFile(rutaImagen);
                        txtRutaImagen.Text = rutaImagen;
                    }
                    else
                    {
                        picImagen.Image = null;
                        txtRutaImagen.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtDescripcion.Clear();
            nudPrecio.Value = 0;
            cmbCategoria.SelectedIndex = -1;
            nudIVA.Value = 0;
            txtRutaImagen.Clear();
            picImagen.Image = null;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("El campo de descripción no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser un número válido mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (cmbCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (string.IsNullOrEmpty(txtRutaImagen.Text))
            {
                MessageBox.Show("Debe seleccionar una imagen para el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("El campo de nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el tipo de producto (Hombre/Mujer).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}

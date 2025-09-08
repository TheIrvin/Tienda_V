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
    public partial class proveedorForm : Form
    {
        conexionSQL conexion = new conexionSQL();
        public string Modo { get; set; }
        public int ID_Proveedor { get; set; }

        public proveedorForm()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        public proveedorForm(string modo, int proveedor = 0)
        {
            InitializeComponent();
            Modo = modo;
            ID_Proveedor = proveedor;
        }

        private void proveedorForm_Load(object sender, EventArgs e)
        {
            if(Modo == "Modificar")
            {
                CargarProveedorGuardado(ID_Proveedor);
            }
            CargarProveedores();
        }

        private void cmbPais_Click(object sender, EventArgs e)
        {
            cmbPais.DroppedDown = true;
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    if (Modo == "Nuevo")
                    {
                        InsertarProveedor();
                    }
                    else if (Modo == "Modificar")
                    {
                        ModificarProveedor();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar los datos del proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InsertarProveedor()
        {
            try
            {
                string consulta = "INSERT INTO Proveedores (Compania, Nombre, PersonaContacto, Telefono, Pais, Direccion, Fecha_Registro_Proveedor, Fecha_Modificacion_Proveedor) " +
                    "VALUES (@Compania, @Nombre, @PersonaContacto, @Telefono, @Pais, @Direccion, GETDATE(), GETDATE())";

                   SqlParameter[] parametros = {
                   new SqlParameter("@Compania", txtCompania.Text),
                   new SqlParameter("@Nombre", txtNombre.Text),
                   new SqlParameter("@PersonaContacto", txtContacto.Text),
                   new SqlParameter("@Telefono", txtTelefono.Text),
                   new SqlParameter("@Pais", cmbPais.Text),
                   new SqlParameter("@Direccion", txtDireccion.Text)
        };

                if (conexion.EjecutarComando(consulta, parametros))
                {
                    MessageBox.Show("Proveedor guardado correctamente.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar el proveedor.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error al guardar el proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModificarProveedor()
        {
            try
            {
                string consulta = "SELECT Compania, Nombre, Contacto, Telefono, Pais, Direccion FROM Proveedores WHERE ID_Proveedor = @ID_Proveedor";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Proveedor", ID_Proveedor) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string companiaActual = row["Compania"].ToString();
                    string nombreActual = row["Nombre"].ToString();
                    string contactoActual = row["Contacto"].ToString();
                    string telefonoActual = row["Telefono"].ToString();
                    string paisActual = row["Pais"].ToString();
                    string direccionActual = row["Direccion"].ToString();

                    bool cambiosRealizados = false;

                    if (txtNombre.Text != nombreActual) cambiosRealizados = true;
                    if (txtCompania.Text != companiaActual) cambiosRealizados = true;
                    if (txtContacto.Text != contactoActual) cambiosRealizados = true;
                    if (txtTelefono.Text != telefonoActual) cambiosRealizados = true;
                    if (!string.IsNullOrEmpty(cmbPais.Text) && cmbPais.Text != paisActual && cmbPais.Items.Contains(cmbPais.Text)) cambiosRealizados = true;
                    if (txtDireccion.Text != direccionActual) cambiosRealizados = true;

                    if (cambiosRealizados)
                    {
                        string consultaActualizar = "UPDATE Proveedores SET Compania = @Compania, Nombre = @Nombre, Contacto = @Contacto, Telefono = @Telefono, Pais = @Pais, Direccion = @Direccion, Fecha_Modificacion_Proveedor = GETDATE() WHERE ID_Proveedor = @ID_Proveedor";

                        SqlParameter[] parametrosActualizar = {
                            new SqlParameter("@Compania", txtCompania.Text),
                            new SqlParameter("@Nombre", txtNombre.Text),
                            new SqlParameter("@Contacto", txtContacto.Text),
                            new SqlParameter("@Telefono", txtTelefono.Text),
                            new SqlParameter("@Pais", cmbPais.Text),
                            new SqlParameter("@Direccion", txtDireccion.Text),
                            new SqlParameter("@ID_Proveedor", ID_Proveedor)
                        };

                        if (conexion.EjecutarComando(consultaActualizar, parametrosActualizar))
                        {
                            MessageBox.Show("Proveedor modificado correctamente.");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Error al modificar el proveedor.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se realizaron cambios en los datos del proveedor.");
                    }
                }
                else
                {
                    MessageBox.Show("Proveedor no encontrado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error al modificar el proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProveedorGuardado(int idProveedor)
        {
            try
            {
                string consulta = "SELECT ID_Proveedor, Compania, Nombre, PersonaContacto, Telefono, Pais, Direccion FROM Proveedores WHERE ID_Proveedor = @ID_Proveedor";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Proveedor", idProveedor) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtID.Text = row["ID_Proveedor"].ToString();
                    txtCompania.Text = row["Compania"].ToString();
                    txtNombre.Text = row["Nombre"].ToString();
                    txtContacto.Text = row["PersonaContacto"].ToString();
                    txtTelefono.Text = row["Telefono"].ToString();
                    cmbPais.SelectedItem = row["Pais"].ToString();
                    txtDireccion.Text = row["Direccion"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProveedores()
        {
            try
            {
                string consulta = "SELECT ID_Proveedor, Compania, Nombre, PersonaContacto, Telefono, Pais, Direccion FROM Proveedores WHERE ID_Proveedor = @ID_Proveedor";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Proveedor", ID_Proveedor) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtID.Text = row["ID_Proveedor"].ToString();
                    txtCompania.Text = row["Compania"].ToString();
                    txtNombre.Text = row["Nombre"].ToString();
                    txtContacto.Text = row["PersonaContacto"].ToString();
                    txtTelefono.Text = row["Telefono"].ToString();
                    cmbPais.SelectedItem = row["Pais"].ToString();
                    txtDireccion.Text = row["Direccion"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtCompania.Clear();
            txtNombre.Clear();
            txtContacto.Clear();
            txtTelefono.Clear();
            cmbPais.SelectedIndex = -1;
            txtDireccion.Clear();
        }

        private bool ValidarCampos()
        {
            if(string.IsNullOrEmpty(txtCompania.Text) || string.IsNullOrEmpty(txtNombre.Text) || 
               string.IsNullOrEmpty(txtContacto.Text) || string.IsNullOrEmpty(txtTelefono.Text) || 
               string.IsNullOrEmpty(cmbPais.Text) || string.IsNullOrEmpty(txtDireccion.Text))
            {
                MessageBox.Show("Debe completar todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            else if (!cmbPais.Items.Contains(cmbPais.Text))
            {
                MessageBox.Show("El país seleccionado no es válido. Por favor, elige un país de la lista.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbPais.SelectedIndex = -1;
                cmbPais.Text = string.Empty;
                cmbPais.Focus();
                return false;
            }

            return true;
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

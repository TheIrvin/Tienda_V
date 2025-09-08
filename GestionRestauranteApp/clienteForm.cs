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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionRestauranteApp
{
    public partial class clienteForm : Form
    {
        conexionSQL conexion = new conexionSQL();
        public string Modo { get; set; }
        public string ID_Cliente { get; set; }
        public string Codigo_ClienteGenerado { get; set; }

        public clienteForm()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        public clienteForm(string modo, string idCliente = "")
        {
            InitializeComponent();
            Modo = modo;
            ID_Cliente = idCliente;
        }

        private void clienteForm_Load(object sender, EventArgs e)
        {
            if (Modo == "Modificar")
            {
                CargarClienteGuardado(ID_Cliente);
            }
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
                        InsertarCliente();
                    }
                    else if (Modo == "Modificar")
                    {
                        ModificarCliente();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar los datos del cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InsertarCliente()
        {
            try
            {
                string nuevoCodigo = GenerarCodigoUnico(); 
                Codigo_ClienteGenerado = nuevoCodigo; 

                string consulta = "INSERT INTO Clientes (Codigo_Cliente, Nombre, Apellido, Telefono, Cedula, Correo, Pais, Direccion, Fecha_Registro_Cliente, Fecha_Modificacion_Cliente) " +
                                  "VALUES (@Codigo_Cliente, @Nombre, @Apellido, @Telefono, @Cedula, @Correo, @Pais, @Direccion, GETDATE(), GETDATE())";

                SqlParameter[] parametros = {
                    new SqlParameter("@Codigo_Cliente", nuevoCodigo),
                    new SqlParameter("@Nombre", txtNombre.Text),
                    new SqlParameter("@Apellido", txtApellido.Text),
                    new SqlParameter("@Cedula", txtCedula.Text),
                    new SqlParameter("@Telefono", txtTelefono.Text),
                    new SqlParameter("@Correo", txtCorreo.Text),
                    new SqlParameter("@Pais", cmbPais.Text),
                    new SqlParameter("@Direccion", txtDireccion.Text)
                };

                if (conexion.EjecutarComando(consulta, parametros))
                {
                    MessageBox.Show("Cliente guardado correctamente.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar el cliente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error al guardar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModificarCliente()
        {
            try
            {
                string consulta = "SELECT Codigo_Cliente, Nombre, Apellido, Cedula, Telefono, Correo, Pais, Direccion FROM Clientes WHERE ID_Cliente = @ID_Cliente";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Cliente", ID_Cliente) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string codigoClienteActual = row["Codigo_Cliente"].ToString();
                    string nombreActual = row["Nombre"].ToString();
                    string apellidoActual = row["Apellido"].ToString();
                    string cedulaActual = row["Cedula"].ToString();
                    string telefonoActual = row["Telefono"].ToString();
                    string correoActual = row["Correo"].ToString();
                    string paisActual = row["Pais"].ToString();
                    string direccionActual = row["Direccion"].ToString();

                    bool cambiosRealizados = false;

                    if (txtNombre.Text != nombreActual) cambiosRealizados = true;
                    if (txtApellido.Text != apellidoActual) cambiosRealizados = true;
                    if (txtCedula.Text != cedulaActual) cambiosRealizados = true;
                    if (txtTelefono.Text != telefonoActual) cambiosRealizados = true;
                    if (txtCorreo.Text != correoActual) cambiosRealizados = true;
                    if (!string.IsNullOrEmpty(cmbPais.Text) && cmbPais.Text != paisActual && cmbPais.Items.Contains(cmbPais.Text)) cambiosRealizados = true;
                    if (txtDireccion.Text != direccionActual) cambiosRealizados = true;

                    if (cambiosRealizados)
                    {
                        string consultaActualizar = "UPDATE Clientes SET Nombre = @Nombre, Apellido = @Apellido, Cedula = @Cedula, Telefono = @Telefono, Correo = @Correo, Pais = @Pais, Direccion = @Direccion, Fecha_Modificacion_Cliente = GETDATE() WHERE ID_Cliente = @ID_Cliente";

                        SqlParameter[] parametrosActualizar = {
                            new SqlParameter("@Nombre", txtNombre.Text),
                            new SqlParameter("@Apellido", txtApellido.Text),
                            new SqlParameter("@Cedula", txtCedula.Text),
                            new SqlParameter("@Telefono", txtTelefono.Text),
                            new SqlParameter("@Correo", txtCorreo.Text),
                            new SqlParameter("@Pais", cmbPais.Text),
                            new SqlParameter("@Direccion", txtDireccion.Text),
                            new SqlParameter("@ID_Cliente", ID_Cliente)
                        };

                        if (conexion.EjecutarComando(consultaActualizar, parametrosActualizar))
                        {
                            MessageBox.Show("Cliente modificado correctamente.");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Error al modificar el cliente.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se realizaron cambios en los datos del cliente.");
                    }
                }
                else
                {
                    MessageBox.Show("Cliente no encontrado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error al modificar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarClienteGuardado(string idCliente)
        {
            try
            {
                string consulta = "SELECT Codigo_Cliente, Nombre, Apellido, Cedula, Telefono, Correo, Pais, Direccion FROM Clientes WHERE ID_Cliente = @ID_Cliente";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@ID_Cliente", idCliente) };
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtCodigo.Text = row["Codigo_Cliente"].ToString();
                    txtNombre.Text = row["Nombre"].ToString();
                    txtApellido.Text = row["Apellido"].ToString();
                    txtCedula.Text = row["Cedula"].ToString();
                    txtTelefono.Text = row["Telefono"].ToString();
                    txtCorreo.Text = row["Correo"].ToString();
                    cmbPais.SelectedItem = row["Pais"].ToString();
                    txtDireccion.Text = row["Direccion"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            cmbPais.SelectedIndex = -1;
            txtDireccion.Clear();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtApellido.Text) ||
                string.IsNullOrEmpty(txtTelefono.Text) || string.IsNullOrEmpty(txtCorreo.Text) ||
                string.IsNullOrEmpty(cmbPais.Text) || string.IsNullOrEmpty(txtDireccion.Text) ||
                string.IsNullOrEmpty(txtCedula.Text))
            {
                MessageBox.Show("Todos los campos deben estar completos y correctos para guardar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!cmbPais.Items.Contains(cmbPais.Text))
            {
                MessageBox.Show("El país seleccionado no es válido. Por favor, elige un país de la lista.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbPais.SelectedIndex = -1;
                cmbPais.Text = string.Empty;
                cmbPais.Focus();
                return false;
            }

            return true;
        }

        private string GenerarCodigoUnico()
        {
            try
            {
                Random rand = new Random();
                string nuevoCodigo;

                while (true)
                {
                    nuevoCodigo = ObtenerCodigoAleatorio(4); 

                    if (!CodigoExisteEnBaseDeDatos(nuevoCodigo))
                    {
                        break;
                    }
                }

                return nuevoCodigo;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el código único: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }


        private string ObtenerCodigoAleatorio(int longitud)
        {
            try
            {
                const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                Random rand = new Random();
                char[] codigo = new char[longitud];

                for (int i = 0; i < longitud; i++)
                {
                    codigo[i] = caracteres[rand.Next(caracteres.Length)];
                }

                return new string(codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el código aleatorio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private bool CodigoExisteEnBaseDeDatos(string codigo)
        {
            try
            {
                string consulta = "SELECT COUNT(*) FROM Clientes WHERE Codigo_Cliente = @Codigo_Cliente"; 
                SqlParameter[] parametros = new SqlParameter[] {
                    new SqlParameter("@Codigo_Cliente", codigo)
                };

                DataTable dt = conexion.ObtenerDatos(consulta, parametros);
                int count = Convert.ToInt32(dt.Rows[0][0]);

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar el código: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

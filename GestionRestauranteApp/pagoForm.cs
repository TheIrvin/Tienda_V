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
    public partial class pagoForm: Form
    {
        private conexionSQL conexion = new conexionSQL();
        private int idEmpleado;

        public pagoForm()
        {
            InitializeComponent();
        }

        public pagoForm(int idEmpleado)
        {
            InitializeComponent();
            this.idEmpleado = idEmpleado;
        }

        private void pagoForm_Load(object sender, EventArgs e)
        {
            txtID.Text = idEmpleado.ToString();
            CargarPagosEmpleado();
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    int empleado = int.Parse(txtID.Text);
                    decimal monto = nudPrecio.Value;
                    string tipoPago = cmbTipoPago.SelectedItem.ToString();

                    string consulta = "INSERT INTO Pagos_Empleados (ID_Empleado, Monto, Tipo_Pago) VALUES (@ID_Empleado, @Monto, @Tipo_Pago)";
                    SqlParameter[] parametros = new SqlParameter[]
                    {
                        new SqlParameter("@ID_Empleado", empleado),
                        new SqlParameter("@Monto", monto),
                        new SqlParameter("@Tipo_Pago", tipoPago)
                    };

                    conexion.EjecutarComando(consulta, parametros);
                    MessageBox.Show("Pago registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarPagosEmpleado();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el pago: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("El ID del empleado no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El monto debe ser mayor a cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbTipoPago.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void CargarPagosEmpleado()
        {
            try
            {
                string consulta = "SELECT Monto, Tipo_Pago, Fecha_Pago FROM Pagos_Empleados WHERE ID_Empleado = @ID_Empleado";
                SqlParameter[] parametros = new SqlParameter[]
                {
                    new SqlParameter("@ID_Empleado", idEmpleado)
                };

                DataTable dtPagos = conexion.ObtenerDatos(consulta, parametros);
                dgvInfoPago.DataSource = dtPagos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los pagos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

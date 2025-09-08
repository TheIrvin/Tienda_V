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
    public partial class descuentoForm : Form
    {
        private conexionSQL conexion = new conexionSQL();

        public int ID_Producto { get; set; }

        public descuentoForm()
        {
            InitializeComponent();
        }

        private void descuentoForm_Load(object sender, EventArgs e)
        {
            txtID.Text = ID_Producto.ToString();

            string consulta = "SELECT Descripcion, Tipo, Valor, Fecha_Inicio, Fecha_Fin FROM Descuentos WHERE ID_Producto = @ID_Producto";
            SqlParameter[] parametros = { new SqlParameter("@ID_Producto", ID_Producto) };
            DataTable dt = conexion.ObtenerDatos(consulta, parametros);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtDescripcion.Text = row["Descripcion"].ToString();
                cmbTipo.SelectedItem = row["Tipo"].ToString();
                nudValor.Value = Convert.ToInt32(row["Valor"]);
                dtpFechaInicio.Value = Convert.ToDateTime(row["Fecha_Inicio"]);
                dtpFechaFin.Value = Convert.ToDateTime(row["Fecha_Fin"]);
            }
        }

        private void tsbGuardar_Click_1(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    string consultaExistente = "SELECT Descripcion, Tipo, Valor, Fecha_Inicio, Fecha_Fin FROM Descuentos WHERE ID_Producto = @ID_Producto";
                    SqlParameter[] parametrosExistente = { new SqlParameter("@ID_Producto", ID_Producto) };
                    DataTable dtExistente = conexion.ObtenerDatos(consultaExistente, parametrosExistente);

                    if (dtExistente.Rows.Count > 0)
                    {
                        DataRow row = dtExistente.Rows[0];
                        bool cambiosRealizados = false;

                        if (txtDescripcion.Text != row["Descripcion"].ToString()) cambiosRealizados = true;
                        if (cmbTipo.SelectedItem.ToString() != row["Tipo"].ToString()) cambiosRealizados = true;
                        if ((int)nudValor.Value != Convert.ToInt32(row["Valor"])) cambiosRealizados = true;
                        if (dtpFechaInicio.Value != Convert.ToDateTime(row["Fecha_Inicio"])) cambiosRealizados = true;
                        if (dtpFechaFin.Value != Convert.ToDateTime(row["Fecha_Fin"])) cambiosRealizados = true;

                        if (cambiosRealizados)
                        {
                            ActualizarDescuento();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se han realizado cambios en los datos del descuento.", "Sin cambios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        InsertarDescuento();
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el descuento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("El campo de descripción no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de descuento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (nudValor.Value <= 0)
            {
                MessageBox.Show("El valor debe ser mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (dtpFechaInicio.Value >= dtpFechaFin.Value)
            {
                MessageBox.Show("La fecha de inicio no puede ser posterior a la fecha de fin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void InsertarDescuento()
        {
            string consulta = "INSERT INTO Descuentos (Descripcion, Tipo, Valor, Fecha_Inicio, Fecha_Fin, ID_Producto) " +
                              "VALUES (@Descripcion, @Tipo, @Valor, @Fecha_Inicio, @Fecha_Fin, @ID_Producto)";
            SqlParameter[] parametros = {
                new SqlParameter("@Descripcion", txtDescripcion.Text),
                new SqlParameter("@Tipo", cmbTipo.SelectedItem.ToString()),
                new SqlParameter("@Valor", (int)nudValor.Value),
                new SqlParameter("@Fecha_Inicio", dtpFechaInicio.Value),
                new SqlParameter("@Fecha_Fin", dtpFechaFin.Value),
                new SqlParameter("@ID_Producto", ID_Producto)
            };

            if (conexion.EjecutarComando(consulta, parametros))
            {
                MessageBox.Show("Descuento guardado correctamente.");
                ActualizarDescuentoEnProducto();
            }
            else
            {
                MessageBox.Show("Error al guardar el descuento.");
            }
        }

        private void ActualizarDescuento()
        {
            string consulta = "UPDATE Descuentos SET Descripcion = @Descripcion, Tipo = @Tipo, Valor = @Valor, " +
                              "Fecha_Inicio = @Fecha_Inicio, Fecha_Fin = @Fecha_Fin WHERE ID_Producto = @ID_Producto";
            SqlParameter[] parametros = {
                new SqlParameter("@Descripcion", txtDescripcion.Text),
                new SqlParameter("@Tipo", cmbTipo.SelectedItem.ToString()),
                new SqlParameter("@Valor", (int)nudValor.Value),
                new SqlParameter("@Fecha_Inicio", dtpFechaInicio.Value),
                new SqlParameter("@Fecha_Fin", dtpFechaFin.Value),
                new SqlParameter("@ID_Producto", ID_Producto)
            };

            if (conexion.EjecutarComando(consulta, parametros))
            {
                MessageBox.Show("Descuento actualizado correctamente.");
                ActualizarDescuentoEnProducto();
            }
            else
            {
                MessageBox.Show("Error al actualizar el descuento.");
            }
        }

        private void ActualizarDescuentoEnProducto()
        {
            try
            {
                DateTime fechaFin = dtpFechaFin.Value;  
                string consulta = "UPDATE Productos SET Descuento = @Descuento, Fecha_Modificacion = GETDATE() WHERE ID_Producto = @ID_Producto";
               
                SqlParameter[] parametros;

                if (fechaFin < DateTime.Now)
                {
                    parametros = new SqlParameter[] {
                        new SqlParameter("@Descuento", DBNull.Value),
                        new SqlParameter("@ID_Producto", ID_Producto)
                    };
                }
                else
                {
                    int valorDescuento = (int)nudValor.Value; 
                    parametros = new SqlParameter[] {
                        new SqlParameter("@Descuento", valorDescuento),
                        new SqlParameter("@ID_Producto", ID_Producto)
                    };
                }
                conexion.EjecutarComando(consulta, parametros);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error: " + ex.Message);
            }
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

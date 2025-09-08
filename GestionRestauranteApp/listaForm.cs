using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionRestauranteApp
{
    public partial class listaForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        public string Modo { get; set; }
        public int ID_Seleccionado { get; private set; }
        public string NombreSeleccionado { get; private set; }

        public listaForm()
        {
            InitializeComponent();
        }

        private void listaForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt;
                string consulta = "";

                if (Modo == "Clientes")
                {
                    consulta = "SELECT ID_Cliente, Codigo_Cliente, Nombre, Apellido FROM Clientes";
                }
                else if (Modo == "Proveedores")
                {
                    consulta = "SELECT ID_Proveedor, Compania FROM Proveedores WHERE Estado = 'Activo'";
                }

                dt = conexion.ObtenerDatos(consulta);
                dgvLista.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            if (dgvLista.SelectedRows.Count > 0)
            {
                if (Modo == "Clientes")
                {
                    ID_Seleccionado = Convert.ToInt32(dgvLista.SelectedRows[0].Cells["ID_Cliente"].Value);
                }
                else if (Modo == "Proveedores")
                {
                    ID_Seleccionado = Convert.ToInt32(dgvLista.SelectedRows[0].Cells["ID_Proveedor"].Value);
                    NombreSeleccionado = dgvLista.SelectedRows[0].Cells["Compania"].Value.ToString();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un " + (Modo == "Clientes" ? "cliente" : "proveedor") + ".", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

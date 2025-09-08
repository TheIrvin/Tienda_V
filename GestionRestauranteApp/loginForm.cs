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
    public partial class loginForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        public static int ID_Usuario { get; private set; }
        public static bool Es_Administrador { get; private set; }

        public loginForm()
        {
            InitializeComponent();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            if (ValidarUsuario(usuario, contrasena))
            {
                Es_Administrador = esAdministrador(usuario, contrasena);

                menuForm menu = new menuForm(Es_Administrador);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool esAdministrador(string usuario, string contrasena)
        {
            string consulta = "SELECT COUNT(*) FROM Administradores WHERE Usuario = @Usuario AND Contrasena = @Contrasena";
            SqlParameter[] parametros =
            {
                new SqlParameter("@Usuario", usuario),
                new SqlParameter("@Contrasena", contrasena)
            };

            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);

            return resultado.Rows.Count > 0 && Convert.ToInt32(resultado.Rows[0][0]) > 0;
        }


        private bool ValidarUsuario(string usuario, string contrasena)
        {
            string consultaAdmin = "SELECT ID_Administrador FROM Administradores WHERE Usuario = @Usuario AND Contrasena = @Contrasena AND Estado = 'Activo'";
            SqlParameter[] parametrosAdmin =
            {
                new SqlParameter("@Usuario", usuario),
                new SqlParameter("@Contrasena", contrasena)
            };

            DataTable resultadoAdmin = conexion.ObtenerDatos(consultaAdmin, parametrosAdmin);

            if (resultadoAdmin.Rows.Count > 0 && Convert.ToInt32(resultadoAdmin.Rows[0][0]) > 0)
            {
                ID_Usuario = Convert.ToInt32(resultadoAdmin.Rows[0]["ID_Administrador"]);
                return true; 
            }
            else
            {
                string consultaEmpleado = "SELECT ID_Empleado FROM Empleados WHERE Usuario = @Usuario AND Contrasena = @Contrasena AND Estado = 'Activo'";

                SqlParameter[] parametrosEmpleado =
                {
                    new SqlParameter("@Usuario", usuario),
                    new SqlParameter("@Contrasena", contrasena)
                };

                DataTable resultadoEmpleado = conexion.ObtenerDatos(consultaEmpleado, parametrosEmpleado);

                if (resultadoEmpleado.Rows.Count > 0)
                {
                    ID_Usuario = Convert.ToInt32(resultadoEmpleado.Rows[0]["ID_Empleado"]);
                    return true; 
                }
            }

            return false; 
        }

        private void btnVerContrasena_Click(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !txtContrasena.UseSystemPasswordChar;
        }
    }
}

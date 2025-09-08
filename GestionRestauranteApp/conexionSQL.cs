using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionRestauranteApp
{
    class conexionSQL
    {
        private readonly string cadenaConexion;

        public conexionSQL()
        {
          
            string servidor = "THEIRVIN\\SQLEXPRESS02";
            string baseDatos = "TIENDA";
            string usuario = "Tienda";
            string clave = "12345";
            cadenaConexion = $"Server={servidor}; Database={baseDatos}; User Id={usuario}; Password={clave};";
        }

        private SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public bool EjecutarComando(string consulta, SqlParameter[] parametros = null)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                try
                {
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    if (parametros != null)
                        comando.Parameters.AddRange(parametros);
                    int resultado = comando.ExecuteNonQuery();
                    return resultado > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error SQL: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public DataTable ObtenerDatos(string consulta, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    if (parametros != null)
                        comando.Parameters.AddRange(parametros);

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
                    {
                        adaptador.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return dt;
        }
        public object ObtenerValor(string consulta, SqlParameter[] parametros = null)
        {
            object valor = null;
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    if (parametros != null)
                        comando.Parameters.AddRange(parametros);

                    valor = comando.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return valor;
        }

       
        

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace GestionRestauranteApp
{
    public partial class informacionForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private string categoria;
        private int? idSucursal;
        //public string Categoria { get; private set; }
        //public int? IdSucursal { get; private set; }

        public informacionForm(string categoria, int? idSucursal = null)
        {
            InitializeComponent();
            this.categoria = categoria;
            this.idSucursal = idSucursal;
            CargarDatos();
        }

        public string Categoria
        {
            get { return categoria; }
        }

        private void dgvMostrar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void ActualizarDatos()
        {
            dgvMostrar.Rows.Clear();
            CargarDatos();
        }

        private void informacionForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
        private void CargarDatos()
        {
            try
            {
                string consulta = "";

                if (categoria == "Comidas")
                {
                    consulta = @"SELECT p.ID_Producto, p.Descripcion, p.Precio, p.Categoria, p.Ruta_Imagen, ss.Cantidad AS Stock, s.Nombre AS Sucursal
                                 FROM Productos p
                                 INNER JOIN Stock_Sucursal ss ON p.ID_Producto = ss.ID_Producto
                                 INNER JOIN Sucursales s ON ss.ID_Sucursal = s.ID_Sucursal
                                 WHERE p.Categoria NOT IN ('Combos', 'Bebidas', 'Postres') 
                                 AND p.Estado = 'Activo' AND p.Descontinuado = 0";
                }
                else
                {
                    consulta = @"SELECT p.ID_Producto, p.Descripcion, p.Precio, p.Categoria, p.Ruta_Imagen, ss.Cantidad AS Stock, s.Nombre AS Sucursal
                                 FROM Productos p
                                 INNER JOIN Stock_Sucursal ss ON p.ID_Producto = ss.ID_Producto
                                 INNER JOIN Sucursales s ON ss.ID_Sucursal = s.ID_Sucursal
                                 WHERE p.Categoria = @categoria 
                                 AND p.Estado = 'Activo' AND p.Descontinuado = 0";
                }

                if (idSucursal.HasValue)
                {
                    consulta += " AND ss.ID_Sucursal = @idSucursal";
                }

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (categoria != "Comidas")
                {
                    parametros.Add(new SqlParameter("@categoria", categoria));
                }

                if (idSucursal.HasValue)
                {
                    parametros.Add(new SqlParameter("@idSucursal", idSucursal.Value));
                }

                DataTable dt = conexion.ObtenerDatos(consulta, parametros.ToArray());

                dt.Columns.Add("FOTO", typeof(Bitmap));

                foreach (DataRow row in dt.Rows)
                {
                    string rutaImagen = row["Ruta_Imagen"].ToString();

                    if (!string.IsNullOrEmpty(rutaImagen) && File.Exists(rutaImagen))
                    {
                        try
                        {
                            row["FOTO"] = new Bitmap(rutaImagen);
                        }
                        catch
                        {
                            row["FOTO"] = new Bitmap("ruta_por_defecto.png");
                        }
                    }
                    else
                    {
                        row["FOTO"] = new Bitmap("ruta_por_defecto.png");
                    }
                }

                dgvMostrar.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    int rowIndex = dgvMostrar.Rows.Add();
                    dgvMostrar.Rows[rowIndex].Cells["COLID"].Value = row["ID_Producto"];
                    dgvMostrar.Rows[rowIndex].Cells["COLFOTO"].Value = row["FOTO"];
                    dgvMostrar.Rows[rowIndex].Cells["COLDESCRIPCION"].Value = row["Descripcion"];
                    dgvMostrar.Rows[rowIndex].Cells["COLPRECIO"].Value = row["Precio"];
                    dgvMostrar.Rows[rowIndex].Cells["COLCANTIDAD"].Value = 0;
                    dgvMostrar.Rows[rowIndex].Cells["COLSELECCIONAR"].Value = false;
                    dgvMostrar.Rows[rowIndex].Cells["COLCATEGORIA"].Value = row["Categoria"];
                }

                dgvMostrar.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //private void CargarDatos()
        //{
        //    try
        //    {
        //        string consulta = "";

        //        if (categoria == "Comidas")
        //        {
        //            consulta = @"SELECT ID_Producto, Descripcion, Precio, Categoria, Ruta_Imagen
        //                 FROM Productos 
        //                 WHERE Categoria NOT IN ('Combos', 'Bebidas', 'Postres') 
        //                 AND Estado = 'Activo' AND Descontinuado = 0";
        //        }
        //        else
        //        {
        //            consulta = @"SELECT ID_Producto, Descripcion, Precio, Categoria, Ruta_Imagen 
        //                 FROM Productos 
        //                 WHERE Categoria = @categoria 
        //                 AND Estado = 'Activo' AND Descontinuado = 0";
        //        }

        //        SqlParameter[] parametros = categoria == "Comidas" ? null : new SqlParameter[] { new SqlParameter("@categoria", categoria) };

        //        DataTable dt = conexion.ObtenerDatos(consulta, parametros);

        //        dt.Columns.Add("FOTO", typeof(Bitmap));

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            string rutaImagen = row["Ruta_Imagen"].ToString();

        //            if (!string.IsNullOrEmpty(rutaImagen) && File.Exists(rutaImagen))
        //            {
        //                try
        //                {
        //                    row["FOTO"] = new Bitmap(rutaImagen);
        //                }
        //                catch
        //                {
        //                    row["FOTO"] = new Bitmap("ruta_por_defecto.png");
        //                }
        //            }
        //            else
        //            {
        //                row["FOTO"] = new Bitmap("ruta_por_defecto.png");
        //            }
        //        }

        //        dgvMostrar.Rows.Clear();

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            int rowIndex = dgvMostrar.Rows.Add();
        //            dgvMostrar.Rows[rowIndex].Cells["COLID"].Value = row["ID_Producto"];
        //            dgvMostrar.Rows[rowIndex].Cells["COLFOTO"].Value = row["FOTO"];
        //            dgvMostrar.Rows[rowIndex].Cells["COLDESCRIPCION"].Value = row["Descripcion"];
        //            dgvMostrar.Rows[rowIndex].Cells["COLPRECIO"].Value = row["Precio"];
        //            dgvMostrar.Rows[rowIndex].Cells["COLCANTIDAD"].Value = 0;
        //            dgvMostrar.Rows[rowIndex].Cells["COLSELECCIONAR"].Value = false;
        //            dgvMostrar.Rows[rowIndex].Cells["COLCATEGORIA"].Value = row["Categoria"];
        //        }

        //        dgvMostrar.Refresh();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}

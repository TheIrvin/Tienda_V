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
    public partial class menuForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private informacionForm formInformacionActual = null;
        private carritoForm formCarritoActual = null;
        private gestionForm formGestionActual = null;
        private Button botonSeleccionadoAnterior = null;
        private bool expandirMenu = false;
        private bool expandirAdmin = false;
        private bool expandirReportes = false;
        private bool enTransicionImagen = false;
        private bool isClosing = false;
        private bool esAdmin = false;
        private int? idSucursalSeleccionada = null;
        private string categoriaActual = "Camisas";

        public menuForm()
        {
            InitializeComponent();
        }

        public menuForm(bool esAdmin)
        {
            InitializeComponent();
            this.esAdmin = esAdmin;
            this.Resize += MenuForm_Resize;

        }
        private void MenuForm_Resize(object sender, EventArgs e)
        {
            if (formInformacionActual != null && !formInformacionActual.IsDisposed)
            {
                formInformacionActual.Size = pnlInformacion.ClientSize;
            }
        }

       

        private void menuForm_Load(object sender, EventArgs e)
        {
            
            
        }
        private void CambiarCategoria(string categoria)
        {
            if (formCarritoActual != null && !formCarritoActual.IsDisposed)
            {
                formCarritoActual.Close();
                formCarritoActual = null;
            }

            bool esMismaCategoria = formInformacionActual != null && formInformacionActual.Categoria == categoria;

            if (!esMismaCategoria)
            {
                categoriaActual = categoria;
                AbrirFormularioConCategoria(categoria, idSucursalSeleccionada);
            }
        }

        private void AbrirFormularioConCategoria(string categoria, int? idSucursal)
        {
            if (isClosing) return;

            if (formCarritoActual != null && !formCarritoActual.IsDisposed)
            {
                isClosing = true;
                formCarritoActual.Close();
                isClosing = false;
                formCarritoActual = null;
            }

            pnlInformacion.Controls.Clear();

            formInformacionActual = new informacionForm(categoria, idSucursal);
            formInformacionActual.TopLevel = false;
            formInformacionActual.Dock = DockStyle.Fill;
            formInformacionActual.Size = pnlInformacion.ClientSize;

            pnlInformacion.Controls.Add(formInformacionActual);
            formInformacionActual.Show();
        }
        private void tmrTransicion_Tick(object sender, EventArgs e)
        {
            if (expandirMenu == false)
            {
                flpMenu.Height += 4;

                if (flpMenu.Height >= 225)
                {
                    tmrTransicionMenu.Stop();
                    expandirMenu = true;

                    DeshabilitarBotonesMenu(false);
                }
            }
            else
            {
                flpMenu.Height -= 4;

                if (flpMenu.Height <= 45)
                {
                    tmrTransicionMenu.Stop();
                    expandirMenu = false;

                    DeshabilitarBotonesMenu(false);
                }
            }
        }

        private void tmrTransicionAdmin_Tick(object sender, EventArgs e)
        {
            if (expandirAdmin == false)
            {
                flpAdmin.Height += 4;

                if (flpAdmin.Height >= 270)
                {
                    tmrTransicionAdmin.Stop();
                    expandirAdmin = true;

                    if (esAdmin)
                    {
                        DeshabilitarBotonesAdmin(false);
                    }
                }
            }
            else
            {
                flpAdmin.Height -= 4;

                if (flpAdmin.Height <= 45)
                {
                    tmrTransicionAdmin.Stop();
                    expandirAdmin = false;

                    if (esAdmin)
                    {
                        DeshabilitarBotonesAdmin(false);
                    }
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (!tmrTransicionMenu.Enabled)
            {
                DeshabilitarBotonesMenu(true);
                CambiarImagen((Button)sender, Properties.Resources.casa_32px, Properties.Resources.casa__1__32px);
                tmrTransicionMenu.Start();
            }
        }

        private void btnCombos_Click_1(object sender, EventArgs e)
        {

            // menu de camisas falta arreglar
            ProcesarBotonCategoria((Button)sender, "Camisas");
        }

        private void btnComidas_Click_1(object sender, EventArgs e)
        {
            //menu de pantalones falta arreglar
            ProcesarBotonCategoria((Button)sender, "Pantalones");
        }

        private void btnBebidas_Click_1(object sender, EventArgs e)
        {
            //nenu de zapatos falta arreglar
            ProcesarBotonCategoria((Button)sender, "Zapatos");
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            if (!tmrTransicionAdmin.Enabled)
            {
                DeshabilitarBotonesAdmin(true);
                CambiarImagen((Button)sender, Properties.Resources.configuracion_32px, Properties.Resources.configuracion__1__32px);
                tmrTransicionAdmin.Start();
            }
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            //boton de productos de admin menu
            if (formGestionActual == null || formGestionActual.IsDisposed)
            {
                formGestionActual = new gestionForm("Producto");
                formGestionActual.Owner = this;
            }

            formGestionActual.Show();
            this.Hide();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            //boton de Usuarios de admin menu

            if (formGestionActual == null || formGestionActual.IsDisposed)
            {
                formGestionActual = new gestionForm("Cliente");
                formGestionActual.Owner = this;
            }

            formGestionActual.Show();
            this.Hide();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            //boton de proveedores de admin menu
            if (formGestionActual == null || formGestionActual.IsDisposed)
            {
                formGestionActual = new gestionForm("Proveedor");
                formGestionActual.Owner = this;
            }

            formGestionActual.Show();
            this.Hide();
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            CambiarImagen((Button)sender, Properties.Resources.cerrar_sesion_32px, Properties.Resources.cerrar_sesion__1__32px);
            var dialogResult = MessageBox.Show("¿Estás seguro que deseas salir?", "Confirmación", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                Application.ExitThread();
            }
            else
            {
                CambiarImagen((Button)sender, Properties.Resources.cerrar_sesion_32px, Properties.Resources.cerrar_sesion__1__32px);
            }
        }
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            CambiarImagenTemporal((Button)sender, Properties.Resources.anadir_al_carrito__1__32px, Properties.Resources.anadir_al_carrito_32px);

            if (formCarritoActual != null && !formCarritoActual.IsDisposed)
            {
                MessageBox.Show("No puedes agregar productos mientras el carrito está abierto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (pnlInformacion.Controls.Count == 0 || !(pnlInformacion.Controls[0] is informacionForm))
                {
                    MessageBox.Show("No hay productos disponibles para agregar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    informacionForm infoForm = (informacionForm)this.Controls["pnlInformacion"].Controls[0];

                    List<Producto> productosSeleccionados = ObtenerProductosSeleccionados(infoForm.dgvMostrar);

                    if (productosSeleccionados.Count == 0)
                    {
                        MessageBox.Show("Por favor, selecciona al menos un producto con cantidad mayor a 0.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        foreach (var producto in productosSeleccionados)
                        {
                            if (producto.Cantidad > 0)
                            {
                                GuardarProductoEnCarrito(producto);
                            }
                        }
                    }
                }
            }
        }

        private void btnComprar_Click_1(object sender, EventArgs e)
        {
            if (formCarritoActual == null || formCarritoActual.IsDisposed)
            {
                CambiarImagenTemporal((Button)sender, Properties.Resources.carrito_de_compras__1__32px, Properties.Resources.carrito_de_compras_32px);
                RestablecerImagen();

                formCarritoActual = new carritoForm();
                formCarritoActual.Owner = this;
                formCarritoActual.FormClosing += FormCarritoActual_FormClosing;

                pnlInformacion.Controls.Clear();
                formCarritoActual.TopLevel = false;
                formCarritoActual.Dock = DockStyle.Fill;
                formCarritoActual.Size = pnlInformacion.ClientSize;
                pnlInformacion.Controls.Add(formCarritoActual);

                formCarritoActual.Show();
            }
        }

        private void RestablecerImagen()
        {
            RestablecerImagen(btnComidas);
            RestablecerImagen(btnBebidas);
        }

        private void FormCarritoActual_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (formInformacionActual != null)
            {
                pnlInformacion.Controls.Clear();
                AbrirFormularioConCategoria(formInformacionActual.Categoria, idSucursalSeleccionada);
            }

            if (botonSeleccionadoAnterior != null)
            {
                ActualizarImagenBoton(botonSeleccionadoAnterior);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            CambiarImagen((Button)sender, Properties.Resources.quitar_del_carrito_32px, Properties.Resources.quitar_del_carrito__1__32px);

            var dialogResult = MessageBox.Show("¿Estás seguro de que deseas remover este elemento?", "Confirmación", MessageBoxButtons.YesNo);

            CambiarImagen((Button)sender, Properties.Resources.quitar_del_carrito_32px, Properties.Resources.quitar_del_carrito__1__32px);

            if (dialogResult == DialogResult.Yes)
            {
                MessageBox.Show("Elemento removido correctamente.");
            }
        }

        public void MostrarFormulario(Form nuevoFormulario)
        {
            nuevoFormulario.MdiParent = this;
            nuevoFormulario.Dock = DockStyle.Fill;
            nuevoFormulario.Show();
        }

        private List<Producto> ObtenerProductosSeleccionados(DataGridView dgv)
        {
            List<Producto> productosSeleccionados = new List<Producto>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells["COLSELECCIONAR"];
                if (chk.Value != null && (bool)chk.Value == true)
                {
                    int idProducto = Convert.ToInt32(row.Cells["COLID"].Value);
                    string descripcion = row.Cells["COLDESCRIPCION"].Value.ToString();
                    int cantidad = Convert.ToInt32(row.Cells["COLCANTIDAD"].Value);
                    decimal precio = Convert.ToDecimal(row.Cells["COLPRECIO"].Value);

                    if (cantidad > 0)
                    {
                        productosSeleccionados.Add(new Producto(idProducto, descripcion, cantidad, precio));
                    }
                }
            }

            return productosSeleccionados;
        }
        private void GuardarProductoEnCarrito(Producto producto)
        {
            try
            {
                if (ProductoYaEnCarrito(producto.ID))
                {
                    string updateQuery = "UPDATE Carrito SET Cantidad = @cantidad, Subtotal = @subtotal WHERE ID_Producto = @idProducto";
                    SqlParameter[] parametrosUpdate = new SqlParameter[]
                    {
                        new SqlParameter("@idProducto", producto.ID),
                        new SqlParameter("@cantidad", producto.Cantidad),
                        new SqlParameter("@subtotal", producto.Cantidad * producto.Precio)
                    };

                    conexion.EjecutarComando(updateQuery, parametrosUpdate);
                    MessageBox.Show("Cantidad actualizada en el carrito.");
                }
                else
                {
                    string insertQuery = "INSERT INTO Carrito (ID_Producto, Descripcion, Cantidad, Precio, Subtotal) VALUES (@idProducto, @descripcion, @cantidad, @precio, @subtotal)";
                    SqlParameter[] parametrosInsert = new SqlParameter[]
                    {
                        new SqlParameter("@idProducto", producto.ID),
                        new SqlParameter("@descripcion", producto.Descripcion),
                        new SqlParameter("@cantidad", producto.Cantidad),
                        new SqlParameter("@precio", producto.Precio),
                        new SqlParameter("@subtotal", producto.Cantidad * producto.Precio)
                    };

                    conexion.EjecutarComando(insertQuery, parametrosInsert);
                    MessageBox.Show("Producto agregado al carrito.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar o actualizar producto en el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ProductoYaEnCarrito(int idProducto)
        {
            string consulta = "SELECT COUNT(*) FROM Carrito WHERE ID_Producto = @idProducto";
            SqlParameter[] parametros = new SqlParameter[]
            {
        new SqlParameter("@idProducto", idProducto)
            };

            try
            {
                DataTable dt = conexion.ObtenerDatos(consulta, parametros);

                return Convert.ToInt32(dt.Rows[0][0]) > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar producto en el carrito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

       
        private void CambiarImagen(Button boton, Image imagenOriginal, Image nuevaImagen)
        {
            if (boton.Tag == null || boton.Tag.ToString() == "original")
            {
                boton.Image = nuevaImagen;
                boton.Tag = "alternativa";
            }
            else
            {
                boton.Image = imagenOriginal;
                boton.Tag = "original";
            }
        }
        private void ActualizarImagenBoton(Button botonSeleccionado)
        {
            if (botonSeleccionado != botonSeleccionadoAnterior)
            {
                if (botonSeleccionadoAnterior != null)
                {
                    RestablecerImagen(botonSeleccionadoAnterior);
                }

                ActualizarImagenDelBoton(botonSeleccionado, Properties.Resources.seleccionar_16px, Properties.Resources.seleccionar__1__16px);

                botonSeleccionadoAnterior = botonSeleccionado;
            }
            else
            {
                ActualizarImagenDelBoton(botonSeleccionado, Properties.Resources.seleccionar_16px, Properties.Resources.seleccionar__1__16px);
            }
        }

        private void ActualizarImagenDelBoton(Button boton, Image imagenOriginal, Image nuevaImagen)
        {
            if (boton.Image != nuevaImagen)
            {
                boton.Image = nuevaImagen;
            }
        }

        private void RestablecerImagen(Button boton)
        {
           //Arreglar el restablecer imagen 
        }

        private async void CambiarImagenTemporal(Button boton, Image nuevaImagen, Image imagenOriginal, int delayMs = 300)
        {
            boton.Image = nuevaImagen;
            await Task.Delay(delayMs);
            boton.Image = imagenOriginal;
        }

        private void DeshabilitarBotonesMenu(bool deshabilitar)
        {
            btnComidas.Enabled = !deshabilitar;
            btnBebidas.Enabled = !deshabilitar;
        }

        private void DeshabilitarBotonesAdmin(bool deshabilitar)
        {
            btnProductos.Enabled = !deshabilitar;
            btnClientes.Enabled = !deshabilitar;
            btnProveedores.Enabled = !deshabilitar;
            btnProveedores.Enabled = !deshabilitar;
            btnPedidos.Enabled = !deshabilitar;
        }

        private async void ProcesarBotonCategoria(Button boton, string categoria)
        {
            if (!enTransicionImagen)
            {
                enTransicionImagen = true;
                ActualizarImagenBoton(boton);
                CambiarCategoria(categoria);
                await Task.Delay(300);
                enTransicionImagen = false;
            }
        }

        private void menuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void tsddbSucursales_Click(object sender, EventArgs e)
        {

        }
       
      

       

        private void btnReporte_Click(object sender, EventArgs e)
        {
        }

        private void btnRptProductos_Click(object sender, EventArgs e)
        {
            DataTable dtProductos = new DataTable();

            dtProductos.Columns.Add("ID_Producto", typeof(int));
            dtProductos.Columns.Add("Descripcion", typeof(string));
            dtProductos.Columns.Add("Precio", typeof(decimal));
            dtProductos.Columns.Add("Categoria", typeof(string));
            dtProductos.Columns.Add("IVA", typeof(decimal)); // 
            dtProductos.Columns.Add("Descuento", typeof(decimal));
            dtProductos.Columns.Add("Fecha_Alta", typeof(DateTime));

            try
            {
                string consulta = "SELECT ID_Producto, Descripcion, Precio, Categoria, IVA, Descuento, Fecha_Alta " +
                                  "FROM Productos WHERE Estado = 'Activo'";

                DataTable dt = conexion.ObtenerDatos(consulta);

                foreach (DataRow row in dt.Rows)
                {
                    dtProductos.Rows.Add(
                        row["ID_Producto"],
                        row["Descripcion"],
                        row["Precio"],
                        row["Categoria"],
                        Convert.ToDecimal(row["IVA"]) / 100,
                        row["Descuento"] != DBNull.Value ? Convert.ToDecimal(row["Descuento"]) / 100 : (decimal?)null,
                        row["Fecha_Alta"]
                    );
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos de productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRptClientes_Click(object sender, EventArgs e)
        {
            DataTable dtClientes = new DataTable();

            dtClientes.Columns.Add("Codigo_Cliente", typeof(string));
            dtClientes.Columns.Add("Nombre", typeof(string));
            dtClientes.Columns.Add("Apellido", typeof(string));
            dtClientes.Columns.Add("Cedula", typeof(string));
            dtClientes.Columns.Add("Telefono", typeof(string));
            dtClientes.Columns.Add("Correo", typeof(string));
            dtClientes.Columns.Add("Pais", typeof(string));
            dtClientes.Columns.Add("Direccion", typeof(string));

            try
            {
                string consulta = "SELECT Codigo_Cliente, Nombre, Apellido, Cedula, Telefono, Correo, Pais, Direccion FROM Clientes WHERE Estado = 'Activo'";

                DataTable dt = conexion.ObtenerDatos(consulta);

                foreach (DataRow row in dt.Rows)
                {
                    dtClientes.Rows.Add(
                        row["Codigo_Cliente"],
                        row["Nombre"],
                        row["Apellido"],
                        row["Cedula"],
                        row["Telefono"],
                        row["Correo"],
                        row["Pais"],
                        row["Direccion"]
                    );
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos de clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRptProveedores_Click(object sender, EventArgs e)
        {
            DataTable dtProveedores = new DataTable();

            dtProveedores.Columns.Add("Compania", typeof(string));
            dtProveedores.Columns.Add("Nombre", typeof(string));
            dtProveedores.Columns.Add("Contacto", typeof(string));
            dtProveedores.Columns.Add("Telefono", typeof(string));
            dtProveedores.Columns.Add("Pais", typeof(string));
            dtProveedores.Columns.Add("Direccion", typeof(string));
            try
            {
                string consulta = "SELECT Compania, Nombre, Contacto, Telefono, Pais, Direccion FROM Proveedores WHERE Estado = 'Activo'";
                DataTable dt = conexion.ObtenerDatos(consulta);
                foreach (DataRow row in dt.Rows)
                {
                    dtProveedores.Rows.Add(
                        row["Compania"],
                        row["Nombre"],
                        row["Contacto"],
                        row["Telefono"],
                        row["Pais"],
                        row["Direccion"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos de proveedores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            if (!tmrTransicionReportes.Enabled)
            {
                DeshabilitarBotonesReportes(true);
                CambiarImagen((Button)sender, Properties.Resources.informe_seo_32px, Properties.Resources.informe_seo__1__32px);
                tmrTransicionReportes.Start();
            }
        }

        private void tmrTrasicionReportes_Tick(object sender, EventArgs e)
        {
            if (expandirReportes == false)
            {
                flpReportes.Height += 5;

                if (flpReportes.Height >= 270)
                {
                    tmrTransicionReportes.Stop();
                    expandirReportes = true;

                    DeshabilitarBotonesReportes(false);
                }
            }
            else
            {
                flpReportes.Height -= 5;

                if (flpReportes.Height <= 45)
                {
                    tmrTransicionReportes.Stop();
                    expandirReportes = false;

                    DeshabilitarBotonesReportes(false);
                }
            }
        }

        private void DeshabilitarBotonesReportes(bool deshabilitar)
        {
            btnRptVentas.Enabled = !deshabilitar;
            btnRptProductos.Enabled = !deshabilitar;
            btnRptClientes.Enabled = !deshabilitar;
            btnRptProveedores.Enabled = !deshabilitar;
            btnRptGanancias.Enabled = !deshabilitar;
        }

        private void btnGanancias_Click(object sender, EventArgs e)
        {
        }

        private void flpIzquierdo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlInformacion_Paint(object sender, PaintEventArgs e)
        {

        }

        private void a_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {

        }
    }
}

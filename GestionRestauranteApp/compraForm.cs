using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionRestauranteApp
{
    public partial class compraForm : Form
    {
        private conexionSQL conexion = new conexionSQL();
        private seleccionForm formSeleccionActual = null;
        private int idClienteSeleccionado = 0;

        // Ahora solo: ID_Producto, Cantidad
        private List<Tuple<int, int>> productosConCantidad;
        private int cantidadProductos = 0;
        private decimal total = 0;
        private decimal totalIVA = 0;
        private decimal totalDescuento = 0;
        private decimal totalPagar = 0;

        private string consulta = "";
        SqlParameter[] parametros = null;
        private string tipoPago = "";
        private decimal cambio = 0;

        int idUsuario = loginForm.ID_Usuario;
        bool esAdministrador = loginForm.Es_Administrador;

        public compraForm()
        {
            InitializeComponent();
        }

        public compraForm(List<Tuple<int, int>> productosConCantidad, int cantidadTotalProductos, decimal total, decimal totalIVA, decimal totalDescuento, decimal totalPagar)
        {
            InitializeComponent();
            this.productosConCantidad = productosConCantidad;
            this.cantidadProductos = cantidadTotalProductos;
            this.total = total;
            this.totalIVA = totalIVA;
            this.totalDescuento = totalDescuento;
            this.totalPagar = totalPagar;

            CargarDatosCarrito();
        }

        private void compraForm_Load(object sender, EventArgs e)
        {
            pnlReemplazarTarjeta.Visible = false;
            nudPrecio.Visible = true;
            lblTotalDevolver.Visible = true;
            CargarFormularioSeleccionClientes();
        }

        private void CargarDatosCarrito()
        {
            tipoPago = "Efectivo";
            lblCantidadProductos.Text = cantidadProductos.ToString();
            lblTotalCobrar.Text = totalPagar.ToString("C2");
        }
        private void CargarFormularioSeleccionClientes()
        {
            if (formSeleccionActual != null && !formSeleccionActual.IsDisposed)
            {
                formSeleccionActual.Close();
            }

            formSeleccionActual = new seleccionForm(this);
            formSeleccionActual.Modo = "Clientes";
            formSeleccionActual.TopLevel = false;
            formSeleccionActual.FormBorderStyle = FormBorderStyle.None;
            formSeleccionActual.Dock = DockStyle.Fill;
            formSeleccionActual.Size = pnlReemplazar.ClientSize;

            pnlReemplazar.Controls.Clear();
            pnlReemplazar.Controls.Add(formSeleccionActual);
            formSeleccionActual.Show();
        }

        private void btnPagoEfectivo_Click(object sender, EventArgs e)
        {
            tipoPago = "Efectivo";
            MostrarControlesEfectivo();
        }

        private void btnPagoTarjeta_Click(object sender, EventArgs e)
        {
            tipoPago = "Tarjeta";
            MostrarControlesTarjeta();
        }
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (ValidarStock(productosConCantidad))
            {
                if (formSeleccionActual != null && pnlReemplazar.Controls.Contains(formSeleccionActual))
                {
                    idClienteSeleccionado = formSeleccionActual.ID_Seleccionar;
                }

                if (idClienteSeleccionado == 0)
                {
                    MessageBox.Show("Debe seleccionar un cliente antes de proceder con la compra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (tipoPago == "Efectivo")
                {
                    decimal efectivoIngresado = nudPrecio.Value;
                    cambio = efectivoIngresado - totalPagar;

                    if (cambio < 0)
                    {
                        MessageBox.Show("El efectivo ingresado no es suficiente para completar la compra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    lblTotalDevolver.Text = cambio.ToString("C2");
                    lblTotalDevolver.ForeColor = Color.Green;

                    consulta = "INSERT INTO Ventas (ID_Cliente, Cantidad_Producto, Total, Fecha_Venta) VALUES (@ID_Cliente, @Cantidad, @Total, @Fecha_Venta)";
                    parametros = new SqlParameter[]
                    {
                        new SqlParameter("@ID_Cliente", idClienteSeleccionado),
                        new SqlParameter("@Cantidad", cantidadProductos),
                        new SqlParameter("@Total", totalPagar),
                        new SqlParameter("@Fecha_Venta", DateTime.Now)
                    };

                    try
                    {
                        if (conexion.EjecutarComando(consulta, parametros))
                        {
                            int idVenta = ObtenerUltimoIDVenta();
                            InsertarDetalleVenta(idVenta);
                            ActualizarStock();
                            MessageBox.Show($"Compra realizada con éxito. Su cambio es de {cambio.ToString("C2")}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (chbxImprimirFactura.Checked)
                            {
                                GenerarReciboPDF(productosConCantidad, idVenta);
                            }
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al registrar la compra: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (tipoPago == "Tarjeta")
                {
                    if (!ValidarCamposTarjeta())
                    {
                        return;
                    }

                    consulta = "INSERT INTO Ventas (ID_Cliente, Cantidad_Producto, Total, Fecha_Venta) VALUES (@ID_Cliente, @Cantidad, @Total, @Fecha_Venta)";
                    parametros = new SqlParameter[]
                    {
                        new SqlParameter("@ID_Cliente", idClienteSeleccionado),
                        new SqlParameter("@Cantidad", cantidadProductos),
                        new SqlParameter("@Total", totalPagar),
                        new SqlParameter("@Fecha_Venta", DateTime.Now)
                    };

                    try
                    {
                        if (conexion.EjecutarComando(consulta, parametros))
                        {
                            int idVenta = ObtenerUltimoIDVenta();
                            InsertarDetalleVenta(idVenta);
                            ActualizarStock();
                            MessageBox.Show("Compra realizada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (chbxImprimirFactura.Checked)
                            {
                                GenerarReciboPDF(productosConCantidad, idVenta);
                            }
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al registrar la compra: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void MostrarControlesEfectivo()
        {
            pnlReemplazarTarjeta.Visible = false;
            nudPrecio.Visible = true;
            lblTotalDevolver.Visible = true;
            nudPrecio.Value = 0;
            lblTotalDevolver.Text = "$0,00";
            txtNumTarjeta.Clear();
            txtNombre.Clear();
            txtCedula.Clear();
            txtFechaMes.Clear();
            txtFechaAno.Clear();
            idClienteSeleccionado = 0;
            CargarFormularioSeleccionClientes();
        }

        private void MostrarControlesTarjeta()
        {
            pnlReemplazarTarjeta.Visible = true;
            nudPrecio.Visible = false;
            lblTotalDevolver.Visible = false;
            nudPrecio.Value = 0;
            lblTotalDevolver.Text = "$0,00";
            txtNumTarjeta.Clear();
            txtNombre.Clear();
            txtCedula.Clear();
            txtFechaMes.Clear();
            txtFechaAno.Clear();
            idClienteSeleccionado = 0;
            CargarFormularioSeleccionClientes();
        }

        private void GenerarReciboPDF(List<Tuple<int, int>> productos, int idVenta)
        {
            try
            {
                int idEmpresa = 1;
                var infoEmpresa = ObtenerInformacionEmpresa(idEmpresa);
                string nombreEmpresa = infoEmpresa.nombreEmpresa;
                string direccion = infoEmpresa.direccion;
                string telefono = infoEmpresa.telefono;
                string correo = infoEmpresa.correo;

                PrintDocument printDocument = new PrintDocument();
                printDocument.PrintPage += (sender, e) =>
                {
                    Font font = new Font("Courier New", 10);
                    float yPos = 10;
                    int leftMargin = e.MarginBounds.Left;

                    StringBuilder recibo = new StringBuilder();
                    recibo.AppendLine("*********** TICKET ***********");
                    recibo.AppendLine($"Empresa: {nombreEmpresa}");
                    recibo.AppendLine($"Dirección: {direccion}");
                    recibo.AppendLine($"Teléfono: {telefono}");
                    recibo.AppendLine($"Correo Eléctronico:");
                    recibo.AppendLine(correo);
                    recibo.AppendLine($"RUC: 1298765432001");
                    recibo.AppendLine($"Fecha : {DateTime.Now:dd/MM/yyyy}");
                    recibo.AppendLine($"Hora : {DateTime.Now:HH:mm:ss}");
                    recibo.AppendLine($"Número de venta:");
                    recibo.AppendLine(idVenta.ToString());
                    recibo.AppendLine("==============================");

                    string nombreCliente = ObtenerNombreCliente(idClienteSeleccionado);
                    string cedulaCliente = ObtenerCedulaCliente(idClienteSeleccionado);
                    recibo.AppendLine($"Cliente: {nombreCliente}");
                    recibo.AppendLine($"Cédula:  {cedulaCliente}");

                    recibo.AppendLine("==============================");
                    recibo.AppendLine($"{"Prod".PadRight(9)}{"Cant".PadRight(6)}{"P/U".PadRight(5)}{"Subtotal".PadRight(0)}");

                    foreach (var producto in productos)
                    {
                        int idProducto = producto.Item1;
                        int cantidad = producto.Item2;
                        string descripcionProducto = ObtenerDescripcionProducto(idProducto);
                        decimal precioProducto = ObtenerPrecioProducto(idProducto);
                        decimal subtotal = cantidad * precioProducto;
                        string indicadorIVA = ObtenerIndicadorIVA(idProducto);
                        string indicadorDescuento = ObtenerIndicadorDescuento(idProducto);

                        int maxDescripcionLength = 6;
                        if (descripcionProducto.Length > maxDescripcionLength)
                        {
                            descripcionProducto = descripcionProducto.Substring(0, maxDescripcionLength) + "...";
                        }

                        int ajusteDescripcion = (cantidad >= 10) ? 10 : 11;
                        int ajusteCantidad = (precioProducto >= 10) ? 3 : 4;
                        int ajustePrecio = (subtotal >= 10) ? 6 : 7;
                        int ajusteSubtotal = (subtotal >= 10) ? 7 : 6;

                        if (precioProducto >= 10) ajustePrecio += 1;
                        if (subtotal >= 100)
                        {
                            ajustePrecio -= 1;
                            ajusteSubtotal += 1;
                        }
                        if (cantidad >= 10) ajusteCantidad += 1;

                        recibo.AppendLine($"{descripcionProducto.PadRight(ajusteDescripcion)}{cantidad.ToString().PadRight(ajusteCantidad)}{precioProducto.ToString("F2").PadRight(ajustePrecio)}{subtotal.ToString("F2").PadRight(ajusteSubtotal)}{indicadorIVA}{indicadorDescuento}");
                    }

                    recibo.AppendLine("==============================");
                    recibo.AppendLine($"TOTAL: {totalPagar.ToString("F2")}");

                    if (tipoPago == "Efectivo")
                    {
                        recibo.AppendLine("==============================");
                        recibo.AppendLine($"Método de Pago: {tipoPago}");
                        recibo.AppendLine($"Pago en efectivo: {nudPrecio.Value.ToString("C2")}");
                        recibo.AppendLine($"Cambio: {cambio.ToString("C2")}");
                    }
                    else if (tipoPago == "Tarjeta")
                    {
                        recibo.AppendLine("==============================");
                        recibo.AppendLine($"Método de Pago: {tipoPago}");
                        recibo.AppendLine($"Pago con tarjeta: {totalPagar.ToString("C2")}");
                    }

                    recibo.AppendLine("==============================");
                    string nombreEmpleado = ObtenerNombre(idUsuario, esAdministrador);
                    recibo.AppendLine($"Le atendió: {nombreEmpleado}");
                    recibo.AppendLine("¡Gracias por su compra!");

                    e.Graphics.DrawString(recibo.ToString(), font, Brushes.Black, leftMargin, yPos);
                };

                PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = printDocument };
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el recibo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void InsertarDetalleVenta(int idVenta)
        {
            foreach (var producto in productosConCantidad)
            {
                int idProducto = producto.Item1;
                int cantidad = producto.Item2;
                decimal precioUnitario = ObtenerPrecioProducto(idProducto);
                decimal subtotal = precioUnitario * cantidad;

                string query = "SELECT IVA, Descuento FROM Productos WHERE ID_Producto = @idProducto";
                SqlParameter[] parametros = new SqlParameter[] { new SqlParameter("@idProducto", idProducto) };
                DataTable dtProducto = conexion.ObtenerDatos(query, parametros);

                if (dtProducto.Rows.Count > 0)
                {
                    DataRow productoRow = dtProducto.Rows[0];

                    decimal iva = Convert.ToDecimal(productoRow["IVA"]);
                    decimal descuento = productoRow["Descuento"] == DBNull.Value ? 0 : Convert.ToDecimal(productoRow["Descuento"]);

                    decimal ivaCalculado = Math.Round(subtotal * (iva / 100m), 2, MidpointRounding.AwayFromZero);
                    decimal descuentoCalculado = Math.Round(subtotal * (descuento / 100m), 2, MidpointRounding.AwayFromZero);

                    decimal totalPagar = subtotal + ivaCalculado - descuentoCalculado;

                    consulta = "INSERT INTO Detalle_Venta (ID_Venta, ID_Producto, Cantidad, Precio_Unitario, IVA, Descuento, Subtotal, Total_Pagar, ID_Empleado) " +
                               "VALUES (@ID_Venta, @ID_Producto, @Cantidad, @Precio_Unitario, @IVA, @Descuento, @Subtotal, @Total_Pagar, @ID_Empleado)";
                    parametros = new SqlParameter[]
                    {
                        new SqlParameter("@ID_Venta", idVenta),
                        new SqlParameter("@ID_Producto", idProducto),
                        new SqlParameter("@Cantidad", cantidad),
                        new SqlParameter("@Precio_Unitario", precioUnitario),
                        new SqlParameter("@IVA", ivaCalculado),
                        new SqlParameter("@Descuento", descuentoCalculado),
                        new SqlParameter("@Subtotal", subtotal),
                        new SqlParameter("@Total_Pagar", totalPagar),
                        new SqlParameter("@ID_Empleado", idUsuario)
                    };

                    conexion.EjecutarComando(consulta, parametros);
                }
            }
        }

        private (string nombreEmpresa, string direccion, string telefono, string correo) ObtenerInformacionEmpresa(int idEmpresa)
        {
            string nombreEmpresa = "", direccion = "", telefono = "", correo = "";
            string consulta = "SELECT Nombre, Direccion, Telefono, Correo FROM Empresa WHERE ID_Empresa = @ID_Empresa";
            SqlParameter[] parametros = {
                new SqlParameter("@ID_Empresa", idEmpresa)
            };

            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);

            if (resultado.Rows.Count > 0)
            {
                nombreEmpresa = resultado.Rows[0]["Nombre"].ToString();
                direccion = resultado.Rows[0]["Direccion"].ToString();
                telefono = resultado.Rows[0]["Telefono"].ToString();
                correo = resultado.Rows[0]["Correo"].ToString();
            }

            return (nombreEmpresa, direccion, telefono, correo);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ActualizarStock()
        {
            foreach (var producto in productosConCantidad)
            {
                int idProducto = producto.Item1;
                int cantidadProducto = producto.Item2;

                consulta = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE ID_Producto = @ID_Producto";

                parametros = new SqlParameter[]
                {
                    new SqlParameter("@Cantidad", cantidadProducto),
                    new SqlParameter("@ID_Producto", idProducto)
                };

                try
                {
                    conexion.EjecutarComando(consulta, parametros);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar el stock del producto ID {idProducto}: {ex.Message}", "Error al actualizar stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private bool ValidarStock(List<Tuple<int, int>> productosConCantidad)
        {
            foreach (var producto in productosConCantidad)
            {
                int idProducto = producto.Item1;
                int cantidadProducto = producto.Item2;

                consulta = "SELECT Stock FROM Productos WHERE ID_Producto = @ID_Producto";
                parametros = new SqlParameter[]
                {
                    new SqlParameter("@ID_Producto", idProducto)
                };

                DataTable resultado = conexion.ObtenerDatos(consulta, parametros);

                if (resultado.Rows.Count > 0)
                {
                    int stockDisponible = Convert.ToInt32(resultado.Rows[0]["Stock"]);

                    if (cantidadProducto > stockDisponible)
                    {
                        MessageBox.Show($"El producto con ID {idProducto} no tiene suficiente stock. Stock disponible: {stockDisponible}", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show($"Producto con ID {idProducto} no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private bool ValidarCamposTarjeta()
        {
            if (string.IsNullOrWhiteSpace(txtNumTarjeta.Text) || txtNumTarjeta.Text.Length != 19)
            {
                MessageBox.Show("El número de tarjeta debe tener 16 dígitos en el formato xxxx xxxx xxxx xxxx.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del propietario de la tarjeta no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCedula.Text) || txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener 10 dígitos en el formato xxxxxxxxxx.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFechaMes.Text) || !int.TryParse(txtFechaMes.Text, out int mes) || mes < 1 || mes > 12)
            {
                MessageBox.Show("El mes de expiración debe ser un número entre 01 y 12.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            int anoActual = DateTime.Now.Year;
            int mesActual = DateTime.Now.Month;

            if (string.IsNullOrWhiteSpace(txtFechaAno.Text) || !int.TryParse(txtFechaAno.Text, out int ano) || ano < anoActual || (ano == anoActual && mes <= mesActual))
            {
                MessageBox.Show($"El año de expiración debe ser mayor o igual a {anoActual} y el mes debe ser mayor al mes actual si el año es {anoActual}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void CalcularCambio()
        {
            decimal efectivoIngresado = nudPrecio.Value;
            decimal cambio = efectivoIngresado - totalPagar;

            lblTotalDevolver.Text = cambio.ToString("C2");

            if (cambio >= 0)
            {
                lblTotalDevolver.ForeColor = Color.Green;
            }
            else
            {
                lblTotalDevolver.ForeColor = Color.Red;
            }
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

        private void nudPrecio_ValueChanged(object sender, EventArgs e)
        {
            CalcularCambio();
        }

        private void txtNumTarjeta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNumTarjeta_TextChanged(object sender, EventArgs e)
        {
            string text = txtNumTarjeta.Text.Replace(" ", "");
            if (text.Length > 16)
            {
                text = text.Substring(0, 16);
            }

            txtNumTarjeta.TextChanged -= txtNumTarjeta_TextChanged;
            txtNumTarjeta.Text = Regex.Replace(text, ".{4}", "$0 ").Trim();
            txtNumTarjeta.SelectionStart = txtNumTarjeta.Text.Length;
            txtNumTarjeta.TextChanged += txtNumTarjeta_TextChanged;
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFechaMes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFechaMes_Leave(object sender, EventArgs e)
        {
            if (int.TryParse(txtFechaMes.Text, out int mes) && mes < 10 && txtFechaMes.Text.Length == 1)
            {
                txtFechaMes.Text = "0" + txtFechaMes.Text;
            }
        }

        private void txtFechaAno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            clienteForm cliente = new clienteForm();
            cliente.Show();
        }

        private void pnlCentro_Paint(object sender, PaintEventArgs e)
        {

        }

        private int ObtenerUltimoIDVenta()
        {
            string consulta = "SELECT MAX(ID_Venta) FROM Ventas";
            DataTable dt = conexion.ObtenerDatos(consulta);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            return 0;
        }

        private string ObtenerNombreCliente(int idCliente)
        {
            string nombreCliente = "";
            string consulta = "SELECT Nombre, Apellido FROM Clientes WHERE ID_Cliente = @ID_Cliente";
            SqlParameter[] parametros = { new SqlParameter("@ID_Cliente", idCliente) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0)
            {
                nombreCliente = resultado.Rows[0]["Nombre"].ToString() + " " + resultado.Rows[0]["Apellido"].ToString();
            }
            return nombreCliente;
        }

        private string ObtenerCedulaCliente(int idCliente)
        {
            string cedulaCliente = "";
            string consulta = "SELECT Cedula FROM Clientes WHERE ID_Cliente = @ID_Cliente";
            SqlParameter[] parametros = { new SqlParameter("@ID_Cliente", idCliente) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0)
            {
                cedulaCliente = resultado.Rows[0]["Cedula"].ToString();
            }
            return cedulaCliente;
        }

        private string ObtenerDescripcionProducto(int idProducto)
        {
            string descripcion = "";
            consulta = "SELECT Descripcion FROM Productos WHERE ID_Producto = @ID_Producto";
            parametros = new SqlParameter[] { new SqlParameter("@ID_Producto", idProducto) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0)
            {
                descripcion = resultado.Rows[0]["Descripcion"].ToString();
            }
            return descripcion;
        }

        private decimal ObtenerPrecioProducto(int idProducto)
        {
            decimal precio = 0;
            consulta = "SELECT Precio FROM Productos WHERE ID_Producto = @ID_Producto";
            parametros = new SqlParameter[] { new SqlParameter("@ID_Producto", idProducto) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0)
            {
                precio = Convert.ToDecimal(resultado.Rows[0]["Precio"]);
            }
            return precio;
        }

        private string ObtenerIndicadorDescuento(int idProducto)
        {
            int? descuento = null;
            string consulta = "SELECT Descuento FROM Productos WHERE ID_Producto = @ID_Producto";
            SqlParameter[] parametros = { new SqlParameter("@ID_Producto", idProducto) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0 && resultado.Rows[0]["Descuento"] != DBNull.Value)
            {
                descuento = Convert.ToInt32(resultado.Rows[0]["Descuento"]);
            }
            return descuento.HasValue && descuento > 0 ? "%" : " ";
        }

        private string ObtenerIndicadorIVA(int idProducto)
        {
            int iva = 0;
            string consulta = "SELECT IVA FROM Productos WHERE ID_Producto = @ID_Producto";
            SqlParameter[] parametros = { new SqlParameter("@ID_Producto", idProducto) };
            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);
            if (resultado.Rows.Count > 0)
            {
                iva = Convert.ToInt32(resultado.Rows[0]["IVA"]);
            }
            return iva > 0 ? "*" : " ";
        }

        private string ObtenerNombre(int idUsuario, bool esAdministrador)
        {
            string nombre = "";
            string consulta;
            SqlParameter[] parametros;

            if (esAdministrador)
            {
                consulta = "SELECT Nombre, Apellido FROM Administradores WHERE ID_Administrador = @ID_Usuario";
                parametros = new SqlParameter[] { new SqlParameter("@ID_Usuario", idUsuario) };
            }
            else
            {
                consulta = "SELECT Nombre, Apellido FROM Empleados WHERE ID_Empleado = @ID_Usuario";
                parametros = new SqlParameter[] { new SqlParameter("@ID_Usuario", idUsuario) };
            }

            DataTable resultado = conexion.ObtenerDatos(consulta, parametros);

            if (resultado.Rows.Count > 0)
            {
                nombre = resultado.Rows[0]["Nombre"].ToString() + " " + resultado.Rows[0]["Apellido"].ToString();
            }

            return nombre;
        }
    }
}

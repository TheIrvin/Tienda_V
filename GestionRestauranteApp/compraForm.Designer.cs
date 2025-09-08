namespace GestionRestauranteApp
{
    partial class compraForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlIzquierdo = new System.Windows.Forms.Panel();
            this.btnRegistrarse = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPagoTarjeta = new System.Windows.Forms.Button();
            this.pnlReemplazar = new System.Windows.Forms.Panel();
            this.lblCantidadProductos = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.pnlCentro = new System.Windows.Forms.Panel();
            this.pnlReemplazarTarjeta = new System.Windows.Forms.Panel();
            this.txtFechaAno = new System.Windows.Forms.TextBox();
            this.txtNumTarjeta = new System.Windows.Forms.TextBox();
            this.lblNumTarjeta = new System.Windows.Forms.Label();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.txtFechaMes = new System.Windows.Forms.TextBox();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.lblTotalDevolver = new System.Windows.Forms.Label();
            this.chbxImprimirFactura = new System.Windows.Forms.CheckBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.lblTotalCobrar = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlIzquierdo.SuspendLayout();
            this.pnlCentro.SuspendLayout();
            this.pnlReemplazarTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlIzquierdo
            // 
            this.pnlIzquierdo.BackColor = System.Drawing.SystemColors.HotTrack;
            this.pnlIzquierdo.Controls.Add(this.btnRegistrarse);
            this.pnlIzquierdo.Controls.Add(this.label1);
            this.pnlIzquierdo.Controls.Add(this.btnPagoTarjeta);
            this.pnlIzquierdo.Controls.Add(this.pnlReemplazar);
            this.pnlIzquierdo.Controls.Add(this.lblCantidadProductos);
            this.pnlIzquierdo.Controls.Add(this.lblTitulo2);
            this.pnlIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.pnlIzquierdo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlIzquierdo.Name = "pnlIzquierdo";
            this.pnlIzquierdo.Size = new System.Drawing.Size(380, 492);
            this.pnlIzquierdo.TabIndex = 0;
            // 
            // btnRegistrarse
            // 
            this.btnRegistrarse.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrarse.Location = new System.Drawing.Point(11, 128);
            this.btnRegistrarse.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegistrarse.Name = "btnRegistrarse";
            this.btnRegistrarse.Size = new System.Drawing.Size(337, 43);
            this.btnRegistrarse.TabIndex = 15;
            this.btnRegistrarse.TabStop = false;
            this.btnRegistrarse.Text = "Registrarse";
            this.btnRegistrarse.UseVisualStyleBackColor = true;
            this.btnRegistrarse.Click += new System.EventHandler(this.btnRegistrarse_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(4, 238);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 37);
            this.label1.TabIndex = 14;
            this.label1.Text = "Usuarios:";
            // 
            // btnPagoTarjeta
            // 
            this.btnPagoTarjeta.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPagoTarjeta.Location = new System.Drawing.Point(11, 182);
            this.btnPagoTarjeta.Margin = new System.Windows.Forms.Padding(4);
            this.btnPagoTarjeta.Name = "btnPagoTarjeta";
            this.btnPagoTarjeta.Size = new System.Drawing.Size(337, 43);
            this.btnPagoTarjeta.TabIndex = 2;
            this.btnPagoTarjeta.TabStop = false;
            this.btnPagoTarjeta.Text = "Pago con Tarjeta";
            this.btnPagoTarjeta.UseVisualStyleBackColor = true;
            this.btnPagoTarjeta.Click += new System.EventHandler(this.btnPagoTarjeta_Click);
            // 
            // pnlReemplazar
            // 
            this.pnlReemplazar.Location = new System.Drawing.Point(4, 279);
            this.pnlReemplazar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlReemplazar.Name = "pnlReemplazar";
            this.pnlReemplazar.Size = new System.Drawing.Size(372, 209);
            this.pnlReemplazar.TabIndex = 13;
            // 
            // lblCantidadProductos
            // 
            this.lblCantidadProductos.AutoSize = true;
            this.lblCantidadProductos.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadProductos.ForeColor = System.Drawing.SystemColors.Control;
            this.lblCantidadProductos.Location = new System.Drawing.Point(285, 73);
            this.lblCantidadProductos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidadProductos.Name = "lblCantidadProductos";
            this.lblCantidadProductos.Size = new System.Drawing.Size(33, 37);
            this.lblCantidadProductos.TabIndex = 1;
            this.lblCantidadProductos.Text = "0";
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.AutoSize = true;
            this.lblTitulo2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitulo2.Location = new System.Drawing.Point(4, 71);
            this.lblTitulo2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(262, 37);
            this.lblTitulo2.TabIndex = 0;
            this.lblTitulo2.Text = "Núm. de Artículos :";
            // 
            // pnlCentro
            // 
            this.pnlCentro.Controls.Add(this.pnlReemplazarTarjeta);
            this.pnlCentro.Controls.Add(this.nudPrecio);
            this.pnlCentro.Controls.Add(this.lblTotalDevolver);
            this.pnlCentro.Controls.Add(this.chbxImprimirFactura);
            this.pnlCentro.Controls.Add(this.btnCancelar);
            this.pnlCentro.Controls.Add(this.btnCobrar);
            this.pnlCentro.Controls.Add(this.lblTotalCobrar);
            this.pnlCentro.Controls.Add(this.lblTitulo);
            this.pnlCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCentro.Location = new System.Drawing.Point(380, 0);
            this.pnlCentro.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCentro.Name = "pnlCentro";
            this.pnlCentro.Size = new System.Drawing.Size(531, 492);
            this.pnlCentro.TabIndex = 1;
            this.pnlCentro.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCentro_Paint);
            // 
            // pnlReemplazarTarjeta
            // 
            this.pnlReemplazarTarjeta.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlReemplazarTarjeta.Controls.Add(this.txtFechaAno);
            this.pnlReemplazarTarjeta.Controls.Add(this.txtNumTarjeta);
            this.pnlReemplazarTarjeta.Controls.Add(this.lblNumTarjeta);
            this.pnlReemplazarTarjeta.Controls.Add(this.txtCedula);
            this.pnlReemplazarTarjeta.Controls.Add(this.lblNombre);
            this.pnlReemplazarTarjeta.Controls.Add(this.txtNombre);
            this.pnlReemplazarTarjeta.Controls.Add(this.lblCedula);
            this.pnlReemplazarTarjeta.Controls.Add(this.lblFecha);
            this.pnlReemplazarTarjeta.Controls.Add(this.txtFechaMes);
            this.pnlReemplazarTarjeta.Location = new System.Drawing.Point(77, 182);
            this.pnlReemplazarTarjeta.Margin = new System.Windows.Forms.Padding(4);
            this.pnlReemplazarTarjeta.Name = "pnlReemplazarTarjeta";
            this.pnlReemplazarTarjeta.Size = new System.Drawing.Size(372, 209);
            this.pnlReemplazarTarjeta.TabIndex = 24;
            // 
            // txtFechaAno
            // 
            this.txtFechaAno.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFechaAno.Location = new System.Drawing.Point(265, 160);
            this.txtFechaAno.Margin = new System.Windows.Forms.Padding(4);
            this.txtFechaAno.MaxLength = 4;
            this.txtFechaAno.Name = "txtFechaAno";
            this.txtFechaAno.Size = new System.Drawing.Size(92, 34);
            this.txtFechaAno.TabIndex = 5;
            this.txtFechaAno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFechaAno_KeyPress);
            // 
            // txtNumTarjeta
            // 
            this.txtNumTarjeta.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumTarjeta.Location = new System.Drawing.Point(13, 32);
            this.txtNumTarjeta.Margin = new System.Windows.Forms.Padding(4);
            this.txtNumTarjeta.MaxLength = 19;
            this.txtNumTarjeta.Name = "txtNumTarjeta";
            this.txtNumTarjeta.Size = new System.Drawing.Size(344, 34);
            this.txtNumTarjeta.TabIndex = 1;
            this.txtNumTarjeta.TextChanged += new System.EventHandler(this.txtNumTarjeta_TextChanged);
            this.txtNumTarjeta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumTarjeta_KeyPress);
            // 
            // lblNumTarjeta
            // 
            this.lblNumTarjeta.AutoSize = true;
            this.lblNumTarjeta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumTarjeta.Location = new System.Drawing.Point(9, 7);
            this.lblNumTarjeta.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumTarjeta.Name = "lblNumTarjeta";
            this.lblNumTarjeta.Size = new System.Drawing.Size(179, 23);
            this.lblNumTarjeta.TabIndex = 15;
            this.lblNumTarjeta.Text = "Número de la Tarjeta";
            // 
            // txtCedula
            // 
            this.txtCedula.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCedula.Location = new System.Drawing.Point(13, 160);
            this.txtCedula.Margin = new System.Windows.Forms.Padding(4);
            this.txtCedula.MaxLength = 10;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(163, 34);
            this.txtCedula.TabIndex = 3;
            this.txtCedula.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCVV_KeyPress);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(9, 71);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(164, 23);
            this.lblNombre.TabIndex = 17;
            this.lblNombre.Text = "Nombre del Titular";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(13, 96);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(344, 34);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombre_KeyPress);
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.Location = new System.Drawing.Point(9, 135);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(88, 23);
            this.lblCedula.TabIndex = 20;
            this.lblCedula.Text = "Cédula ID";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(191, 135);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(168, 23);
            this.lblFecha.TabIndex = 19;
            this.lblFecha.Text = "Fecha de Expiración";
            // 
            // txtFechaMes
            // 
            this.txtFechaMes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFechaMes.Location = new System.Drawing.Point(195, 160);
            this.txtFechaMes.Margin = new System.Windows.Forms.Padding(4);
            this.txtFechaMes.MaxLength = 2;
            this.txtFechaMes.Name = "txtFechaMes";
            this.txtFechaMes.Size = new System.Drawing.Size(61, 34);
            this.txtFechaMes.TabIndex = 4;
            this.txtFechaMes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFechaMes_KeyPress);
            this.txtFechaMes.Leave += new System.EventHandler(this.txtFechaMes_Leave);
            // 
            // nudPrecio
            // 
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Location = new System.Drawing.Point(180, 210);
            this.nudPrecio.Margin = new System.Windows.Forms.Padding(4);
            this.nudPrecio.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(160, 22);
            this.nudPrecio.TabIndex = 0;
            this.nudPrecio.TabStop = false;
            this.nudPrecio.ValueChanged += new System.EventHandler(this.nudPrecio_ValueChanged);
            this.nudPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.nudPrecio_KeyPress);
            // 
            // lblTotalDevolver
            // 
            this.lblTotalDevolver.AutoSize = true;
            this.lblTotalDevolver.Font = new System.Drawing.Font("Courier New", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDevolver.ForeColor = System.Drawing.Color.Red;
            this.lblTotalDevolver.Location = new System.Drawing.Point(169, 266);
            this.lblTotalDevolver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalDevolver.Name = "lblTotalDevolver";
            this.lblTotalDevolver.Size = new System.Drawing.Size(163, 53);
            this.lblTotalDevolver.TabIndex = 23;
            this.lblTotalDevolver.Text = "$0,00";
            // 
            // chbxImprimirFactura
            // 
            this.chbxImprimirFactura.AutoSize = true;
            this.chbxImprimirFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbxImprimirFactura.Location = new System.Drawing.Point(273, 453);
            this.chbxImprimirFactura.Margin = new System.Windows.Forms.Padding(4);
            this.chbxImprimirFactura.Name = "chbxImprimirFactura";
            this.chbxImprimirFactura.Size = new System.Drawing.Size(227, 24);
            this.chbxImprimirFactura.TabIndex = 8;
            this.chbxImprimirFactura.TabStop = false;
            this.chbxImprimirFactura.Text = "Usar impresora de factura";
            this.chbxImprimirFactura.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(272, 399);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(177, 39);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.TabStop = false;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnCobrar
            // 
            this.btnCobrar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCobrar.Location = new System.Drawing.Point(77, 399);
            this.btnCobrar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(177, 39);
            this.btnCobrar.TabIndex = 1;
            this.btnCobrar.TabStop = false;
            this.btnCobrar.Text = "Cobrar";
            this.btnCobrar.UseVisualStyleBackColor = true;
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            // 
            // lblTotalCobrar
            // 
            this.lblTotalCobrar.AutoSize = true;
            this.lblTotalCobrar.Font = new System.Drawing.Font("Courier New", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCobrar.ForeColor = System.Drawing.Color.Lime;
            this.lblTotalCobrar.Location = new System.Drawing.Point(169, 118);
            this.lblTotalCobrar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCobrar.Name = "lblTotalCobrar";
            this.lblTotalCobrar.Size = new System.Drawing.Size(163, 53);
            this.lblTotalCobrar.TabIndex = 2;
            this.lblTotalCobrar.Text = "$0,00";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Courier New", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(192, 77);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(123, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Total ";
            // 
            // compraForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 492);
            this.ControlBox = false;
            this.Controls.Add(this.pnlCentro);
            this.Controls.Add(this.pnlIzquierdo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "compraForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.compraForm_Load);
            this.pnlIzquierdo.ResumeLayout(false);
            this.pnlIzquierdo.PerformLayout();
            this.pnlCentro.ResumeLayout(false);
            this.pnlCentro.PerformLayout();
            this.pnlReemplazarTarjeta.ResumeLayout(false);
            this.pnlReemplazarTarjeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlIzquierdo;
        private System.Windows.Forms.Panel pnlCentro;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblCantidadProductos;
        private System.Windows.Forms.Button btnPagoTarjeta;
        private System.Windows.Forms.Label lblTotalCobrar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.CheckBox chbxImprimirFactura;
        private System.Windows.Forms.Panel pnlReemplazar;
        private System.Windows.Forms.Label lblTotalDevolver;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.Panel pnlReemplazarTarjeta;
        private System.Windows.Forms.TextBox txtNumTarjeta;
        private System.Windows.Forms.Label lblNumTarjeta;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtFechaMes;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox txtFechaAno;
        public System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Button btnRegistrarse;
    }
}
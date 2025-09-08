namespace GestionRestauranteApp
{
    partial class reabastecerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(reabastecerForm));
            this.lblIDProveedor = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.tspMenu = new System.Windows.Forms.ToolStrip();
            this.tsbGuardar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsCancelar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRegistroReabastecimiento = new System.Windows.Forms.Label();
            this.pnlArriba = new System.Windows.Forms.Panel();
            this.txtIDProveedor = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtCompaniaProveedor = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscarProducto = new System.Windows.Forms.Button();
            this.nudCantidadProductoAgregados = new System.Windows.Forms.NumericUpDown();
            this.txtTotalAcumulado = new System.Windows.Forms.TextBox();
            this.lblNumeroProducto = new System.Windows.Forms.Label();
            this.lblTotalAcumulado = new System.Windows.Forms.Label();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.txtCantidadAcumulada = new System.Windows.Forms.TextBox();
            this.lblCantidadAcumulada = new System.Windows.Forms.Label();
            this.dgvMostarPoductos = new System.Windows.Forms.DataGridView();
            this.dgvMostarProvee_ProductosSeleccionar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.tspMenu.SuspendLayout();
            this.pnlArriba.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadProductoAgregados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostarPoductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostarProvee_ProductosSeleccionar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblIDProveedor
            // 
            this.lblIDProveedor.AutoSize = true;
            this.lblIDProveedor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDProveedor.Location = new System.Drawing.Point(16, 150);
            this.lblIDProveedor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIDProveedor.Name = "lblIDProveedor";
            this.lblIDProveedor.Size = new System.Drawing.Size(101, 20);
            this.lblIDProveedor.TabIndex = 80;
            this.lblIDProveedor.Text = "ID Proveedor";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(151, 347);
            this.nudCantidad.Margin = new System.Windows.Forms.Padding(4);
            this.nudCantidad.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(160, 22);
            this.nudCantidad.TabIndex = 3;
            this.nudCantidad.ValueChanged += new System.EventHandler(this.nudCantidad_ValueChanged);
            // 
            // tspMenu
            // 
            this.tspMenu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tspMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tspMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbGuardar,
            this.toolStripSeparator1,
            this.tsCancelar,
            this.toolStripSeparator2});
            this.tspMenu.Location = new System.Drawing.Point(0, 92);
            this.tspMenu.Name = "tspMenu";
            this.tspMenu.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.tspMenu.Size = new System.Drawing.Size(888, 27);
            this.tspMenu.TabIndex = 77;
            this.tspMenu.Text = "toolStrip1";
            // 
            // tsbGuardar
            // 
            this.tsbGuardar.Image = ((System.Drawing.Image)(resources.GetObject("tsbGuardar.Image")));
            this.tsbGuardar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbGuardar.Name = "tsbGuardar";
            this.tsbGuardar.Size = new System.Drawing.Size(90, 24);
            this.tsbGuardar.Text = "Guardar";
            this.tsbGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.tsbGuardar.ToolTipText = "Guardar";
            this.tsbGuardar.Click += new System.EventHandler(this.tsbGuardar_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsCancelar
            // 
            this.tsCancelar.Image = ((System.Drawing.Image)(resources.GetObject("tsCancelar.Image")));
            this.tsCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsCancelar.Name = "tsCancelar";
            this.tsCancelar.Size = new System.Drawing.Size(92, 24);
            this.tsCancelar.Text = "Cancelar";
            this.tsCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.tsCancelar.Click += new System.EventHandler(this.tsCancelar_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // lblRegistroReabastecimiento
            // 
            this.lblRegistroReabastecimiento.AutoSize = true;
            this.lblRegistroReabastecimiento.Font = new System.Drawing.Font("Script MT Bold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegistroReabastecimiento.Location = new System.Drawing.Point(19, 19);
            this.lblRegistroReabastecimiento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegistroReabastecimiento.Name = "lblRegistroReabastecimiento";
            this.lblRegistroReabastecimiento.Size = new System.Drawing.Size(290, 57);
            this.lblRegistroReabastecimiento.TabIndex = 0;
            this.lblRegistroReabastecimiento.Text = "Agregar Stock";
            // 
            // pnlArriba
            // 
            this.pnlArriba.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlArriba.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlArriba.Controls.Add(this.lblRegistroReabastecimiento);
            this.pnlArriba.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArriba.Location = new System.Drawing.Point(0, 0);
            this.pnlArriba.Margin = new System.Windows.Forms.Padding(4);
            this.pnlArriba.Name = "pnlArriba";
            this.pnlArriba.Size = new System.Drawing.Size(888, 92);
            this.pnlArriba.TabIndex = 72;
            this.pnlArriba.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlArriba_Paint);
            // 
            // txtIDProveedor
            // 
            this.txtIDProveedor.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtIDProveedor.Enabled = false;
            this.txtIDProveedor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDProveedor.Location = new System.Drawing.Point(151, 140);
            this.txtIDProveedor.Margin = new System.Windows.Forms.Padding(4);
            this.txtIDProveedor.Name = "txtIDProveedor";
            this.txtIDProveedor.ReadOnly = true;
            this.txtIDProveedor.Size = new System.Drawing.Size(219, 27);
            this.txtIDProveedor.TabIndex = 81;
            this.txtIDProveedor.TabStop = false;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.Location = new System.Drawing.Point(16, 186);
            this.lblDescripcion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(90, 20);
            this.lblDescripcion.TabIndex = 83;
            this.lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(151, 176);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(219, 27);
            this.txtDescripcion.TabIndex = 1;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProveedor.Location = new System.Drawing.Point(16, 222);
            this.lblProveedor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(81, 20);
            this.lblProveedor.TabIndex = 85;
            this.lblProveedor.Text = "Proveedor";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(16, 353);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(71, 20);
            this.lblCantidad.TabIndex = 76;
            this.lblCantidad.Text = "Cantidad";
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotal.Enabled = false;
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(151, 379);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(159, 27);
            this.txtTotal.TabIndex = 89;
            this.txtTotal.TabStop = false;
            this.txtTotal.Text = "0,00";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(16, 389);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(44, 20);
            this.lblTotal.TabIndex = 88;
            this.lblTotal.Text = "Total";
            // 
            // nudPrecio
            // 
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Enabled = false;
            this.nudPrecio.Location = new System.Drawing.Point(151, 315);
            this.nudPrecio.Margin = new System.Windows.Forms.Padding(4);
            this.nudPrecio.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.ReadOnly = true;
            this.nudPrecio.Size = new System.Drawing.Size(160, 22);
            this.nudPrecio.TabIndex = 2;
            this.nudPrecio.ValueChanged += new System.EventHandler(this.nudPrecio_ValueChanged);
            this.nudPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.nudPrecio_KeyPress);
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(16, 321);
            this.lblPrecio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(52, 20);
            this.lblPrecio.TabIndex = 91;
            this.lblPrecio.Text = "Precio";
            // 
            // txtCompaniaProveedor
            // 
            this.txtCompaniaProveedor.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtCompaniaProveedor.Enabled = false;
            this.txtCompaniaProveedor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompaniaProveedor.Location = new System.Drawing.Point(151, 212);
            this.txtCompaniaProveedor.Margin = new System.Windows.Forms.Padding(4);
            this.txtCompaniaProveedor.Name = "txtCompaniaProveedor";
            this.txtCompaniaProveedor.ReadOnly = true;
            this.txtCompaniaProveedor.Size = new System.Drawing.Size(219, 27);
            this.txtCompaniaProveedor.TabIndex = 92;
            this.txtCompaniaProveedor.TabStop = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Location = new System.Drawing.Point(379, 212);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(4);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(39, 28);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "...";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnBuscarProducto
            // 
            this.btnBuscarProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarProducto.Location = new System.Drawing.Point(379, 247);
            this.btnBuscarProducto.Margin = new System.Windows.Forms.Padding(4);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(39, 28);
            this.btnBuscarProducto.TabIndex = 2;
            this.btnBuscarProducto.Text = "...";
            this.btnBuscarProducto.UseVisualStyleBackColor = true;
            this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
            // 
            // nudCantidadProductoAgregados
            // 
            this.nudCantidadProductoAgregados.Enabled = false;
            this.nudCantidadProductoAgregados.Location = new System.Drawing.Point(151, 283);
            this.nudCantidadProductoAgregados.Margin = new System.Windows.Forms.Padding(4);
            this.nudCantidadProductoAgregados.Name = "nudCantidadProductoAgregados";
            this.nudCantidadProductoAgregados.ReadOnly = true;
            this.nudCantidadProductoAgregados.Size = new System.Drawing.Size(160, 22);
            this.nudCantidadProductoAgregados.TabIndex = 118;
            // 
            // txtTotalAcumulado
            // 
            this.txtTotalAcumulado.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotalAcumulado.Enabled = false;
            this.txtTotalAcumulado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAcumulado.Location = new System.Drawing.Point(151, 450);
            this.txtTotalAcumulado.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalAcumulado.Name = "txtTotalAcumulado";
            this.txtTotalAcumulado.ReadOnly = true;
            this.txtTotalAcumulado.Size = new System.Drawing.Size(159, 27);
            this.txtTotalAcumulado.TabIndex = 119;
            this.txtTotalAcumulado.TabStop = false;
            this.txtTotalAcumulado.Text = "0,00";
            // 
            // lblNumeroProducto
            // 
            this.lblNumeroProducto.AutoSize = true;
            this.lblNumeroProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroProducto.Location = new System.Drawing.Point(16, 289);
            this.lblNumeroProducto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumeroProducto.Name = "lblNumeroProducto";
            this.lblNumeroProducto.Size = new System.Drawing.Size(100, 20);
            this.lblNumeroProducto.TabIndex = 120;
            this.lblNumeroProducto.Text = "N. Productos";
            // 
            // lblTotalAcumulado
            // 
            this.lblTotalAcumulado.AutoSize = true;
            this.lblTotalAcumulado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAcumulado.Location = new System.Drawing.Point(16, 460);
            this.lblTotalAcumulado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalAcumulado.Name = "lblTotalAcumulado";
            this.lblTotalAcumulado.Size = new System.Drawing.Size(100, 20);
            this.lblTotalAcumulado.TabIndex = 121;
            this.lblTotalAcumulado.Text = "Total a Pagar";
            // 
            // txtProducto
            // 
            this.txtProducto.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtProducto.Enabled = false;
            this.txtProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProducto.Location = new System.Drawing.Point(151, 247);
            this.txtProducto.Margin = new System.Windows.Forms.Padding(4);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.ReadOnly = true;
            this.txtProducto.Size = new System.Drawing.Size(219, 27);
            this.txtProducto.TabIndex = 124;
            this.txtProducto.TabStop = false;
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(16, 257);
            this.lblProducto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(73, 20);
            this.lblProducto.TabIndex = 125;
            this.lblProducto.Text = "Producto";
            // 
            // txtCantidadAcumulada
            // 
            this.txtCantidadAcumulada.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtCantidadAcumulada.Enabled = false;
            this.txtCantidadAcumulada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidadAcumulada.Location = new System.Drawing.Point(151, 415);
            this.txtCantidadAcumulada.Margin = new System.Windows.Forms.Padding(4);
            this.txtCantidadAcumulada.Name = "txtCantidadAcumulada";
            this.txtCantidadAcumulada.ReadOnly = true;
            this.txtCantidadAcumulada.Size = new System.Drawing.Size(159, 27);
            this.txtCantidadAcumulada.TabIndex = 126;
            this.txtCantidadAcumulada.TabStop = false;
            this.txtCantidadAcumulada.Text = "0";
            // 
            // lblCantidadAcumulada
            // 
            this.lblCantidadAcumulada.AutoSize = true;
            this.lblCantidadAcumulada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadAcumulada.Location = new System.Drawing.Point(16, 425);
            this.lblCantidadAcumulada.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidadAcumulada.Name = "lblCantidadAcumulada";
            this.lblCantidadAcumulada.Size = new System.Drawing.Size(110, 20);
            this.lblCantidadAcumulada.TabIndex = 127;
            this.lblCantidadAcumulada.Text = "Cantidad Total";
            // 
            // dgvMostarPoductos
            // 
            this.dgvMostarPoductos.AllowUserToAddRows = false;
            this.dgvMostarPoductos.AllowUserToDeleteRows = false;
            this.dgvMostarPoductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMostarPoductos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvMostarPoductos.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.dgvMostarPoductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMostarPoductos.Location = new System.Drawing.Point(425, 315);
            this.dgvMostarPoductos.Margin = new System.Windows.Forms.Padding(4);
            this.dgvMostarPoductos.Name = "dgvMostarPoductos";
            this.dgvMostarPoductos.ReadOnly = true;
            this.dgvMostarPoductos.RowHeadersVisible = false;
            this.dgvMostarPoductos.RowHeadersWidth = 51;
            this.dgvMostarPoductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMostarPoductos.Size = new System.Drawing.Size(447, 164);
            this.dgvMostarPoductos.TabIndex = 128;
            // 
            // dgvMostarProvee_ProductosSeleccionar
            // 
            this.dgvMostarProvee_ProductosSeleccionar.AllowUserToAddRows = false;
            this.dgvMostarProvee_ProductosSeleccionar.AllowUserToDeleteRows = false;
            this.dgvMostarProvee_ProductosSeleccionar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMostarProvee_ProductosSeleccionar.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvMostarProvee_ProductosSeleccionar.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.dgvMostarProvee_ProductosSeleccionar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMostarProvee_ProductosSeleccionar.Location = new System.Drawing.Point(425, 123);
            this.dgvMostarProvee_ProductosSeleccionar.Margin = new System.Windows.Forms.Padding(4);
            this.dgvMostarProvee_ProductosSeleccionar.Name = "dgvMostarProvee_ProductosSeleccionar";
            this.dgvMostarProvee_ProductosSeleccionar.ReadOnly = true;
            this.dgvMostarProvee_ProductosSeleccionar.RowHeadersVisible = false;
            this.dgvMostarProvee_ProductosSeleccionar.RowHeadersWidth = 51;
            this.dgvMostarProvee_ProductosSeleccionar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMostarProvee_ProductosSeleccionar.Size = new System.Drawing.Size(447, 164);
            this.dgvMostarProvee_ProductosSeleccionar.TabIndex = 129;
            this.dgvMostarProvee_ProductosSeleccionar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMostarProvee_ProductosSeleccionar_CellClick);
            // 
            // reabastecerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 549);
            this.ControlBox = false;
            this.Controls.Add(this.dgvMostarProvee_ProductosSeleccionar);
            this.Controls.Add(this.dgvMostarPoductos);
            this.Controls.Add(this.lblCantidadAcumulada);
            this.Controls.Add(this.txtCantidadAcumulada);
            this.Controls.Add(this.lblProducto);
            this.Controls.Add(this.txtProducto);
            this.Controls.Add(this.txtTotalAcumulado);
            this.Controls.Add(this.lblTotalAcumulado);
            this.Controls.Add(this.lblNumeroProducto);
            this.Controls.Add(this.nudCantidadProductoAgregados);
            this.Controls.Add(this.btnBuscarProducto);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtCompaniaProveedor);
            this.Controls.Add(this.nudPrecio);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.txtIDProveedor);
            this.Controls.Add(this.lblIDProveedor);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.tspMenu);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.pnlArriba);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "reabastecerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.Load += new System.EventHandler(this.reabastecerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.tspMenu.ResumeLayout(false);
            this.tspMenu.PerformLayout();
            this.pnlArriba.ResumeLayout(false);
            this.pnlArriba.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadProductoAgregados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostarPoductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostarProvee_ProductosSeleccionar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIDProveedor;
        private System.Windows.Forms.ToolStrip tspMenu;
        private System.Windows.Forms.ToolStripButton tsbGuardar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsCancelar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.Label lblRegistroReabastecimiento;
        private System.Windows.Forms.Panel pnlArriba;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Button btnBuscar;
        public System.Windows.Forms.TextBox txtIDProveedor;
        public System.Windows.Forms.TextBox txtCompaniaProveedor;
        private System.Windows.Forms.Button btnBuscarProducto;
        public System.Windows.Forms.NumericUpDown nudPrecio;
        public System.Windows.Forms.NumericUpDown nudCantidadProductoAgregados;
        public System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.TextBox txtTotalAcumulado;
        private System.Windows.Forms.Label lblNumeroProducto;
        private System.Windows.Forms.Label lblTotalAcumulado;
        public System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtCantidadAcumulada;
        private System.Windows.Forms.Label lblCantidadAcumulada;
        private System.Windows.Forms.DataGridView dgvMostarPoductos;
        private System.Windows.Forms.DataGridView dgvMostarProvee_ProductosSeleccionar;
    }
}
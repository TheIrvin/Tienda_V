namespace GestionRestauranteApp
{
    partial class carritoForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnVaciar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.lblMostrarDescuento = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblMostrarIVA = new System.Windows.Forms.Label();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblMostrarTotalPagar = new System.Windows.Forms.Label();
            this.lblTotalPagar = new System.Windows.Forms.Label();
            this.lblMostrarTotal = new System.Windows.Forms.Label();
            this.btnVolver = new System.Windows.Forms.Button();
            this.dgvDetallePedido = new System.Windows.Forms.DataGridView();
            this.ID_PRODUCTO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DESCRIPCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CANTIDAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PRECIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBTOTAL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDecoracion2 = new System.Windows.Forms.Label();
            this.lblDetallePedido = new System.Windows.Forms.Label();
            this.lblMostrarPedido = new System.Windows.Forms.Label();
            this.lblMostarFecha = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblPedido = new System.Windows.Forms.Label();
            this.btnComprar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePedido)).BeginInit();
            this.SuspendLayout();
            // 
            // btnVaciar
            // 
            this.btnVaciar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVaciar.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVaciar.Location = new System.Drawing.Point(904, 298);
            this.btnVaciar.Margin = new System.Windows.Forms.Padding(4);
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(147, 49);
            this.btnVaciar.TabIndex = 3;
            this.btnVaciar.Text = "Vaciar";
            this.btnVaciar.UseVisualStyleBackColor = true;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemover.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemover.Location = new System.Drawing.Point(904, 241);
            this.btnRemover.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(147, 49);
            this.btnRemover.TabIndex = 2;
            this.btnRemover.Text = "Remover";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // lblMostrarDescuento
            // 
            this.lblMostrarDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMostrarDescuento.AutoSize = true;
            this.lblMostrarDescuento.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarDescuento.ForeColor = System.Drawing.Color.Red;
            this.lblMostrarDescuento.Location = new System.Drawing.Point(184, 516);
            this.lblMostrarDescuento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostrarDescuento.Name = "lblMostrarDescuento";
            this.lblMostrarDescuento.Size = new System.Drawing.Size(82, 27);
            this.lblMostrarDescuento.TabIndex = 57;
            this.lblMostrarDescuento.Text = "$0,00";
            // 
            // lblDescuento
            // 
            this.lblDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Location = new System.Drawing.Point(16, 516);
            this.lblDescuento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(152, 27);
            this.lblDescuento.TabIndex = 56;
            this.lblDescuento.Text = "Descuento:";
            // 
            // lblMostrarIVA
            // 
            this.lblMostrarIVA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMostrarIVA.AutoSize = true;
            this.lblMostrarIVA.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarIVA.ForeColor = System.Drawing.Color.Red;
            this.lblMostrarIVA.Location = new System.Drawing.Point(127, 489);
            this.lblMostrarIVA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostrarIVA.Name = "lblMostrarIVA";
            this.lblMostrarIVA.Size = new System.Drawing.Size(82, 27);
            this.lblMostrarIVA.TabIndex = 55;
            this.lblMostrarIVA.Text = "$0,00";
            // 
            // lblIVA
            // 
            this.lblIVA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblIVA.AutoSize = true;
            this.lblIVA.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVA.Location = new System.Drawing.Point(16, 489);
            this.lblIVA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIVA.Name = "lblIVA";
            this.lblIVA.Size = new System.Drawing.Size(68, 27);
            this.lblIVA.TabIndex = 54;
            this.lblIVA.Text = "IVA:";
            // 
            // lblMostrarTotalPagar
            // 
            this.lblMostrarTotalPagar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMostrarTotalPagar.AutoSize = true;
            this.lblMostrarTotalPagar.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarTotalPagar.ForeColor = System.Drawing.Color.Red;
            this.lblMostrarTotalPagar.Location = new System.Drawing.Point(904, 516);
            this.lblMostrarTotalPagar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostrarTotalPagar.Name = "lblMostrarTotalPagar";
            this.lblMostrarTotalPagar.Size = new System.Drawing.Size(82, 27);
            this.lblMostrarTotalPagar.TabIndex = 53;
            this.lblMostrarTotalPagar.Text = "$0,00";
            // 
            // lblTotalPagar
            // 
            this.lblTotalPagar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPagar.AutoSize = true;
            this.lblTotalPagar.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPagar.Location = new System.Drawing.Point(677, 516);
            this.lblTotalPagar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalPagar.Name = "lblTotalPagar";
            this.lblTotalPagar.Size = new System.Drawing.Size(208, 27);
            this.lblTotalPagar.TabIndex = 52;
            this.lblTotalPagar.Text = "Total a Pagar:";
            // 
            // lblMostrarTotal
            // 
            this.lblMostrarTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMostrarTotal.AutoSize = true;
            this.lblMostrarTotal.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarTotal.ForeColor = System.Drawing.Color.Red;
            this.lblMostrarTotal.Location = new System.Drawing.Point(127, 462);
            this.lblMostrarTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostrarTotal.Name = "lblMostrarTotal";
            this.lblMostrarTotal.Size = new System.Drawing.Size(82, 27);
            this.lblMostrarTotal.TabIndex = 51;
            this.lblMostrarTotal.Text = "$0,00";
            // 
            // btnVolver
            // 
            this.btnVolver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVolver.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.Location = new System.Drawing.Point(904, 355);
            this.btnVolver.Margin = new System.Windows.Forms.Padding(4);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(147, 49);
            this.btnVolver.TabIndex = 4;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // dgvDetallePedido
            // 
            this.dgvDetallePedido.AllowUserToAddRows = false;
            this.dgvDetallePedido.AllowUserToDeleteRows = false;
            this.dgvDetallePedido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetallePedido.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetallePedido.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDetallePedido.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvDetallePedido.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetallePedido.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvDetallePedido.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDetallePedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetallePedido.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID_PRODUCTO,
            this.DESCRIPCION,
            this.CANTIDAD,
            this.PRECIO,
            this.SUBTOTAL});
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDetallePedido.DefaultCellStyle = dataGridViewCellStyle16;
            this.dgvDetallePedido.Location = new System.Drawing.Point(16, 164);
            this.dgvDetallePedido.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDetallePedido.Name = "dgvDetallePedido";
            this.dgvDetallePedido.ReadOnly = true;
            this.dgvDetallePedido.RowHeadersVisible = false;
            this.dgvDetallePedido.RowHeadersWidth = 51;
            this.dgvDetallePedido.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetallePedido.Size = new System.Drawing.Size(880, 267);
            this.dgvDetallePedido.TabIndex = 49;
            this.dgvDetallePedido.TabStop = false;
            this.dgvDetallePedido.SelectionChanged += new System.EventHandler(this.dgvDetallePedido_SelectionChanged);
            // 
            // ID_PRODUCTO
            // 
            this.ID_PRODUCTO.DataPropertyName = "id_producto";
            this.ID_PRODUCTO.HeaderText = "ID_PRODUCTO";
            this.ID_PRODUCTO.MinimumWidth = 6;
            this.ID_PRODUCTO.Name = "ID_PRODUCTO";
            this.ID_PRODUCTO.ReadOnly = true;
            this.ID_PRODUCTO.Visible = false;
            // 
            // DESCRIPCION
            // 
            this.DESCRIPCION.DataPropertyName = "descripcion";
            this.DESCRIPCION.FillWeight = 203.0457F;
            this.DESCRIPCION.HeaderText = "DESCRIPCION";
            this.DESCRIPCION.MinimumWidth = 6;
            this.DESCRIPCION.Name = "DESCRIPCION";
            this.DESCRIPCION.ReadOnly = true;
            // 
            // CANTIDAD
            // 
            this.CANTIDAD.DataPropertyName = "cantidad";
            dataGridViewCellStyle13.Format = "N0";
            dataGridViewCellStyle13.NullValue = "0";
            this.CANTIDAD.DefaultCellStyle = dataGridViewCellStyle13;
            this.CANTIDAD.FillWeight = 65.65144F;
            this.CANTIDAD.HeaderText = "CANTIDAD";
            this.CANTIDAD.MinimumWidth = 6;
            this.CANTIDAD.Name = "CANTIDAD";
            this.CANTIDAD.ReadOnly = true;
            // 
            // PRECIO
            // 
            this.PRECIO.DataPropertyName = "precio";
            dataGridViewCellStyle14.Format = "C2";
            dataGridViewCellStyle14.NullValue = "0";
            this.PRECIO.DefaultCellStyle = dataGridViewCellStyle14;
            this.PRECIO.FillWeight = 65.65144F;
            this.PRECIO.HeaderText = "PRECIO";
            this.PRECIO.MinimumWidth = 6;
            this.PRECIO.Name = "PRECIO";
            this.PRECIO.ReadOnly = true;
            // 
            // SUBTOTAL
            // 
            this.SUBTOTAL.DataPropertyName = "subtotal";
            dataGridViewCellStyle15.Format = "C2";
            dataGridViewCellStyle15.NullValue = "0";
            this.SUBTOTAL.DefaultCellStyle = dataGridViewCellStyle15;
            this.SUBTOTAL.FillWeight = 65.65144F;
            this.SUBTOTAL.HeaderText = "SUBTOTAL";
            this.SUBTOTAL.MinimumWidth = 6;
            this.SUBTOTAL.Name = "SUBTOTAL";
            this.SUBTOTAL.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(16, 462);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(96, 27);
            this.lblTotal.TabIndex = 48;
            this.lblTotal.Text = "Total:";
            // 
            // lblDecoracion2
            // 
            this.lblDecoracion2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDecoracion2.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDecoracion2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDecoracion2.Location = new System.Drawing.Point(16, 434);
            this.lblDecoracion2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDecoracion2.Name = "lblDecoracion2";
            this.lblDecoracion2.Size = new System.Drawing.Size(872, 27);
            this.lblDecoracion2.TabIndex = 47;
            this.lblDecoracion2.Text = "---------------------------------------------------------------------------------" +
    "-------------";
            // 
            // lblDetallePedido
            // 
            this.lblDetallePedido.AutoSize = true;
            this.lblDetallePedido.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetallePedido.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDetallePedido.Location = new System.Drawing.Point(518, 106);
            this.lblDetallePedido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetallePedido.Name = "lblDetallePedido";
            this.lblDetallePedido.Size = new System.Drawing.Size(264, 27);
            this.lblDetallePedido.TabIndex = 46;
            this.lblDetallePedido.Text = "Detalle del Pedido";
            // 
            // lblMostrarPedido
            // 
            this.lblMostrarPedido.AutoSize = true;
            this.lblMostrarPedido.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarPedido.ForeColor = System.Drawing.Color.Red;
            this.lblMostrarPedido.Location = new System.Drawing.Point(977, 9);
            this.lblMostrarPedido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostrarPedido.Name = "lblMostrarPedido";
            this.lblMostrarPedido.Size = new System.Drawing.Size(26, 27);
            this.lblMostrarPedido.TabIndex = 44;
            this.lblMostrarPedido.Text = "0";
            this.lblMostrarPedido.Visible = false;
            // 
            // lblMostarFecha
            // 
            this.lblMostarFecha.AutoSize = true;
            this.lblMostarFecha.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostarFecha.Location = new System.Drawing.Point(125, 106);
            this.lblMostarFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMostarFecha.Name = "lblMostarFecha";
            this.lblMostarFecha.Size = new System.Drawing.Size(152, 27);
            this.lblMostarFecha.TabIndex = 43;
            this.lblMostarFecha.Text = "00/00/0000";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(16, 106);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(96, 27);
            this.lblFecha.TabIndex = 42;
            this.lblFecha.Text = "Fecha:";
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPedido.Location = new System.Drawing.Point(838, 9);
            this.lblPedido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(124, 27);
            this.lblPedido.TabIndex = 41;
            this.lblPedido.Text = "Pedido #";
            this.lblPedido.Visible = false;
            // 
            // btnComprar
            // 
            this.btnComprar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnComprar.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComprar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnComprar.Location = new System.Drawing.Point(904, 185);
            this.btnComprar.Margin = new System.Windows.Forms.Padding(4);
            this.btnComprar.Name = "btnComprar";
            this.btnComprar.Size = new System.Drawing.Size(147, 49);
            this.btnComprar.TabIndex = 1;
            this.btnComprar.Text = "Comprar";
            this.btnComprar.UseVisualStyleBackColor = true;
            this.btnComprar.Click += new System.EventHandler(this.btnComprar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe Script", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.MediumSpringGreen;
            this.lblTitulo.Location = new System.Drawing.Point(13, 9);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(216, 55);
            this.lblTitulo.TabIndex = 38;
            this.lblTitulo.Text = "PINGSHOP";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(16, 133);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(872, 27);
            this.label1.TabIndex = 58;
            this.label1.Text = "---------------------------------------------------------------------------------" +
    "-------------";
            // 
            // carritoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnVaciar);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.lblMostrarDescuento);
            this.Controls.Add(this.lblDescuento);
            this.Controls.Add(this.lblMostrarIVA);
            this.Controls.Add(this.lblIVA);
            this.Controls.Add(this.lblMostrarTotalPagar);
            this.Controls.Add(this.lblTotalPagar);
            this.Controls.Add(this.lblMostrarTotal);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.dgvDetallePedido);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblDecoracion2);
            this.Controls.Add(this.lblDetallePedido);
            this.Controls.Add(this.lblMostrarPedido);
            this.Controls.Add(this.lblMostarFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.btnComprar);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "carritoForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.carritoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePedido)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnVaciar;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Label lblMostrarDescuento;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblMostrarIVA;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblMostrarTotalPagar;
        private System.Windows.Forms.Label lblTotalPagar;
        private System.Windows.Forms.Label lblMostrarTotal;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.DataGridView dgvDetallePedido;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDecoracion2;
        private System.Windows.Forms.Label lblDetallePedido;
        private System.Windows.Forms.Label lblMostrarPedido;
        private System.Windows.Forms.Label lblMostarFecha;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPedido;
        private System.Windows.Forms.Button btnComprar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID_PRODUCTO;
        private System.Windows.Forms.DataGridViewTextBoxColumn DESCRIPCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn CANTIDAD;
        private System.Windows.Forms.DataGridViewTextBoxColumn PRECIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn SUBTOTAL;
        private System.Windows.Forms.Label label1;
    }
}
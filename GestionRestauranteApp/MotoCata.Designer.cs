namespace ConsecionarioTecs
{
    partial class items
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelControl = new System.Windows.Forms.Panel();
            this.txtBox_DescripcionMC = new System.Windows.Forms.TextBox();
            this.btnCarrito = new System.Windows.Forms.Button();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.ptbFoto = new System.Windows.Forms.PictureBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.panelControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl
            // 
            this.panelControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl.BackColor = System.Drawing.Color.DodgerBlue;
            this.panelControl.Controls.Add(this.txtBox_DescripcionMC);
            this.panelControl.Controls.Add(this.btnCarrito);
            this.panelControl.Controls.Add(this.lblPrecio);
            this.panelControl.Controls.Add(this.ptbFoto);
            this.panelControl.Controls.Add(this.lblNombre);
            this.panelControl.Location = new System.Drawing.Point(0, 0);
            this.panelControl.Margin = new System.Windows.Forms.Padding(4, 4, 40, 4);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(563, 370);
            this.panelControl.TabIndex = 0;
            this.panelControl.Paint += new System.Windows.Forms.PaintEventHandler(this.panelControl_Paint);
            // 
            // txtBox_DescripcionMC
            // 
            this.txtBox_DescripcionMC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtBox_DescripcionMC.Location = new System.Drawing.Point(283, 117);
            this.txtBox_DescripcionMC.Margin = new System.Windows.Forms.Padding(4);
            this.txtBox_DescripcionMC.Multiline = true;
            this.txtBox_DescripcionMC.Name = "txtBox_DescripcionMC";
            this.txtBox_DescripcionMC.Size = new System.Drawing.Size(268, 144);
            this.txtBox_DescripcionMC.TabIndex = 5;
            // 
            // btnCarrito
            // 
            this.btnCarrito.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCarrito.FlatAppearance.BorderSize = 3;
            this.btnCarrito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarrito.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCarrito.ForeColor = System.Drawing.SystemColors.MenuBar;
            this.btnCarrito.Location = new System.Drawing.Point(283, 294);
            this.btnCarrito.Margin = new System.Windows.Forms.Padding(4);
            this.btnCarrito.Name = "btnCarrito";
            this.btnCarrito.Size = new System.Drawing.Size(269, 57);
            this.btnCarrito.TabIndex = 4;
            this.btnCarrito.Text = "Agregar al Carrito";
            this.btnCarrito.UseVisualStyleBackColor = true;
            this.btnCarrito.Click += new System.EventHandler(this.btnComprar_Click);
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.ForeColor = System.Drawing.SystemColors.Info;
            this.lblPrecio.Location = new System.Drawing.Point(277, 75);
            this.lblPrecio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(75, 24);
            this.lblPrecio.TabIndex = 2;
            this.lblPrecio.Text = "9000$";
            // 
            // ptbFoto
            // 
            this.ptbFoto.Location = new System.Drawing.Point(12, 25);
            this.ptbFoto.Margin = new System.Windows.Forms.Padding(4);
            this.ptbFoto.Name = "ptbFoto";
            this.ptbFoto.Size = new System.Drawing.Size(241, 326);
            this.ptbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ptbFoto.TabIndex = 1;
            this.ptbFoto.TabStop = false;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Stencil", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblNombre.Location = new System.Drawing.Point(277, 25);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(95, 24);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "testear";
            this.lblNombre.Click += new System.EventHandler(this.lblModelo_Click);
            // 
            // items
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "items";
            this.Size = new System.Drawing.Size(563, 370);
            this.panelControl.ResumeLayout(false);
            this.panelControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbFoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.PictureBox ptbFoto;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Button btnCarrito;
        private System.Windows.Forms.TextBox txtBox_DescripcionMC;
        private System.Windows.Forms.Label lblNombre;
    }
}

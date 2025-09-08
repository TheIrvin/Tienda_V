namespace GestionRestauranteApp
{
    partial class seleccionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(seleccionForm));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFiltro = new System.Windows.Forms.ToolStripButton();
            this.tstFiltro = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tslSeleccion = new System.Windows.Forms.ToolStripLabel();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tslTipo = new System.Windows.Forms.ToolStripLabel();
            this.tstCliente = new System.Windows.Forms.ToolStripTextBox();
            this.dgvMostrarInfo = new System.Windows.Forms.DataGridView();
            this.toolStrip1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrarInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.tsbFiltro,
            this.tstFiltro,
            this.toolStripSeparator2,
            this.tslSeleccion});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 5;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbFiltro
            // 
            this.tsbFiltro.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbFiltro.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbFiltro.Image = ((System.Drawing.Image)(resources.GetObject("tsbFiltro.Image")));
            this.tsbFiltro.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbFiltro.Name = "tsbFiltro";
            this.tsbFiltro.Size = new System.Drawing.Size(23, 22);
            this.tsbFiltro.Text = "Filtrar";
            this.tsbFiltro.Click += new System.EventHandler(this.tsbFiltro_Click);
            // 
            // tstFiltro
            // 
            this.tstFiltro.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tstFiltro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tstFiltro.Name = "tstFiltro";
            this.tstFiltro.Size = new System.Drawing.Size(150, 25);
            this.tstFiltro.TextChanged += new System.EventHandler(this.tstFiltro_TextChanged);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tslSeleccion
            // 
            this.tslSeleccion.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslSeleccion.Name = "tslSeleccion";
            this.tslSeleccion.Size = new System.Drawing.Size(70, 22);
            this.tslSeleccion.Text = "Seleccionar:";
            // 
            // toolStrip2
            // 
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator3,
            this.toolStripSeparator4,
            this.tslTipo,
            this.tstCliente});
            this.toolStrip2.Location = new System.Drawing.Point(0, 425);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(800, 25);
            this.toolStrip2.TabIndex = 7;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // tslTipo
            // 
            this.tslTipo.Name = "tslTipo";
            this.tslTipo.Size = new System.Drawing.Size(33, 22);
            this.tslTipo.Text = "Tipo:";
            // 
            // tstCliente
            // 
            this.tstCliente.Enabled = false;
            this.tstCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tstCliente.Name = "tstCliente";
            this.tstCliente.ReadOnly = true;
            this.tstCliente.Size = new System.Drawing.Size(150, 25);
            // 
            // dgvMostrarInfo
            // 
            this.dgvMostrarInfo.AllowUserToAddRows = false;
            this.dgvMostrarInfo.AllowUserToDeleteRows = false;
            this.dgvMostrarInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMostrarInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMostrarInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMostrarInfo.Location = new System.Drawing.Point(0, 25);
            this.dgvMostrarInfo.Name = "dgvMostrarInfo";
            this.dgvMostrarInfo.ReadOnly = true;
            this.dgvMostrarInfo.RowHeadersVisible = false;
            this.dgvMostrarInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMostrarInfo.Size = new System.Drawing.Size(800, 400);
            this.dgvMostrarInfo.TabIndex = 8;
            this.dgvMostrarInfo.TabStop = false;
            this.dgvMostrarInfo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMostrarInfo_CellDoubleClick);
            // 
            // seleccionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.dgvMostrarInfo);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.toolStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "seleccionForm";
            this.Load += new System.EventHandler(this.seleccionForm_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrarInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbFiltro;
        private System.Windows.Forms.ToolStripTextBox tstFiltro;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.DataGridView dgvMostrarInfo;
        private System.Windows.Forms.ToolStripLabel tslSeleccion;
        private System.Windows.Forms.ToolStripLabel tslTipo;
        private System.Windows.Forms.ToolStripTextBox tstCliente;
    }
}
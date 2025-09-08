namespace GestionRestauranteApp
{
    partial class informacionForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(informacionForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvMostrar = new System.Windows.Forms.DataGridView();
            this.COLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COLFOTO = new System.Windows.Forms.DataGridViewImageColumn();
            this.COLDESCRIPCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COLPRECIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COLCANTIDAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COLSELECCIONAR = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.COLCATEGORIA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrar)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMostrar
            // 
            this.dgvMostrar.AllowUserToAddRows = false;
            this.dgvMostrar.AllowUserToDeleteRows = false;
            this.dgvMostrar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMostrar.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvMostrar.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMostrar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMostrar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMostrar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COLID,
            this.COLFOTO,
            this.COLDESCRIPCION,
            this.COLPRECIO,
            this.COLCANTIDAD,
            this.COLSELECCIONAR,
            this.COLCATEGORIA});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMostrar.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvMostrar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMostrar.Location = new System.Drawing.Point(0, 0);
            this.dgvMostrar.Name = "dgvMostrar";
            this.dgvMostrar.RowHeadersVisible = false;
            this.dgvMostrar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMostrar.Size = new System.Drawing.Size(800, 450);
            this.dgvMostrar.TabIndex = 0;
            this.dgvMostrar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMostrar_CellContentClick);
            // 
            // COLID
            // 
            this.COLID.DataPropertyName = "colID";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COLID.DefaultCellStyle = dataGridViewCellStyle2;
            this.COLID.HeaderText = "ID";
            this.COLID.Name = "COLID";
            this.COLID.ReadOnly = true;
            this.COLID.Visible = false;
            // 
            // COLFOTO
            // 
            this.COLFOTO.DataPropertyName = "colFoto";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.NullValue = ((object)(resources.GetObject("dataGridViewCellStyle3.NullValue")));
            this.COLFOTO.DefaultCellStyle = dataGridViewCellStyle3;
            this.COLFOTO.HeaderText = "FOTO";
            this.COLFOTO.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.COLFOTO.Name = "COLFOTO";
            this.COLFOTO.ReadOnly = true;
            this.COLFOTO.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.COLFOTO.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // COLDESCRIPCION
            // 
            this.COLDESCRIPCION.DataPropertyName = "colDescripcion";
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COLDESCRIPCION.DefaultCellStyle = dataGridViewCellStyle4;
            this.COLDESCRIPCION.HeaderText = "DESCRIPCION";
            this.COLDESCRIPCION.Name = "COLDESCRIPCION";
            this.COLDESCRIPCION.ReadOnly = true;
            // 
            // COLPRECIO
            // 
            this.COLPRECIO.DataPropertyName = "colPrecio";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.Format = "C2";
            dataGridViewCellStyle5.NullValue = "0";
            this.COLPRECIO.DefaultCellStyle = dataGridViewCellStyle5;
            this.COLPRECIO.HeaderText = "PRECIO";
            this.COLPRECIO.Name = "COLPRECIO";
            this.COLPRECIO.ReadOnly = true;
            // 
            // COLCANTIDAD
            // 
            this.COLCANTIDAD.DataPropertyName = "colCantidad";
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = "0";
            this.COLCANTIDAD.DefaultCellStyle = dataGridViewCellStyle6;
            this.COLCANTIDAD.HeaderText = "CANTIDAD";
            this.COLCANTIDAD.Name = "COLCANTIDAD";
            // 
            // COLSELECCIONAR
            // 
            this.COLSELECCIONAR.DataPropertyName = "colSeleccionar";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.NullValue = false;
            this.COLSELECCIONAR.DefaultCellStyle = dataGridViewCellStyle7;
            this.COLSELECCIONAR.HeaderText = "SELECCIONAR";
            this.COLSELECCIONAR.Name = "COLSELECCIONAR";
            this.COLSELECCIONAR.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.COLSELECCIONAR.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // COLCATEGORIA
            // 
            this.COLCATEGORIA.DataPropertyName = "colCategoria";
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COLCATEGORIA.DefaultCellStyle = dataGridViewCellStyle8;
            this.COLCATEGORIA.HeaderText = "CATEGORIA";
            this.COLCATEGORIA.Name = "COLCATEGORIA";
            this.COLCATEGORIA.ReadOnly = true;
            // 
            // informacionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.dgvMostrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "informacionForm";
            this.Load += new System.EventHandler(this.informacionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn COLID;
        private System.Windows.Forms.DataGridViewImageColumn COLFOTO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COLDESCRIPCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn COLPRECIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COLCANTIDAD;
        private System.Windows.Forms.DataGridViewCheckBoxColumn COLSELECCIONAR;
        private System.Windows.Forms.DataGridViewTextBoxColumn COLCATEGORIA;
        public System.Windows.Forms.DataGridView dgvMostrar;
    }
}
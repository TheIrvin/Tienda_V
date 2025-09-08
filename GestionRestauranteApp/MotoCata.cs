using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;

namespace ConsecionarioTecs
{
    public partial class items : UserControl
    {
        private int id;     
        public items()
        {
            InitializeComponent();
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Descripcion
        {
            get { return txtBox_DescripcionMC.Text; }
            set { txtBox_DescripcionMC.Text = value; }
        }
        public Image ImgMoto
        {
            get { return ptbFoto.Image; }
            set { ptbFoto.Image = value; }
        }
        public string Modeloname
        {
            get { return lblNombre.Text; }
            set { lblNombre.Text = value; }
        }
        public string precio
        {
            get { return lblPrecio.Text; }
            set { lblPrecio.Text = value; }
        }

        



        private void panelControl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblModelo_Click(object sender, EventArgs e)
        {

        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
           
        }
        public Panel pnl_AbrirCtgEmpld;
       
    }
}

using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    public partial class ExtruderForm : Form
    {
        IProduct product;
        private ExtruderForm()
        {
            InitializeComponent();
        }
        public ExtruderForm(IProduct product):this()
        {
            this.product = product;
        }
        private void btnUp_MouseDown(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.JogVelocity(Directions.NEGATIVE, (double) extruderUpDown.Value);
        }

        private void btnUp_MouseUp(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.Stop();
        }

        private void btnDown_MouseDown(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.JogVelocity(Directions.POSITIVE, (double) extruderUpDown.Value);

        }

        private void btnDown_MouseUp(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.Stop();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            product.ActiveToolHead = ToolheadDropdown.SelectedIndex;
        }

        private void ExtruderForm_Load(object sender, EventArgs e)
        {
            ToolheadDropdown.SelectedIndex = 0;
        }
    }
}

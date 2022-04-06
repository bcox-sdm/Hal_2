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
    public partial class Hse240 : HseBase
    {
        public Hse240()
        {
            InitializeComponent();
        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Hse240_Load(object sender, EventArgs e)
        {
            Subscribe();
        }

        private void Subscribe()
        {
            button1.Click += Button1_Click;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}

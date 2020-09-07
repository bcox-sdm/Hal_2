using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    public partial class Form1 : Form
    {
        string filePath = string.Empty;
        bool connected = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void cbHozzle1_CheckedChanged(object sender, EventArgs e)
        {
            Hozzle1Val.Enabled = cbHozzle1.Checked;
        }

        private void cbHozzle2_CheckedChanged(object sender, EventArgs e)
        {
            Hozzle2Val.Enabled = cbHozzle2.Checked;

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if(connected)
            {
                connected = false;
                btnConnect.Text = "Connect";
            }
            else
            {
                connected = true;
                btnConnect.Text = "Disconnect";
            }

            //enable/disable buttons
            EnableUIButtons();
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            //home T0, T1
        }

        private void btnJog_Click(object sender, EventArgs e)
        {
            //Jog ????
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            //Zero Bed
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            if(openFileDialog1.ShowDialog()== DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);
            }
            lblFile.Text = file;
            btnPrint.Enabled = !string.IsNullOrEmpty(file);
        }
        private void EnableUIButtons()
        {
            //check the status and enable/disable buttons 
            btnHome.Enabled = connected;
            btnJog.Enabled = connected;
            btnZero.Enabled = connected;
            btnPrint.Enabled = !string.IsNullOrEmpty(filePath);

        }
    }
}

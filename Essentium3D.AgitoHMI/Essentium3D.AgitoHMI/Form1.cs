using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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

            product = new DualHeadHSE();
        }

        private void cbHozzle1_CheckedChanged(object sender, EventArgs e)
        {
            Hozzle1Val.Enabled = cbHozzle1.Checked;

            if (cbHozzle1.Checked)
            {
                product.EnableHeater(HSE_HeaterID.H0);
                product.SetHeaterTemp((double)Hozzle1Val.Value, HSE_HeaterID.H0);
            }
            else
            {
                product.DisableHeater(HSE_HeaterID.H0);
            }
            
        }

        private void cbHozzle2_CheckedChanged(object sender, EventArgs e)
        {
            Hozzle2Val.Enabled = cbHozzle2.Checked;

            if (cbHozzle1.Checked)
            {
                product.EnableHeater(HSE_HeaterID.H1);
                product.SetHeaterTemp((double)Hozzle1Val.Value, HSE_HeaterID.H1);
            }
            else
            {
                product.DisableHeater(HSE_HeaterID.H1);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if(connected)
            {
                if (product.IsConnected)
                {
                    product.Disconnect();
                }

                connected = false;
                btnConnect.Text = "Connect";
            }
            else
            {
                product.Connect();
                if (!product.IsConnected)
                {
                    //throw new Exception("Communication Failed");
                    return;
                }
                else
                {
                    product.StartRefreshData(500);
                    product.PrepareMachine();
                    product.CheckSystem();
                }

                connected = true;
                btnConnect.Text = "Disconnect";
            }

            //enable/disable buttons
            EnableUIButtons();
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            product.HomeAll();
            while (product.IsHoming)
            {
                Thread.Sleep(500);
            }
            if (!product.IsHomeSuccessful)
            {
                throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
            }

            product.SetHomePositions(); //Home and SetOffsets
            product.EnableAll();
            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);
        }

        private void btnJog_Click(object sender, EventArgs e)
        {
            //product.ZSpeed = 25;
            //product.XYSpeed = 100;
            product.ToolHeads[0].Z.MoveRelative(Directions.NEGATIVE, 100, 20);
            //product.MoveToPoint(0, 0, 50);
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            product.ToolHeads[0].Z.SetPosition(0);
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            if(openFileDialog1.ShowDialog()== DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);

                product.FileDirectory = Path.GetDirectoryName(filePath);
                product.FileName = file;
            }
            lblFile.Text = file;
            btnPrint.Enabled = !string.IsNullOrEmpty(file);

            
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            product.SetCNCStepMode(ON_OFF.OFF);
            product.SetFeedRateOverride(100);

            product.EnableHeater(HSE_HeaterID.H0);
            product.SetHeaterTemp((double)Hozzle1Val.Value, HSE_HeaterID.H0);
            product.EnableHeater(HSE_HeaterID.H1);
            product.SetHeaterTemp((double)Hozzle2Val.Value, HSE_HeaterID.H1);
            product.StartCNC();

            while (product.IsPrinting)
            {
                Thread.Sleep(500);
            }

            product.DisableHeater(HSE_HeaterID.H0);
            product.DisableHeater(HSE_HeaterID.H1);
            product.StopRefreshData();
        }

        private void EnableUIButtons()
        {
            //check the status and enable/disable buttons 
            btnHome.Enabled = connected;
            btnJog.Enabled = connected;
            btnZero.Enabled = connected;
            btnPrint.Enabled = !string.IsNullOrEmpty(filePath);

        }

        private readonly IProduct product;
    }
}

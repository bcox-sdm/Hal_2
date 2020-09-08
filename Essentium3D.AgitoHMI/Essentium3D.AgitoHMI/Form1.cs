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
        bool heaterEnabled = false;
        HSE_HeaterID selectedToolhead;
        string[] toolheads = new string[] { "Toolhead 1", "Toolhead 2" };

        public Form1()
        {
            InitializeComponent();

            EnableUIButtons();

            product = new DualHeadHSE();

            selectedToolhead = GetSelectedToolhead();

            ToolheadDropdown.DataSource = toolheads;
            ToolheadDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedToolhead = GetSelectedToolhead();
            btnSetHeaterTemp.Enabled = false;
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            
            if (heaterEnabled)
            {
                //product.DisableHeater(selectedHeater);

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                //product.EnableHeater(selectedHeater);

                btnSetHeaterTemp.Enabled = true;
                heaterEnabled = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            product.SetHeaterTemp((double)HozzleSetTemp.Value, selectedToolhead);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if(connected)
            {
                if (product.IsConnected)
                {
                    product.Disconnect();
                    product.StopRefreshData();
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
            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);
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
        }
        
        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            //product.ZSpeed = 25;
            //product.XYSpeed = 100;
            
            product.ToolHeads[ToolheadDropdown.SelectedIndex].X.MoveRelative(Directions.NEGATIVE, Convert.ToDouble(jogRelativeX), 20);
            product.ToolHeads[ToolheadDropdown.SelectedIndex].Y.MoveRelative(Directions.NEGATIVE, Convert.ToDouble(jogRelativeY), 20);
            product.ToolHeads[ToolheadDropdown.SelectedIndex].Z.MoveRelative(Directions.NEGATIVE, Convert.ToDouble(jogRelativeZ), 20);
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            product.MoveToPoint(Convert.ToDouble(jogPointX), Convert.ToDouble(jogPointY), Convert.ToDouble(jogPointZ));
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
            //product.SetHeaterTemp((double)Hozzle1Val.Value, HSE_HeaterID.H0);
            product.EnableHeater(HSE_HeaterID.H1);
            //product.SetHeaterTemp((double)Hozzle2Val.Value, HSE_HeaterID.H1);
            product.StartCNC();

            while (product.IsPrinting)
            {
                Thread.Sleep(500);
            }

            product.DisableHeater(HSE_HeaterID.H0);
            product.DisableHeater(HSE_HeaterID.H1);
        }

        private void EnableUIButtons()
        {
            //check the status and enable/disable buttons 
            btnHome.Enabled = connected;
            btnZero.Enabled = connected;
            btnPrint.Enabled = !string.IsNullOrEmpty(filePath);
            btnEnableHeater.Enabled = connected;
            btnSetHeaterTemp.Enabled = connected;
            ToolheadDropdown.Enabled = connected;
            btnJogRelative.Enabled = connected;
            btnJogToPoint.Enabled = connected;
        }

        private HSE_HeaterID GetSelectedToolhead()
        {
            int SelectedHeaterID = ToolheadDropdown.SelectedIndex;
            HSE_HeaterID returnValue = HSE_HeaterID.H0;

            switch (SelectedHeaterID)
            {
                case 0:
                    returnValue = HSE_HeaterID.H0;
                    break;
                case 1:
                    returnValue = HSE_HeaterID.H1;
                    break;
            }

            return returnValue;
        }

        private readonly IProduct product;

        
    }
}

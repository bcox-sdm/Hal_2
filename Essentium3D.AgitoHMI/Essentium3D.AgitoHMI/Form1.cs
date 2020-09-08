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
        string[] toolheads = new string[] { "Toolhead 1", "Toolhead 2" };

        public Form1()
        {
            InitializeComponent();

            EnableUIButtons();

            product = new DualHeadHSE();

            ToolheadDropdown.DataSource = toolheads;
            ToolheadDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            product.ActiveToolHead = ToolheadDropdown.SelectedIndex;
            btnSetHeaterTemp.Enabled = false;
            btnEnableHeater.Text = "Enable";
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            
            if (heaterEnabled)
            {
                product.DisableHeater();

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                product.EnableHeater();

                btnSetHeaterTemp.Enabled = true;
                heaterEnabled = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            product.SetHeaterTemp((double)HozzleSetTemp.Value);
        }

        private void ToolheadXLimit_Scroll(object sender, EventArgs e)
        {
            LimitValue.Text = ToolheadXLimit.Value.ToString();

            product.ToolHeads[0].X.SetPositionLimits(-5, ToolheadXLimit.Value - 75);
            product.ToolHeads[1].X.SetPositionLimits(ToolheadXLimit.Value + 75, 905);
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

            LimitValue.Text = "0";
            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);

            product.EnableAll();
        }
        
        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            //product.ZSpeed = 25;
            //product.XYSpeed = 100;
            product.MoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            product.MoveToPoint(Convert.ToDouble(jogPointX.Text), Convert.ToDouble(jogPointY.Text), Convert.ToDouble(jogPointZ.Text));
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

            int currentActiveToolhead = product.ActiveToolHead;
            product.ActiveToolHead = 0;
            product.EnableHeater();
            product.ActiveToolHead = 1;
            product.EnableHeater();
            product.ActiveToolHead = currentActiveToolhead;

            product.StartCNC();

            while (product.IsPrinting)
            {
                Thread.Sleep(500);
            }

            currentActiveToolhead = product.ActiveToolHead;
            product.ActiveToolHead = 0;
            product.DisableHeater();
            product.ActiveToolHead = 1;
            product.DisableHeater();
            product.ActiveToolHead = currentActiveToolhead;
        }

        private void EnableUIButtons()
        {
            //check the status and enable/disable buttons 
            btnHome.Enabled = connected;
            btnZero.Enabled = connected;
            btnPrint.Enabled = !string.IsNullOrEmpty(filePath);
            HozzleSetTemp.Enabled = connected;
            btnEnableHeater.Enabled = connected;
            btnSetHeaterTemp.Enabled = connected;
            ToolheadDropdown.Enabled = connected;
            btnJogRelative.Enabled = connected;
            btnJogToPoint.Enabled = connected;
        }

        private readonly IProduct product;

        
    }
}

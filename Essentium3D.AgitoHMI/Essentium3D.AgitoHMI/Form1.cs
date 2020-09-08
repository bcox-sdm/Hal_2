using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    public partial class Form1 : Form
    {
        private string filePath = string.Empty;
        private bool connected = false;
        private bool heaterEnabled = false;
        private string[] toolheads = new string[] { "Toolhead 1", "Toolhead 2" };

        public Form1()
        {
            InitializeComponent();
            Console.SetOut(new ConsoleRedirect(debugText));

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
            Logger.WriteLine("Connecting ...");
            //connect code here
            if (connected)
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
                StartMonitoring();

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
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);

                product.FileDirectory = Path.GetDirectoryName(filePath);
                product.FileName = file;
            }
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

        private void StartMonitoring()
        {
            Thread monThread = new Thread(MonProc);
            monThread.IsBackground = true;
            monThread.Start(product);
        }

        private void MonProc(object prodduct)
        {
            IProduct p = product as IProduct;
            while (p.IsConnected)
            {
                Thread.Sleep(500);
                X0Val.Text = $"{product.ToolHeads[0].X.Position:00.00}";
                Y0Val.Text = $"{product.ToolHeads[0].Y.Position:00.00}";
                Z0Val.Text = $"{product.ToolHeads[0].Z.Position:00.00}";

                X1Val.Text = $"{product.ToolHeads[1].X.Position:00.00}";
                Y1Val.Text = $"{product.ToolHeads[1].Y.Position:00.00}";
                Z1Val.Text = $"{product.ToolHeads[1].Z.Position:00.00}";
            }
        }
    }
}
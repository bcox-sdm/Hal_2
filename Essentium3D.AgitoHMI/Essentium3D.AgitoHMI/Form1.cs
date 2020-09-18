using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.AgitoHMI.Properties;
using Essentium3D.AgitoPrinterMethods;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    public partial class Form1 : Form
    {
        private readonly IProduct _product;
        private readonly PrinterMethods _printerMethods;
        private string filePath = string.Empty;
        private bool connected = false;
        private bool[] heaterEnabled = { false, false };
        private int[] heaterTemps = { 220, 220 };
        private string[] toolheads = new string[] { "Toolhead 0", "Toolhead 1" };


        public Form1()
        {
            InitializeComponent();
            Console.SetOut(new ConsoleRedirect(debugText));

            EnableUIButtons(false);

            _product = new DualHeadHSE();
            _printerMethods = new PrinterMethods(_product);

            ToolheadDropdown.DataSource = toolheads;
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.ActiveToolHead = ToolheadDropdown.SelectedIndex;
            HozzleSetTemp.Value = heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            if (heaterEnabled[ToolheadDropdown.SelectedIndex])
            {
                _printerMethods.Hozzle(false);

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                _printerMethods.Hozzle(true);

                btnSetHeaterTemp.Enabled = true;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            _printerMethods.SetHozzleTargetTemp((double)HozzleSetTemp.Value);
            heaterTemps[ToolheadDropdown.SelectedIndex] = (int)HozzleSetTemp.Value;
        }

        private void ToolheadXLimit_Scroll(object sender, EventArgs e)
        {
            LimitValue.Text = ToolheadXLimit.Value.ToString();

            _product.ToolHeads[0].X.SetPositionLimits(-5, ToolheadXLimit.Value - 75);
            _product.ToolHeads[1].X.SetPositionLimits(ToolheadXLimit.Value + 75, 905);
        }

        private void btnResetLimit_Click(object sender, EventArgs e)
        {
            LimitValue.Text = "Default";

            _product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            _product.ToolHeads[1].X.SetPositionLimits(150, 905);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if (connected)
            {
                Logger.WriteLine("Disconnecting ...");
                if (_product.IsConnected)
                {
                    _product.Disconnect();
                    _product.StopRefreshData();
                }

                connected = false;
                btnConnect.Text = "Connect";
                Logger.WriteLine("Disconnected");
            }
            else
            {
                Logger.WriteLine("Connecting ...");
                _printerMethods.Connect();

                DisableAllHozzles();

                connected = true;
                StartMonitoring();

                btnConnect.Text = "Disconnect";
                Logger.WriteLine("Connected");
            }

            //enable/disable buttons
            EnableUIButtons(connected);
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            EnableUIButtons(false);

            _printerMethods.Home();

            // This can be deleted when we start using the state machine
            await Task.Run(() =>
            {
                while (_product.IsHoming)
                {
                    Thread.Sleep(500);
                }
                if (!_product.IsHomeSuccessful)
                {
                    //throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
                    Logger.WriteLine("Homing Sequence was not successful!");
                    return;
                }
            });

            _product.SetHomePositions(); //Home and SetOffsets

            LimitValue.Text = "Default";
            _product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            _product.ToolHeads[1].X.SetPositionLimits(150, 905);

            _product.EnableAll();
            DisableAllHozzles();

            EnableUIButtons(true);
        }

        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            _product.MoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            _product.MoveToPoint(Convert.ToDouble(jogPointX.Text), Convert.ToDouble(jogPointY.Text), Convert.ToDouble(jogPointZ.Text));
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            _product.ToolHeads[0].Z.SetPosition(0);
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);

                _printerMethods.SelectFile(file, filePath);
            }
            btnPrint.Enabled = !string.IsNullOrEmpty(file);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            EnableUIButtons(false);
            _product.SetCNCStepMode(ON_OFF.OFF);
            _product.SetFeedRateOverride(100);

            int currentActiveToolhead = _product.ActiveToolHead;
            _product.ActiveToolHead = 0;
            _product.EnableHeater();
            _product.ActiveToolHead = 1;
            _product.EnableHeater();
            _product.ActiveToolHead = currentActiveToolhead;

            _product.StartCNC();

            

            //DisableAllHozzles();
            EnableUIButtons(true);
        }

        private void DisableAllHozzles()
        {
            int currentActiveToolhead = _product.ActiveToolHead;
            _printerMethods.SetActiveToolhead(0);
            _printerMethods.Hozzle(false);
            _printerMethods.SetActiveToolhead(1);
            _printerMethods.Hozzle(false);
            _printerMethods.SetActiveToolhead(currentActiveToolhead);

            heaterEnabled[0] = false;
            heaterEnabled[1] = false;
            btnEnableHeater.Text = "Enable";
            btnSetHeaterTemp.Enabled = false;
        }

        private void EnableUIButtons(bool enableDisable)
        {
            //check the status and enable/disable buttons
            btnHome.Enabled = enableDisable;
            btnZero.Enabled = enableDisable;
            btnPrint.Enabled = !string.IsNullOrEmpty(filePath);
            HozzleSetTemp.Enabled = enableDisable;
            btnEnableHeater.Enabled = enableDisable;
            //btnSetHeaterTemp.Enabled = enableDisable;
            ToolheadDropdown.Enabled = enableDisable;
            btnJogRelative.Enabled = enableDisable;
            btnJogToPoint.Enabled = enableDisable;
            btnAutoBedLevel.Enabled = enableDisable;
            btnExtrude.Enabled = enableDisable;
            btnRetract.Enabled = enableDisable;
            ToolheadXLimit.Enabled = enableDisable;
            btnResetLimit.Enabled = enableDisable;
        }

        
        private void StartMonitoring()
        {
            Thread monThread = new Thread(MonProc);
            monThread.IsBackground = true;
            monThread.Start(_product);
        }

        private void MonProc(object prodduct)
        {
            IProduct p = _product as IProduct;
            while (p.IsConnected)
            {
                try
                {
                    if (_product?.ToolHeads?.Count >= 2)
                    {
                        //X1Val.Text = $"{product.ToolHeads[1].X.Position:00.00}";
                        //Y1Val.Text = $"{product.ToolHeads[1].Y.Position:00.00}";
                        //Z1Val.Text = $"{product.ToolHeads[1].Z.Position:00.00}";
                        T1Val.Text = $"{_product.GetHeaterTemp(1):00.00}";

                        //X0Val.Text = $"{product.ToolHeads[0].X.Position:00.00}";
                        //Y0Val.Text = $"{product.ToolHeads[0].Y.Position:00.00}";
                        //Z0Val.Text = $"{product.ToolHeads[0].Z.Position:00.00}";
                        T0Val.Text = $"{_product.GetHeaterTemp(0):00.00}";
                    }
                }
                catch (AgitoException) { }
                catch (Exception /*ex*/) { }
                Thread.Sleep(500);
            }
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            _printerMethods.Abort();
            DisableAllHozzles();
            EnableUIButtons(true);
        }

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            _printerMethods.AutoBedLevel();
            //product.StartTouchRoutine(mre);
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _product.ToolHeads[_product.ActiveToolHead].Extruder.JogVelocity(Directions.NEGATIVE, (double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _product.ToolHeads[_product.ActiveToolHead].Extruder.Stop();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _product.ToolHeads[_product.ActiveToolHead].Extruder.JogVelocity(Directions.POSITIVE, (double)extruderUpDown.Value);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            _product.ToolHeads[_product.ActiveToolHead].Extruder.Stop();
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

       
    }
}
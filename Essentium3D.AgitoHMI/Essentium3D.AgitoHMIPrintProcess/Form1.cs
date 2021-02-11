using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.Enums;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
//using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using System.Diagnostics;

namespace Essentium3D.AgitoHMIPrintProcess
{
    public partial class Form1 : Form
    {
        private readonly IProduct _product;
        private readonly PrintProcess _process;
        private string filePath = string.Empty;
        private bool connected = false;
        private bool[] heaterEnabled = { false, false };
        private int[] heaterTemps = { 220, 220 };
        private string[] toolheads = new string[] { "Toolhead 0", "Toolhead 1" };
        private int oldLength = 0;

        StringBuilder stringBuilder = new StringBuilder();

        public class FormTextWriter : TextWriter
        {
            static StringBuilder sb;
            public FormTextWriter(StringBuilder s)
            {
                sb = s;
            }

            public override void Write(char value)
            {
                Trace.Write(value);
                lock (sb)
                {
                    sb.Append(value);
                }
            }

            public override void Write(string value)
            {
                Trace.WriteLine(value);
                lock (sb)
                {
                    sb.Append(value);
                }
            }

            public override Encoding Encoding
            {
                get { return Encoding.ASCII; }
            }
        }

        public Form1()
        {
            InitializeComponent();
            Console.SetOut(new FormTextWriter(stringBuilder));

            EnableUIButtons(false);

            _product = new DualHeadHSE();
            _process = new PrintProcess(_product);

            ToolheadDropdown.DataSource = toolheads;
        }

        private void consoleDelegate(char value)
        {
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            _process.SetActiveToolHead(ToolheadDropdown.SelectedIndex);

            HozzleSetTemp.Value = heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            if (heaterEnabled[ToolheadDropdown.SelectedIndex])
            {
                _process.Hozzle(false);

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                _process.Hozzle(true);

                btnSetHeaterTemp.Enabled = true;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            _process.SetHozzleTargetTemp((double)HozzleSetTemp.Value);
            heaterTemps[ToolheadDropdown.SelectedIndex] = (int)HozzleSetTemp.Value;
        }

        private void ToolheadXLimit_Scroll(object sender, EventArgs e)
        {
            LimitValue.Text = ToolheadXLimit.Value.ToString();

            _process.SetXPositionLimits(0, -5, ToolheadXLimit.Value - 75);
            _process.SetXPositionLimits(1, ToolheadXLimit.Value + 75, 905);
        }

        private void btnResetLimit_Click(object sender, EventArgs e)
        {
            ResetLimitsHelper();
        }

        private void ResetLimitsHelper()
        {
            LimitValue.Text = "Default";

            _process.SetXPositionLimits(0, -5, 750);
            _process.SetXPositionLimits(1, 150, 905);
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (connected)
            {
                connected = false;

                if (_product.IsConnected)
                {
                    _process.TurnOff();
                }

                btnConnect.Text = "Connect";
                Logger.WriteLine("Disconnected");
            }
            else
            {
                Logger.WriteLine("Connecting ...");
                _process.Connect();

                while (!_product.IsConnected)
                {
                    await Task.Run(() => Thread.Sleep(50));
                }

                DisableAllHozzles();

                connected = true;
                //StartMonitoring();
                statusStripWorker.RunWorkerAsync();

                btnConnect.Text = "Disconnect";
            }

            //enable/disable buttons
            EnableUIButtons(connected);

            HozzleSetTemp.Enabled = connected;
            btnEnableHeater.Enabled = connected;
            btnSetHeaterTemp.Enabled = connected;
            ToolheadDropdown.Enabled = connected;
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            EnableUIButtons(false);

            _process.Home();

            ResetLimitsHelper();

            EnableUIButtons(true);
        }

        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            //_product.MoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));

            //_process.SetJogDistance = (jogRelativeX * jogRelativeX) + (jogRelativeX * jogRelativeX)
            double xDist = double.Parse(jogRelativeX.Text);
            double yDist = double.Parse(jogRelativeY.Text);
            double zDist = double.Parse(jogRelativeZ.Text);

            _process.SetJogZDistance(Math.Abs(zDist));

            if (Math.Abs(xDist) > 0.0)
            {
                _process.SetJogDistance(xDist);
                _process.Jog((int)((xDist >= 0) ? JogDirection.XPlus : JogDirection.XLess), false);
            }

            if (Math.Abs(yDist) > 0.0)
            {
                _process.SetJogDistance(yDist);
                _process.Jog((int)((yDist >= 0) ? JogDirection.YPlus : JogDirection.YLess), false);
            }

            if (Math.Abs(zDist) > 0.0)
            {
                _process.Jog((int)((zDist >= 0) ? JogDirection.BedDown : JogDirection.BedUp), false);
            }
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
                string fileDir = Path.GetDirectoryName(filePath);

                _process.SelectFile(file, fileDir);
            }
            btnPrint.Enabled = !string.IsNullOrEmpty(file);
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            EnableUIButtons(false);
            _product.StepMode = ON_OFF.OFF;
            _product.FeedrateOverride = 100;

            int currentActiveToolhead = _product.ActiveToolHeadId;
            _process.SetActiveToolHead(0);
            _process.Hozzle(true);
            _process.SetActiveToolHead(1);
            _process.Hozzle(true);
            _process.SetActiveToolHead(currentActiveToolhead);

            //await Task.Run(() => _process.Start());

            _process.Start();

            await Task.Run(() =>
            {
                while (_process.CurrentState == MainState.RUNNING)
                {
                    Thread.Sleep(100);
                }
            });

            //DisableAllHozzles();
            EnableUIButtons(true);
        }

        private void DisableAllHozzles()
        {
            int currentActiveToolhead = _product.ActiveToolHeadId;
            _process.SetActiveToolHead(0);
            _process.Hozzle(false);
            _process.SetActiveToolHead(1);
            _process.Hozzle(false);
            _process.SetActiveToolHead(currentActiveToolhead);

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
            //HozzleSetTemp.Enabled = enableDisable;
            //btnEnableHeater.Enabled = enableDisable;
            //btnSetHeaterTemp.Enabled = enableDisable;
            //ToolheadDropdown.Enabled = enableDisable;
            btnJogRelative.Enabled = enableDisable;
            btnJogToPoint.Enabled = enableDisable;
            btnAutoBedLevel.Enabled = enableDisable;
            btnExtrude.Enabled = enableDisable;
            btnRetract.Enabled = enableDisable;
            ToolheadXLimit.Enabled = enableDisable;
            btnResetLimit.Enabled = enableDisable;
        }

        private async void btnAbort_Click(object sender, EventArgs e)
        {
            await Task.Run(() => _process.Abort());
            DisableAllHozzles();
            EnableUIButtons(true);
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            _process.ResetComponents();
        }

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            _process.AutoBedLevel();
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _process.SetJogEVelocity((double)extruderUpDown.Value);
            _process.Jog(14, true);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _process.Jog(14, false);
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _process.SetJogEVelocity((double)extruderUpDown.Value);
            _process.Jog(15, true);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            _process.Jog(15, false);
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void ImageDumpButton_Click(object sender, EventArgs e)
        {
            //var img = _process.GetStatus();
            //File.WriteAllText(@"printerimage.json", JsonConvert.SerializeObject(img, Formatting.Indented));
        }

        private void btnResetErrMsg_Click(object sender, EventArgs e)
        {
            _product.ResetLatchedErrors();
        }

        private void btnUserProgReset_Click(object sender, EventArgs e)
        {
            ((SingleHeadHSE)_product).ResetControllerPrograms();
        }

        private void MonProc(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            IProduct p = _product;
            BackgroundWorker worker = sender as BackgroundWorker;
            while (connected && p.IsConnected)
            {
                worker.ReportProgress(0);
                Thread.Sleep(100);
            }
        }

        private void updateStatusBar(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            IProduct p = _product;

            try
            {
                string sbText = stringBuilder.ToString();

                if (debugText.Text.Length != sbText.Length)
                {
                    string diff = sbText.Substring(debugText.Text.Length);
                    debugText.AppendText(diff);
                    debugText.SelectionStart = debugText.Text.Length;
                    debugText.ScrollToCaret();
                }
            }
            catch
            {
            }

            try
            {
                IStatusHandler status = _product.StatusHandler;
                IToolHeadStatus statusT0 = _product.StatusHandler.ToolHeadStatusList[0];
                IToolHeadStatus statusT1 = _product.StatusHandler.ToolHeadStatusList[1];
                ICNCStatus statusCNC = _product.StatusHandler.CNCStatus;
                IBedStatus statusBed = _product.StatusHandler.BedStatus;
                IMiscStatus miscStatus = _product.StatusHandler.MiscStatus;

                lblState.Text = $"STATE: {_process.CurrentState}";
                
                if (_product?.ToolHeads?.Count >= 2)
                {
                    X0Val.Text = $"{_product.ToolHeads[0].X.Position:00.00}";
                    Y0Val.Text = $"{_product.ToolHeads[0].Y.Position:00.00}";
                    Z0Val.Text = $"{_product.ToolHeads[0].Z.Position:00.00}";
                    T0Val.Text = $"{_product.ToolHeads[0].Heater.GetTemp():00.00}/{_product.ToolHeads[0].Heater.GetSetPoint():00.00} {(ON_OFF)statusT0.HEnable.Value}";

                    X1Val.Text = $"{_product.ToolHeads[1].X.Position:00.00}";
                    Y1Val.Text = $"{_product.ToolHeads[1].Y.Position:00.00}";
                    Z1Val.Text = $"{_product.ToolHeads[1].Z.Position:00.00}";
                    T1Val.Text = $"{_product.GetHeaterTemp(1):00.00}/{_product.GetHeaterSetPoint(1):00.00} {(ON_OFF)statusT1.HEnable.Value}";

                    Touch0Val.Text = $"{_product.ToolHeads[0].TouchSensor.Get()}";
                    Touch1Val.Text = $"{_product.ToolHeads[0].TouchSensor.Get()}";

                    E0Val.Text = $"{statusT0.PositionE.Value}";
                    E1Val.Text = $"{statusT1.PositionE.Value}";
                }
                if (_product.IsPrinting)
                {
                    lblPrintStatus.Text = $"{_product.ReportPrintProgress()} : {_product.PrintProgress:00.00}%";
                }
                else
                {
                    lblPrintStatus.Text = "";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }
        }

        private void btnPausePrint_Click(object sender, EventArgs e)
        {
            _process.Pause();
        }

        private void btnResumePrint_Click(object sender, EventArgs e)
        {
            _process.Resume();
        }

        private void btn_CancelPrint_Click(object sender, EventArgs e)
        {
            _process.Cancel();
        }

        private void btnGoToReady_Click(object sender, EventArgs e)
        {
            _process.EndUtilityMode();
        }
    }
}

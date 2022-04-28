using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
//using Essentium3D.HAL.Builder.Products.Agito.HSE_240NS.Configuration;
using Essentium3D.HAL.Builder.Interfaces;
using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.AgitoHMI
{
    public partial class AgitoTestFormHse240 : Form
    {
        private string filePath = string.Empty;
        private bool connected;
        private bool _UIbuttonsStatus;
        private readonly Hse240Product _product;
        private readonly bool[] heaterEnabled = { false, false };
        private readonly int[] heaterTemps = { 220, 220 };
        private readonly string[] toolheads = new string[] { "Toolhead 0", "Toolhead 1" };
        private readonly string[] calTypes = { "Small", "Large", "Flat", "FlatCalcY" };
        private readonly CalibrationType[] calTypesEnum = { CalibrationType.SmallToolhead, CalibrationType.LargeToolhead, CalibrationType.FlatSensor, CalibrationType.FlatSensorCalcY };
        private readonly ISwapAxisStatus swapAxisStatus;

        private readonly ManualResetEvent _mreEvent = new ManualResetEvent(true);
        readonly StringBuilder stringBuilder = new StringBuilder();
        private string _autofilamentFeederParamsPath = $"{HSEFilePaths240.ESSENTIUM_FOLDER}{HSEFilePaths240.CONFIG_FOLDER}{HSEFileNames240.AUTOFILAMENT_FEEDER_PARAMS}";
        private bool _helpOpen;

        private SerialFanDevice serialFanDevice = new SerialFanDevice();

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

        public string VersionLabel
        {
            get
            {
                if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
                {
                    Version ver = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion;
                    return string.Format("{4}, Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);
                }
                else
                {
                    var ver = Assembly.GetExecutingAssembly().GetName().Version;
                    return string.Format("{4}, Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);
                }
            }
        }

        public AgitoTestFormHse240()
        {
            InitializeComponent();
            Console.SetOut(new FormTextWriter(stringBuilder));

            EnableUIButtons(false);

            try
            {
                _product = DataManager.Instance.Setup<Hse240Product>(new Hse240Product());
                _product.NonCriticalEvent += HAL_EventHandler_NonCriticalEvent;
                _product.CriticalEvent += HAL_EventHandler_CriticalEvent;

                ToolheadDropdown.DataSource = toolheads;
                var materials1 = new List<string>(_product.FilamentSwapSettings.Materials.Keys);
                var materials2 = new List<string>(_product.FilamentSwapSettings.Materials.Keys);
                var materials3 = new List<string>(_product.FilamentSwapSettings.Materials.Keys);
                var materials4 = new List<string>(_product.FilamentSwapSettings.Materials.Keys);

                cbMaterial1.DataSource = materials1;
                cbMaterial2.DataSource = materials2;
                cbMaterial3.DataSource = materials3;
                cbMaterial4.DataSource = materials4;
                T0CalType.DataSource = calTypes.Clone();
                T1CalType.DataSource = calTypes.Clone();

                swapAxisStatus = _product.SwapAxisStatus;
                this.Text = VersionLabel;
                InitializeScreen();
            }
            catch (Exception ex)
            {
                string message = "Please resolve\n" +
                                 $"{ex.Message}\n{ex.InnerException?.Message}";
                string title = $"Loading Exception";
                DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void HAL_EventHandler_NonCriticalEvent(object sender, HAL_EventArgs e)
        {
            string message = $"No Action!\n " +
                $"Please resolve\n" +
                $"LOCATION: {e.Location}\n" +
                $"DESCRIPTION: \n {e.Message}";
            string title = $"Non Critical Event: {e.Event}";
            DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
            if (result == DialogResult.OK)
            {
                _product.ResetLatchedErrors();
            }
        }

        private void HAL_EventHandler_CriticalEvent(object sender, HAL_EventArgs e)
        {
            _product.AbortAll();
            string message = $"MACHINE ABORTED!\n " +
                $"Please resolve and Press Reset Latched Errors\n" +
                $"LOCATION: {e.Location}\n" +
                $"DESCRIPTION: \n {e.Message}";
            string title = $"Critical Event: {e.Event}";

            DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
            if (result == DialogResult.OK)
            {
                _product.ResetLatchedErrors();
            }

        }

        private void InitializeScreen()
        {
            // reference 
            //var startX = _toolHeads[0].Configuration.CalibrationStartPoints[0];
            //var startY = _toolHeads[0].Configuration.CalibrationStartPoints[1];
            //var startZ = _toolHeads[0].Configuration.CalibrationStartPoints[2];

            tbZJogSpeed.Text = $"{_product.UserSettings.ZSpeed}";
            tbXYJogSpeed.Text = $"{_product.UserSettings.XYSpeed}";
            tbXoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[0]}";
            tbYoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[1]}";
            tbZoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[2]}";
            tbHoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[3]}";
            extruderUpDown.Value = (decimal)_product.UserSettings.ESpeed;

            tbAutoT0X.Text = $"{_product.ToolHeads[0].Settings.CalibrationStartPoints[0]:F2}";
            tbAutoT0Y.Text = $"{_product.ToolHeads[0].Settings.CalibrationStartPoints[1]:F2}";
            tbAutoT0Z.Text = $"{_product.ToolHeads[0].Settings.CalibrationStartPoints[2]:F2}";

            tbAutoT1X.Text = $"{_product.ToolHeads[1].Settings.CalibrationStartPoints[0]:F2}";
            tbAutoT1Y.Text = $"{_product.ToolHeads[1].Settings.CalibrationStartPoints[1]:F2}";
            tbAutoT1Z.Text = $"{_product.ToolHeads[1].Settings.CalibrationStartPoints[2]:F2}";

            // Commented out will figure out when we actually work with the UI. AlexiE
            //tbACIncCoarse.Text = $"{_product.CalibrationParameters.CoarseIncrement}";
            //tbACIncFine.Text = $"{_product.CalibrationParameters.FineIncrement}";

            //tbACGridNCoarse.Text = $"{_product.CalibrationParameters.CoastGridN}";
            //tbACGridNFine.Text = $"{_product.CalibrationParameters.FineGridN}";

            //tbACSmallIncCoarse.Text = $"{_product.CalibrationParameters.CoarseIncrementSmall}";
            //tbACSmallIncFine.Text = $"{_product.CalibrationParameters.FineIncrementSmall}";

            //tbACSmallGridNCoarse.Text = $"{_product.CalibrationParameters.CoastGridNSmall}";
            //tbACSmallGridNFine.Text = $"{_product.CalibrationParameters.FineGridNSmall}";

            // reference
            // var refTemp = _product.UserParameters.ToolheadStandbyTemps[_product.ActiveToolHeadId];

            tbAutoMinZ.Text = $"{_product.CalibrationSettings.MinZ:F3}";
            tbCalMinZ.Text = $"{_product.CalibrationSettings.MinZ:F3}";
            tbAutoRefTemp0.Text = $"{_product.UserSettings.ToolheadStandbyTemps[0]:F3}";
            tbAutoRefTemp1.Text = $"{_product.UserSettings.ToolheadStandbyTemps[1]:F3}";

            // Commented out will figure out when we actually work with the UI. AlexiE
            //T0CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == _product.ToolHeads[0].T0CalibrationMethod);
            //T1CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == _product.CalibrationParameters.T1CalibrationMethod);

            tbACFlatInc.Text = $"{_product.CalibrationSettings.FlatIncrement:F3}";
            tbACFlatN.Text = $"{_product.CalibrationSettings.FlatNumberOfPoints}";

            // Initialize canisters materials to what was stored in the canister parameters json
            cbMaterial1.SelectedItem = _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.ONE];
            cbMaterial2.SelectedItem = _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.TWO];
            cbMaterial3.SelectedItem = _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.THREE];
            cbMaterial4.SelectedItem = _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.FOUR];

            EnabelGrinderCntrls(true);
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.ActiveToolHeadId = ToolheadDropdown.SelectedIndex;
            HozzleSetTemp.Value = heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
        }

        private void cbMaterial1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.ONE] = (string)cbMaterial1.SelectedItem;
            _product.AutoFilamentFeederSettings.Save();
        }

        private void cbMaterial2_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.TWO] = (string)cbMaterial2.SelectedItem;
            _product.AutoFilamentFeederSettings.Save();
        }

        private void cbMaterial3_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.THREE] = (string)cbMaterial3.SelectedItem;
            _product.AutoFilamentFeederSettings.Save();
        }

        private void cbMaterial4_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.FOUR] = (string)cbMaterial4.SelectedItem;
            _product.AutoFilamentFeederSettings.Save();
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            if (heaterEnabled[ToolheadDropdown.SelectedIndex])
            {
                _product.ToolHeads[ToolheadDropdown.SelectedIndex].Heater.Disable();

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                _product.ToolHeads[ToolheadDropdown.SelectedIndex].Heater.Enable();
                btnSetHeaterTemp.Enabled = true;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            _product.CurrentToolHead.Heater.SetTemp((double)HozzleSetTemp.Value);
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

                    if (_product is IAgitoProduct)
                    {
                        _product.StopRefreshData();  // I IAgitoProduct is in IHse280. Also this definition is in HSE280iBase but I think should be in a lower class?
                    }
                    else
                    {
                        throw new Exception($"Product is not an agito product.");
                    }
                }

                if (serialFanDevice.IsConnected())
                {
                    serialFanDevice.Disconnect();
                }

                connected = false;
                btnConnect.Text = "Connect";
                //Logger.WriteLine("Disconnected");
            }
            else
            {
                Logger.WriteLine("Connecting ...");

                _product.Connect();

                if (!_product.IsConnected)
                {
                    //throw new Exception("Communication Failed");
                    Logger.WriteLine("Communication Failed - Connect Aborted");
                    return;
                }

                if (_product is IAgitoProduct)
                {
                    _product.StartRefreshData(); // This looks like it has no definition? 
                }
                else
                {
                    throw new Exception($"Product is not an agito product.");
                }

                if (!serialFanDevice.IsConnected())
                {
                    var success = serialFanDevice.AutoConnect();

                    if (success)
                    {
                        /*
                         *  Please default the BV Blower PWM Frequency to 8KHz
                            Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
                            For Part Blower Fans, please default the frequency to 4KHz
                            For BV Light, please default the PWM frequency to 10KHz, and Duty to 50%
                            For Heat Break Fans, it doesn't matter as it is just ON/OFF control
                            Interface Board (HSE 240)

                            Fan 1 (Head 0 (T0) Heat Break Fan) 100%/10000
                            Fan 2 (Head 0 (T0) Part Blower Fan) 100%/4000

                            Fan 3 (Head 1 (T1) Heat Break Fan) 100%/10000
                            Fan 3 (Head 1 (T1) Part Blower Fan) 100%/4000

                            Fan 7 (Left BV DC Blower Fan) 50%/8000
                            Fan 8 (Right BV DC Blower Fan) 50%/8000

                            Lght 1 (Left side BV Light) 50%/10000
                            Lght 2 (Right side BV Light) 50%/10000
                        */
                        List<int> boards = serialFanDevice.BoardDiscovery(2);

                        if (boards[0] != 1)
                        {
                            throw new Exception($"Serial Board Not Found");
                        }

                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan1, 4000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan2, 4000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan3, 4000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan4, 4000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan5, 4000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan6, 4000, 1);

                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Blower1, 8000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Blower2, 8000, 1);

                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.BVLight1, 10000, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.BVLight2, 10000, 1);


                        serialFanDevice.SetPWMChannelDutyCycle(PWMChannel.Fan1, 100, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan2, 0, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan3, 100, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan4, 0, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan5, 0, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Fan6, 0, 1);

                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Blower1, 50, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.Blower2, 50, 1);

                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.BVLight1, 50, 1);
                        serialFanDevice.SetPWMChannelFrequency(PWMChannel.BVLight2, 50, 1);


                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan1, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan2, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan3, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan4, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan5, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan6, false, 1);

                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Blower1, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Blower2, false, 1);

                        serialFanDevice.SetPWMChannelEnable(PWMChannel.BVLight1, false, 1);
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.BVLight2, false, 1);


                        serialFanDevice.SetGlobalEnable(true, 1);

                        Logger.WriteLine("Fan Board Setup");
                    }
                }

                connected = true;

                if (!statusStripWorker.IsBusy)
                {
                    statusStripWorker.RunWorkerAsync();
                }


                // Initialize topo buttons to current topo if disabled or for T0 or T1
                CheckTopoState();
                _product.SetSwapAxisParameters();

                btnConnect.Text = "Disconnect";

                // Initialize the Z offset variables
                //dynamicAdjust = _product.DynamicZOffset;

                _product.DisableEvents |= HSE_Events.EXTRUDER_CURRENT_SATURATION;
                //Logger.WriteLine("Connected");
            }

            //enable/disable buttons
            EnableUIButtons(connected);
        }

        void CheckTopoState()
        {
            //TODO: Add TopoCheck to StatusHandler
            if (_product.IsConnected)
            {
                TopoState currentTopo = _product.TopoEnable;
                if (currentTopo == TopoState.Disabled)
                {
                    rbtnDisableTopo.Checked = true;
                }
                else if (currentTopo == TopoState.Enabled)
                {
                    rbtnEnable_Topo.Checked = true;
                }
                else if (currentTopo == TopoState.Enabled)
                {
                    rbtnEnableT1_Topo.Checked = true;
                }
                else
                    Logger.WriteLine("Error Reading Topo State.");
            }
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            _product.TopoEnable = TopoState.Disabled;

            EnableUIButtons(false);

            await Task.Run(() =>
            {
                _product.HomeAll();
                while (_product.IsHoming)
                {
                    Thread.Sleep(500);
                }
                if (!_product.IsHomeSuccessful)
                {
                    Logger.WriteLine("Homing Sequence was not successful!");
                    return;
                }
            });

            _product.SetHomePositions(); //Home and SetOffsets


            // reset adjustments
            lbTotalAdjustment.Text = "0";

            _product.EnableAll();
            DisableAllHozzles();
            _product.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;

            EnableUIButtons(true);
        }

        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            if (_product.IsMoving)
            {
                Logger.WriteLine("Machine in motion please wait... Terry");
                return;
            }
            try
            {
                _product.ZSpeed = double.Parse(tbZJogSpeed.Text);
                _product.XYSpeed = double.Parse(tbXYJogSpeed.Text);
                _product.GroupMoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            if (_product.IsMoving)
            {
                Logger.WriteLine("Machine in motion please wait... Terry");
                return;
            }
            try
            {
                _product.ZSpeed = double.Parse(tbZJogSpeed.Text);
                _product.XYSpeed = double.Parse(tbXYJogSpeed.Text);
                _product.MoveToPoint(Convert.ToDouble(jogPointX.Text), Convert.ToDouble(jogPointY.Text), Convert.ToDouble(jogPointZ.Text));
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }

        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            // I think the zero z should be in the hal and not on this level so we can have more control of it and its no up to the UI programmer to accidentally forget something. 
            _product.zWasManuallyZeroed = true;

            var z = _product.CurrentToolHead.Z;
            z.Disable();
            //((HSE_240)product).Z2.Disable();
            //((HSE_240)product).Z3.Disable();
            z.SetPosition(0);
            //((HSE_240)product).Z3.Enable();
            //((HSE_240)product).Z2.Enable();
            z.Enable();

            // reset adjustments
            lbTotalAdjustment.Text = "0";
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);

                _product.FileDirectory = Path.GetDirectoryName(filePath);
                _product.FileName = file;
            }
            btnPrint.Enabled = !string.IsNullOrEmpty(file);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Do you have the correct topo selected for this print?", "Topo Status", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                EnableUIButtons(false);
                try
                {
                    _product.ToolHeads[1].Offsets = new double[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text), double.Parse(tbHoffsetT1.Text) };

                }
                catch (Exception ex)
                {
                    Logger.WriteLine("Error on offsets of T1");
                    return;
                }

                _product.StepMode = ON_OFF.OFF;
                _product.FeedrateOverride = 100;

                int currentActiveToolhead = _product.ActiveToolHeadId;
                _product.ActiveToolHeadId = 0;
                _product.ToolHeads[currentActiveToolhead].Heater.Enable();
                _product.ActiveToolHeadId = 1;
                _product.ToolHeads[currentActiveToolhead].Heater.Enable();
                _product.ActiveToolHeadId = currentActiveToolhead;
                _product.PushPrintReadyCansiters();

                Task.Run(() =>
                {
                    if (cbAutoStartStop.Checked)
                        _product.StartDataBack();

                    string runoutMsg = "";
                    bool swapingFilament = false;
                    while (!_product.IsAborted)
                    {
                        if (_product.IsPrintPaused)
                        {
                            _product.RestartCNC();
                        }
                        else
                        {
                            _product.StartCNC();
                        }
                        bool segmentsRemain = true;
                        bool isprinting = _product.IsPrinting;
                        while (isprinting)
                        {
                            try
                            {
                                if (segmentsRemain)
                                {
                                    segmentsRemain = _product.FillBuffer(1000);
                                }

                                if (_product.IsAborted)
                                {
                                    break;
                                }
                                Logger.WriteLine($"{_product.ReportPrintProgress()}");
                                isprinting = _product.IsPrinting;

                                // Use the local runoutMsg variable because each time you
                                // get the GetClearCoreMessage property you erase the message
                                runoutMsg = _product.ClearCoreMessage;
                                if (runoutMsg.Contains("LSR"))
                                {
                                    Console.WriteLine(runoutMsg);
                                    swapingFilament = true;
                                    break;
                                }

                                serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan2, _product.ToolHeadStatusList[0].PartFanEnable.Value == ON_OFF.ON, 1);
                                serialFanDevice.SetPWMChannelDutyCycle(PWMChannel.Fan2, _product.ToolHeadStatusList[0].PartFanDuty.Value, 1);
                                serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan4, _product.ToolHeadStatusList[1].PartFanEnable.Value == ON_OFF.ON, 1);
                                serialFanDevice.SetPWMChannelDutyCycle(PWMChannel.Fan4, _product.ToolHeadStatusList[1].PartFanDuty.Value, 1);

                                Thread.Sleep(_product.CncSettings.PrintLoopPeriod ?? 1000);
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteLine($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                                if (cbAutoStartStop.Checked)
                                    _product.StopDataBack();
                            }
                        }

                        if (swapingFilament)
                        {
                            swapingFilament = false;
                            Pause();
                            bool isSwapSuccessful = _product.InPrintSwap(runoutMsg);
                            if (!isSwapSuccessful)
                            {
                                if (cbAutoStartStop.Checked)
                                    _product.StopDataBack();
                                
                                _product.AbortAll();
                            }
                        }
                        else
                        {
                            if (cbAutoStartStop.Checked)
                                _product.StopDataBack();
                            break;
                        }
                    }

                    _product.CloseGCodeStream(); // This definition is in IHse280iBase and I think should be moved to a lower class. 
                });


                //DisableAllHozzles();
                //EnableUIButtons(true);
            }
        }

        private void Pause()
        {
            _product.IsPrintPaused = true;
            _product.StopCNC();

            bool timedOut = SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 30 * 1000);

            _product.PushPrintState();
            Logger.WriteLine("State Saved");

            // Some sleeps around the stop to settle the motors

            Thread.Sleep(500);

            _product.StopAll();

            if (!timedOut)
            {
                Logger.WriteLine("Motion Wait TimedOut");
                _product?.AbortCNC();
            }

            Thread.Sleep(500);

            Logger.WriteLine($"Paused on: {_product.ReportPrintProgress()}");

            // Park everything after pausing print

            SpinWait.SpinUntil(() => !_product.CurrentToolHead.Z.IsInMotion, 10 * 1000);

            double parkZSpeed = _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed];

            double parkZRelativeMove = _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z] < 5.0 ? 5.0 : _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z];

            _product.ToolHeads[0].Z.MoveRelative(Directions.POSITIVE, parkZRelativeMove, parkZSpeed);

            SpinWait.SpinUntil(() => !_product.ToolHeads[0].Z.IsInMotion, 10 * 1000);

            // Sleep here to settle Z axis if we do a small motion

            Thread.Sleep(500);

            _product.ToolHeads.ForEach(t => t.X.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);

            Thread.Sleep(500);

            _product.ToolHeads.ForEach(t => t.Y.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);

            Thread.Sleep(500);

            // Lower temps last so we don't cool down then drag the print with a stuck hozzle
            _product.ToolHeads[0].Heater.SetTemp(_product.UserSettings.ToolheadStandbyTemps[0]);
            _product.ToolHeads[1].Heater.SetTemp(_product.UserSettings.ToolheadStandbyTemps[1]);
        }

        private void DisableAllHozzles()
        {
            var currentActiveToolhead = _product.ActiveToolHeadId;

            _product.ActiveToolHeadId = 0;
            _product.ToolHeads[currentActiveToolhead].Heater.Disable();
            _product.ActiveToolHeadId = 1;
            _product.ToolHeads[currentActiveToolhead].Heater.Disable();
            _product.ActiveToolHeadId = currentActiveToolhead;

            heaterEnabled[0] = false;
            heaterEnabled[1] = false;
            btnEnableHeater.Text = "Enable";
            btnSetHeaterTemp.Enabled = false;
            ToolheadDropdown.Enabled = true;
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
            btnBedHomeRoughTouch.Enabled = enableDisable;
            btnExtrude.Enabled = enableDisable;
            btnRetract.Enabled = enableDisable;
            ToolheadXLimit.Enabled = false;
            btnResetLimit.Enabled = false;
            btnBedMapping.Enabled = enableDisable;
            rbtnDisableTopo.Enabled = enableDisable;
            rbtnEnable_Topo.Enabled = enableDisable;
            rbtnEnableT0_Topo.Enabled = enableDisable;
            rbtnEnableT1_Topo.Enabled = enableDisable;
            _UIbuttonsStatus = enableDisable;
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            _product.AbortAll();
            _mreEvent.Reset();
            DisableAllHozzles();
            EnableUIButtons(true);
            Logger.WriteLine("Aborted");
        }

        private void btnBedHomeRoughTouch_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                ToolheadDropdown.Invoke((MethodInvoker)delegate
                {
                    ToolheadDropdown.Enabled = false;
                });
                _product.BedHomeRoughTouch();
                ToolheadDropdown.Invoke((MethodInvoker)delegate
                {
                    ToolheadDropdown.Enabled = true;
                });
            });
        }

        private async void btnBedMapping_Click(object sender, EventArgs e)
        {
            await Task.Run(() => _product.BedMapping(_product.ActiveToolHeadId));
        }

        //readonly HSE_240 _product = new HSE_240();
        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _product.ToolHeadRetract((double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _product.ToolHeadStopExtruderPath();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _product.ToolHeadExtrude((double)extruderUpDown.Value);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            _product.ToolHeadStopExtruderPath();
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _product.ResetLatchedErrors();
            Logger.WriteLine("Latched Errors Reset");
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            _product.Recover();
            Logger.WriteLine("Machine Recovered");
        }

        private void btnStartTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();
            (_product).SetToolhead(_product.CurrentToolHead.ID, ToolHeadMode.TOUCH_MODE);
            _product.StartTouchRoutine();
            Logger.WriteLine($"Touch Routine on T{_product.ActiveToolHeadId} started");
            Task t = Task.Run(() =>
            {
                while (_product.IsTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;

                    //Logger.WriteLine($"Sensor: {swapAxisStatus.TouchSensors[(int)_product.CurrentToolHead.ID].Value}");
                    Logger.WriteLine($"Sensor: {_product.CurrentToolHead.TouchSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {_product.GetTouchSample()}");
            });

        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            Logger.WriteLine("Reseting User Programs");
            Task.Run(() =>
            {
                _product.ResetControllerPrograms();
            });
        }

        private void btnUpFirstLayer_Click(object sender, EventArgs e)
        {
            var z = _product.CurrentToolHead.Z;
            z.Disable();
            //((HSE_240)product).Z2.Disable();
            //((HSE_240)product).Z3.Disable();
            z.SetPosition(z.Position + (double)numUDfirstLayer.Value);
            //((HSE_240)product).Z3.Enable();
            //((HSE_240)product).Z2.Enable();
            z.Enable();
            double adj = double.Parse(lbTotalAdjustment.Text);
            lbTotalAdjustment.Text = $"{adj + (double)numUDfirstLayer.Value:F3}";
        }

        private void btnDownFirstLayer_Click(object sender, EventArgs e)
        {

            var z = _product.CurrentToolHead.Z;
            z.Disable();
            //((HSE_240)product).Z2.Disable();
            //((HSE_240)product).Z3.Disable();
            _product.ToolHeads[0].Z.SetPosition(z.Position - (double)numUDfirstLayer.Value);
            //((HSE_240)product).Z3.Enable();
            //((HSE_240)product).Z2.Enable();
            z.Enable();
            double adj = double.Parse(lbTotalAdjustment.Text);
            lbTotalAdjustment.Text = $"{adj - (double)numUDfirstLayer.Value:F3}";
        }

        private void btnSynceEnable_Click(object sender, EventArgs e)
        {
            Logger.WriteLine("SyncAxes Not Available on 240");
        }

        private void btnSyncDisable_Click(object sender, EventArgs e)
        {
            Logger.WriteLine("SyncAxes Not Available on 240");
        }

        private void btnSyncRestart_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteLine("SyncAxes Not Available on 240");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.Message);
            }

        }

        private void btnSyncAbort_Click(object sender, EventArgs e)
        {
            Logger.WriteLine("SyncAxes Not Available on 240");
        }

        private void btnCheckSystem_Click(object sender, EventArgs e)
        {
            try
            {
                _product.CheckSystem();
                Logger.WriteLine("System Checked");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private async void btnPrepareMachine_Enter(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteLine("Preparing Machine...");
                await Task.Run(() =>
                {
                    _product.PrepareMachine();
                });
                Logger.WriteLine("Machine Ready");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnStartDataBack_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StartDataBack();
                Logger.WriteLine("Data Back Started");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnStopDataBack_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StopDataBack();
                Logger.WriteLine("Data Back Stopped");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnOpenDataBack_Click(object sender, EventArgs e)
        {
            try
            {
                _product.OpenDataBack();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void MonProc(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            while (true)
            {
                try
                {
                    worker.ReportProgress(0);
                    Thread.Sleep(Int32.Parse(ConfigurationManager.AppSettings["RefreshRate"]));
                }
                catch (Exception ex)
                {
                    Logger.WriteLine($"Caught Exception in MonProc: {ex} {ex.StackTrace} {ex.InnerException}");
                }
            }
        }

        private void updateStatusBar(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            try
            {
                IToolHeadStatus statusT0 = _product.ToolHeadStatusList[0];
                IToolHeadStatus statusT1 = _product.ToolHeadStatusList[1];
                ICNCStatus statusCNC = _product.CNCStatus;
                // ISyncBedStatus statusBed = _product.SyncBedStatus; // no syncronized bed on 240 may have to change hmi here AlexiE

                //Alarms
                //ISyncAxesAlarms alarmsSyncAxes = _product.SyncAxesAlarms; // no syncronized bed on 240 may have to change hmi here AlexiE
                IToolHeadAlarms alarmsT0 = _product.ToolHeadAlarmsList[0];
                IToolHeadAlarms alarmsT1 = _product.ToolHeadAlarmsList[1];
                IControllerAlarm alarmsController101 = _product.ControllerAlarmList[0];

                string sbText = stringBuilder.ToString();

                if (debugText.Text.Length != sbText.Length)
                {
                    string diff = sbText.Substring(debugText.Text.Length);
                    debugText.AppendText(diff);
                    debugText.SelectionStart = debugText.Text.Length;
                    debugText.ScrollToCaret();
                }

                if (_product?.ToolHeads?.Count >= 2 && _product.IsConnected)
                {
                    X1Val.Text = $@"{statusT1.PositionX.Value}";
                    Y1Val.Text = $@"{statusT1.PositionY.Value}";
                    Z1Val.Text = $@"{statusT1.PositionZ.Value}";
                    E1Val.Text = $@"{statusT1.PositionE.Value:00.00}/{statusT1.ECurrent.Value:00.00}";
                    T1Val.Text = $@"{statusT1.HTemperature.Value}/{statusT1.HTargetTemperature.Value} {(statusT1.HEnable.Value)}";

                    lbX1Home.Text = $@"{statusT1.HomingStatX.Value}";
                    lbY1Home.Text = $@"{statusT1.HomingStatY.Value}";

                    X0Val.Text = $@"{statusT0.PositionX.Value}";
                    Y0Val.Text = $@"{statusT0.PositionY.Value}";
                    Z0Val.Text = $@"{statusT0.PositionZ.Value}";
                    E0Val.Text = $@"{statusT0.PositionE.Value:00.00}/{statusT0.ECurrent.Value:00.00}";
                    T0Val.Text = $@"{statusT0.HTemperature.Value}/{statusT0.HTargetTemperature.Value} {(statusT0.HEnable.Value)}";

                    lbX0Home.Text = $@"{statusT0.HomingStatX.Value}";
                    lbY0Home.Text = $@"{statusT0.HomingStatY.Value}";
                    lbZ1Home.Text = $@"{statusT0.HomingStatZ.Value}";

                    BtnReset.ForeColor = _product.IsAborted ? Color.Red : Color.Black;

                    lbFeedrate.Invoke((MethodInvoker)delegate ()
                    {
                        if (statusCNC.IsPrinting.Value)
                        {
                            string speed;

                            if (statusCNC.FIFOInvolvedAxes.Value == (int)CNCMemberAxes.C)
                                speed = "0";
                            else
                                speed = $@"{statusCNC.FeedRate.Value}";
                            lbFeedrate.Text = speed;
                        }
                        else

                            lbFeedrate.Text = $@"{_product.ToolHeadStatusList[_product.ActiveToolHeadId].Speed.Value}";

                    });

                    lbFeedrateOverride.Invoke((MethodInvoker)delegate ()
                    {
                        lbFeedrateOverride.Text = $@"{statusCNC.FeedRateOverride.Value}";
                    });

                    lbRelay.Invoke((MethodInvoker)delegate ()
                    {
                        lbRelay.Text = $@"{_product.ToolHeadAlarmsList[_product.ActiveToolHeadId].HozzleSafety.Value}";
                    });

                    //Sensors
                    //Touch0Val.Text = $@"{swapAxisStatus.TouchSensors[0].Value}"; //$@"{statusT0.TouchSensor.Value}";
                    //Touch1Val.Text = $@"{swapAxisStatus.TouchSensors[1].Value}";
                    Touch0Val.Text = $"{statusT0.TouchSensor.Value}";
                    Touch1Val.Text = $"{statusT1.TouchSensor.Value}";
                    lbCalVal.Text = $@"{_product.CalibrationSensorStatus.Value}";

                    if (statusCNC.IsPrinting.Value)
                    {
                        if (_UIbuttonsStatus)
                            EnableUIButtons(false);
                    }
                    else
                    {
                        if (!_UIbuttonsStatus)
                            EnableUIButtons(true);
                    }
                    // Update topo buttons 
                    // CheckTopoState();
                    //ReadClearCoreMsg();

                    controlHeatbreakFan(statusT0.HTemperature.Value, statusT1.HTemperature.Value);
                }
            }
            catch (AgitoException ex)
            {
                Logger.WriteLine($"Caught AgitoException in Update Loop: {ex} {ex.StackTrace} {ex.InnerException}");
            }
            catch (ArgumentOutOfRangeException)
            {
            }
            catch (Exception ex)
            {

            }
        }

        private void controlHeatbreakFan(double h0Temp, double h1Temp)
        {
            serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan1, h0Temp > 40.0, 1);
            serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan3, h1Temp > 40.0, 1);
        }

        private void tbFeedrateOverride_Scroll(object sender, EventArgs e)
        {
            _product.FeedrateOverride = tbFeedrateOverride.Value;
        }

        private void btnStopCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StopCNC();
                Logger.WriteLine("Stop CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnPauseCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.PauseCNC();
                Logger.WriteLine("Pause CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnResumeCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.ResumeCNC();
                Logger.WriteLine("Resume CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnDoStep_Click(object sender, EventArgs e)
        {
            try
            {
                _product.DoStepCNC();
                Logger.WriteLine("Do Step");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void cbStepMode_CheckedChanged(object sender, EventArgs e)
        {
            if (cbStepMode.Checked == true)
            {
                try
                {
                    _product.StepMode = ON_OFF.ON;
                    Logger.WriteLine("Step Mode Enabled");
                }
                catch (Exception ex)
                {
                    Logger.WriteLine(ex.ToString());
                }
            }
            else
            {
                try
                {
                    _product.StepMode = ON_OFF.OFF;
                    Logger.WriteLine("Step Mode Disabled");
                }
                catch (Exception ex)
                {
                    Logger.WriteLine(ex.ToString());
                }
            }
        }

        private void btnCloseRelay_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteLine($"Closing Relay {_product.CurrentToolHead.Heater.HeaterID}");
                _product.CloseSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnOpenRelay_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteLine($"Opening Relay {_product.CurrentToolHead.Heater.HeaterID}");
                _product.OpenSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnStartCalTouch_Click(object sender, EventArgs e)
        {

            _mreEvent.Set();

            // Disable Topo
            _product.TopoEnable = TopoState.Disabled;

            // Set safe minimum z to bottom trigger
            (_product).CalibrationMinZ = double.Parse(tbCalMinZ.Text);

            _product.StartCalibrationTouchRoutine();
            Logger.WriteLine($"Touch Routine on Calibration Sensor started");
            Task t = Task.Run(() =>
            {
                while (!_product.IsCalibrationTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;
                    Logger.WriteLine($"Sensor: {_product.CalibrationSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {_product.GetCalibrationTouchSample()}");
                Logger.WriteLine($"Source: {_product.GetCalibrationTouchSource()}");
            });
        }

        private void btnStartGridProbe_Click(object sender, EventArgs e)
        {
            var shh = _product;

            Task t = Task.Run(() =>
            {
                try
                {
                    // Disable Topo
                    _product.TopoEnable = TopoState.Disabled;

                    double startX = double.Parse(tbCalStartX.Text);
                    double startY = double.Parse(tbCalStartY.Text);
                    double startZ = double.Parse(tbCalStartZ.Text);

                    double incX = double.Parse(tbCalIncX.Text);
                    double incY = double.Parse(tbCalIncY.Text);

                    int numX = int.Parse(tbCalGridX.Text);
                    int numY = int.Parse(tbCalGridY.Text);

                    int nSamples = int.Parse(tbCalSamples.Text);

                    double minZ = double.Parse(tbCalMinZ.Text);

                    var probeResults = _product.GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), nSamples, minZ,
                                                                                                            dumpToCsv: cbSaveGridCSV.Checked, filenamePrefix: tbCSVPrefix.Text);

                    Console.WriteLine($"Result Matrix:\n{probeResults.ProbeMatrix.ToMatrixString()}");
                }
                catch
                {
                }
            });
        }

        private void btnAutoCal_Click(object sender, EventArgs e)
        {
            try
            {
                _product.TopoEnable = TopoState.Disabled;

                _product.ToolHeads[0].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

                // Commented out will figure out when we actually work with the UI. AlexiE
                //_product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //_product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //_product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //_product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                _product.CalibrationSettings.MinZ = double.Parse(tbAutoMinZ.Text);
                _product.UserSettings.ToolheadStandbyTemps[0] = double.Parse(tbAutoRefTemp0.Text);
                _product.UserSettings.ToolheadStandbyTemps[1] = double.Parse(tbAutoRefTemp1.Text);

                // Commented out will figure out when we actually work with the UI. AlexiE
                //_product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //_product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationSettings.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationSettings.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }

            Task t = Task.Run(_product.OffsetsAutoCalibrationRoutine);
        }

        private void btnSetPartFan_Click(object sender, EventArgs e)
        {
            if (int.TryParse(tbPartFan.Text, out int fanSpeed))
            {
                _product.CurrentToolHead.PartFan.Enable = (fanSpeed > 0); // enable fan when set over 0
                _product.CurrentToolHead.PartFan.DutyCycle = fanSpeed;

                switch (_product.CurrentToolHead.ID)
                {
                    case HSE_ToolHeadID.T0:
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan2, (fanSpeed > 0), 1);
                        serialFanDevice.SetPWMChannelDutyCycle(PWMChannel.Fan2, fanSpeed, 1);
                        break;
                    case HSE_ToolHeadID.T1:
                        serialFanDevice.SetPWMChannelEnable(PWMChannel.Fan4, (fanSpeed > 0), 1);
                        serialFanDevice.SetPWMChannelDutyCycle(PWMChannel.Fan4, fanSpeed, 1);
                        break;
                }
            }
        }

        private void btnSaveCalConfig_Click(object sender, EventArgs e)
        {
            try
            {
                _product.ToolHeads[0].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

                // Commented out will figure out when we actually work with the UI. AlexiE
                //_product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //_product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //_product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //_product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                _product.CalibrationSettings.MinZ = double.Parse(tbAutoMinZ.Text);
                _product.UserSettings.ToolheadStandbyTemps[0] = double.Parse(tbAutoRefTemp0.Text);

                // Commented out will figure out when we actually work with the UI. AlexiE
                //_product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //_product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationSettings.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationSettings.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }

            //(_product.ToolHeads[0].Settings as ToolHead240T0Settings).Save();
            //(_product.ToolHeads[1].Settings as ToolHead240T1Settings).Save();
            //(_product.UserSettings as UserSettings240).Save();
            //(_product.CalibrationSettings as CalibrationSettings240).Save();

            //string machineParamsPath = $"{HSEFilePaths240.ESSENTIUM_FOLDER}{HSEFilePaths240.CONFIG_FOLDER}{HSEFileNames240.CALIBRATION_PARAMS}";
            //File.WriteAllText(machineParamsPath, JsonConvert.SerializeObject(_product.CalibrationSettings, Formatting.Indented));
        }

        private void cbVacuumBed_CheckedChanged(object sender, EventArgs e)
        {

            Logger.WriteLine("Vacuum Bed Not Available on 240");
        }

        private void rbtnDisableTopo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnDisableTopo.Checked)
                _product.TopoEnable = TopoState.Disabled;
        }

        private void rbtnEnable_Topo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnable_Topo.Checked)
                _product.TopoEnable = TopoState.Enabled;
        }
        private void rbtnEnableT0_Topo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableT0_Topo.Checked)
                _product.TopoEnable = TopoState.SetToT0;
        }
        private void rbtnEnableT1_Topo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableT1_Topo.Checked)
                _product.TopoEnable = TopoState.SetToT1;
        }

        //private void btnTriggerDistanceCalibration_Click(object sender, EventArgs e)
        //{
        //    if (product.CalibrationParameters.T0CalibrationMethod != CalibrationType.FlatSensor ||
        //        product.CalibrationParameters.T1CalibrationMethod != CalibrationType.FlatSensor)
        //    {
        //        MessageBox.Show("Trigger Distance Calibration needs FlatSensor calibration to be setup", "ZPrime Calibration", MessageBoxButtons.OK);
        //    }
        //    else
        //    {
        //        Task.Run(() => product.TriggerDistanceCalibration());
        //    }
        //}

        private void btnTriggerDistanceCalibration_Click(object sender, EventArgs e)
        {
            try
            {
                // Disable topo
                _product.TopoEnable = TopoState.Disabled;

                _product.CalibrationSettings.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationSettings.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }
            _mreEvent.Set();

            Task.Run(() =>
            {
                var refTemp = _product.UserSettings.ToolheadStandbyTemps[_product.ActiveToolHeadId];

                // heat hozzle to reference temp to account for thermal expansion
                _product.CurrentToolHead.Heater.SetTemp(refTemp);
                _product.CurrentToolHead.Heater.Enable();
                _product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.CurrentToolHead.Heater.GetTemp() - _product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreEvent.WaitOne(100))
                        return;
                }

                _product.TriggerDistanceCalibration(_product.ActiveToolHeadId);
            });
        }

        private void cbBVLights_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                _product.BuildVolumeLights[0].Set(cbBVLights.Checked);
                _product.BuildVolumeLights[1].Set(cbBVLights.Checked);
                string state = cbBVLights.Checked ? "Enabled" : "Disabled";
                serialFanDevice.SetPWMChannelEnable(PWMChannel.BVLight1, cbBVLights.Checked, 1);
                serialFanDevice.SetPWMChannelEnable(PWMChannel.BVLight2, cbBVLights.Checked, 1);
                Logger.WriteLine($"Build Volume Lights {state}");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnPark_Click(object sender, EventArgs e)
        {
            try
            {
                _product.Park();
                Logger.WriteLine($"Parking...");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnConnectAxes_Click(object sender, EventArgs e)
        {
            try
            {
                _product.ConnectAxes(); // This is Hse280iBase.Methods but should be put in a lower class. Alexie
                Logger.WriteLine($"Connecting All Axes...");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private async void btnCommutateAxes_Click(object sender, EventArgs e)
        {
            try
            {
                EnableUIButtons(false);
                Logger.WriteLine($"Commutating X Y Axes...");

                await Task.Run(() =>
                {
                    _product.CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);
                });

                bool comtSuccessful = true;

                if (_product.ToolHeads[0].X.IsCommutated)
                {
                    Logger.WriteLine($" X0 Commutation Successful");
                }
                else
                {
                    Logger.WriteLine($" X0 Commutation Failed");
                    comtSuccessful &= false;
                }
                if (_product.ToolHeads[0].Y.IsCommutated)
                {
                    Logger.WriteLine($" Y0 Commutation Successful");
                }
                else
                {
                    Logger.WriteLine($" Y0 Commutation Failed");
                    comtSuccessful &= false;
                }

                if (comtSuccessful)
                    EnableUIButtons(true);

            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnSaveOffsets_Click(object sender, EventArgs e)
        {
            (_product)?.SaveOffsets((double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text)));

            _product.ToolHeads[1].Offsets = new[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text), double.Parse(tbHoffsetT1.Text) };
        }

        private void btnMapBedIteration_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                int iterations = 0;
                bool result = int.TryParse(tbIterations.Text, out iterations);
                for (int i = 0; i < iterations; i++)
                {
                    if (!_product.IsAborted)
                    {

                        _product.BedMapping(_product.ActiveToolHeadId);
                    }
                    else
                    {
                        return;
                    }
                }
            });
        }

        private void btnStartDither_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StartDither(_product.CurrentToolHead.ID);
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }

        }

        private void btnStopDither_Click(object sender, EventArgs e)
        {
            try
            {
                _product.CurrentToolHead.Extruder.Stop();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnTriggerSwap_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    ToolHeadMode thMode = ToolHeadMode.PRINT_MODE;
                    if (rbTouchMode.Checked)
                    {
                        thMode = ToolHeadMode.TOUCH_MODE;
                    }
                    if (rbPrintMode.Checked)
                    {
                        thMode = ToolHeadMode.PRINT_MODE;
                    }
                    HSE_ToolHeadID thSelected = HSE_ToolHeadID.T0;
                    if (rbT0.Checked)
                    {
                        thSelected = HSE_ToolHeadID.T0;
                    }
                    if (rbT1.Checked)
                    {
                        thSelected = HSE_ToolHeadID.T1;
                    }
                    (_product).SetToolhead(thSelected, thMode);

                }
                catch (Exception ex)
                {
                    Logger.WriteLine(ex.ToString());
                }
            });
        }

        private void EnabelGrinderCntrls(bool enable)
        {
            btnSwapLaneT0.Enabled = enable;
            btnSwapLaneT1.Enabled = enable;
        }

        private void gndrPullDown_Click(object sender, EventArgs e)
        {
            //SendMessagetoClearCore("UP");
            _product.SendMessagetoClearCore("test");
        }

        private void btnLockDistanceCalibration_Click(object sender, EventArgs e)
        {
            try
            {
                // Disable topo
                _product.TopoEnable = TopoState.Disabled;

                _product.ToolHeads[0].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                _product.ToolHeads[0].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                _product.ToolHeads[1].Settings.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

                //_product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //_product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //_product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //_product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //_product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //_product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                _product.CalibrationSettings.MinZ = double.Parse(tbAutoMinZ.Text);
                _product.UserSettings.ToolheadStandbyTemps[0] = double.Parse(tbAutoRefTemp0.Text);
                _product.UserSettings.ToolheadStandbyTemps[0] = double.Parse(tbAutoRefTemp1.Text);

                //_product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //_product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationSettings.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationSettings.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }
            //if (_product.CalibrationParameters.T0CalibrationMethod != CalibrationType.FlatSensor ||
            //    _product.CalibrationParameters.T1CalibrationMethod != CalibrationType.FlatSensor)
            //{
            //    MessageBox.Show("Trigger Distance Calibration needs FlatSensor calibration to be setup", "ZPrime Calibration", MessageBoxButtons.OK);
            //}
            //else
            //{
            _mreEvent.Set();

            Task.Run(() =>
            {
                var refTemp = _product.UserSettings.ToolheadStandbyTemps[_product.ActiveToolHeadId];

                // heat hozzle to reference temp to account for thermal expansion
                _product.CurrentToolHead.Heater.SetTemp(refTemp);
                _product.CurrentToolHead.Heater.Enable();
                _product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.CurrentToolHead.Heater.GetTemp() - _product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreEvent.WaitOne(100))
                        return;
                }

                _product.LockDistanceCalibration();

            });
            //}
        }

        private void LoopSwap_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    var print = ToolHeadMode.PRINT_MODE;
                    var t0 = HSE_ToolHeadID.T0;
                    var t1 = HSE_ToolHeadID.T1;
                    var iterations = 10;

                    for (int i = 0; i < iterations; i++)
                    {
                        (_product).SetToolhead(t0, print);
                        Thread.Sleep(1000);
                        (_product).SetToolhead(t1, print);
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLine(ex.ToString());
                }
            });
        }
        private void tcCanisterSelect(object sender, EventArgs e)
        {
            int activeCanisterAxis = tcCanisters.SelectedIndex;
            _product.SendMessagetoClearCore(activeCanisterAxis.ToString());
        }

        private void btnSwapLaneT0_Click(object sender, EventArgs e)
        {
            //_product.SendMessagetoClearCore("test");
            Task.Run(() =>
            {
                Feeder activeCanister;
                if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.ONE] == FeederState.PrintReady)
                    activeCanister = Feeder.ONE;
                else if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.TWO] == FeederState.PrintReady)
                    activeCanister = Feeder.TWO;
                else
                {
                    Logger.WriteLine("No loaded filament in T0 head.");
                    return;
                }

                _product.FillamentSwap(activeCanister);
            });
        }
        private void btnSwapLaneT1_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                Feeder activeCanister;
                if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.THREE] == FeederState.PrintReady)
                    activeCanister = Feeder.THREE;
                else if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.FOUR] == FeederState.PrintReady)
                    activeCanister = Feeder.FOUR;
                else
                {
                    Logger.WriteLine("No loaded filament in T0 head.");
                    return;
                }
                _product.FillamentSwap(activeCanister);
            });
        }
        private void btnLoadCan1_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial1.SelectedItem;
            Task.Run(() =>
            {
                _product.CanisterLoad(Feeder.ONE, material);
            });
        }

        private void btnUnloadCan1_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial1.SelectedItem;
            Task.Run(() =>
            {
                _product.CanisterUnload(Feeder.ONE, material);
            });
        }

        private void btnLoadCan2_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial2.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterLoad(Feeder.TWO, material);
            });
        }

        private void btnUnloadCan2_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial2.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterUnload(Feeder.TWO, material);
            });
        }

        private void btnLoadCan3_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial3.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterLoad(Feeder.THREE, material);
            });
        }

        private void btnUnloadCan3_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial3.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterUnload(Feeder.THREE, material);
            });
        }

        private void btnLoadCan4_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial4.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterLoad(Feeder.FOUR, material);
            });
        }

        private void btnUnloadCan4_Click(object sender, EventArgs e)
        {
            string material = (string)cbMaterial4.SelectedItem;

            Task.Run(() =>
            {
                _product.CanisterUnload(Feeder.FOUR, material);
            });
        }
        private void btnJogUpClick(object sender, EventArgs e)
        {
            _product.CanisterJogUpClick();
        }
        private void btnJogUpRelease(object sender, EventArgs e)
        {
            _product.CanisterJogRelease();
        }
        private void btnJogDownClick(object sender, EventArgs e)
        {
            _product.CanisterJogDownClick();
        }
        private void btnJogDownRelease(object sender, EventArgs e)
        {
            _product.CanisterJogRelease();
        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            if (_helpOpen)
            {
                return;
            }

            _helpOpen = true;

            var help = new Help()
            {
                TopMost = true,
                TopLevel = true,
            };

            help.Show();
            help.BringToFront();
            help.FormClosed += (s, ee) =>
            {
                WindowState = FormWindowState.Normal;

                _helpOpen = false;

                BringToFront();
            };
        }

        private void btnBedLevel_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                _product.StartABL();
            });
        }
    }
}

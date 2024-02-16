using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Hardware.Enums;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Hse240.Data;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse240.Settings;
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Forms.Controls;
using Essentium3D.Support.Forms.Extensions;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Essentium3D.AgitoHMI
{
    public partial class AgitoTestFormHse240 : Form, IDescribe
    {
        #region Members

        private readonly CalibrationType[] _calTypesEnum = { CalibrationType.SmallToolhead, CalibrationType.LargeToolhead, CalibrationType.FlatSensor, CalibrationType.FlatSensorCalcY };
        private FormTextWriter _formTextWriter = new FormTextWriter($"{FilePaths.ESSENTIUM_FOLDER}{FilePaths.LOG_DATA_FOLDER}");
        private Bitmap _image = new Bitmap(Properties.Resources.zoom_bg_essentium_white_no_logo);
        private System.Windows.Forms.Timer _statusBarTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer _generalTimer = new System.Windows.Forms.Timer();
        private readonly string[] _toolheads = new string[] { "Toolhead 0", "Toolhead 1" };
        private readonly string[] _calTypes = { "Small", "Large", "Flat", "FlatCalcY" };
        private readonly ManualResetEvent _mreEvent = new ManualResetEvent(true);
        private static string _supportedFilesFilter = "JSON Files|*.json";
        private ContextMenuStrip _consoleMenu = new ContextMenuStrip();
        private List<string> _consoleLineBuffer = new List<string>();
        private readonly bool[] _heaterEnabled = { false, false };
        private readonly int[] _heaterTemps = { 220, 220 };
        private string _filePath = string.Empty;
        private Essentium3D.Hse240.Models.Hse240 _product;
        private bool _UibuttonsStatus;
        private bool _pauseConsole;
        private bool _connected;
        private bool _helpOpen;
        private bool _intializeIoBoardValues;

        // In Smart Feeder
        private bool _swapFilament;
        private int _swapCanisterNum;
        private int _activeCanister;

        #endregion Members

        #region Properties

        private RichTextBox DebugConsole => richTextBoxConsole;
        private string VersionLabel => GetVersionLabel();
        private bool IsDesktopMode => _product == null;

        #endregion Properties

        #region Constructor

        public AgitoTestFormHse240()
        {
            InitializeComponent();
        }

        #endregion Constructor

        #region Events

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _product = new Essentium3D.Hse240.Models.Hse240();
                Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);
                LoggingConfiguration loggingConfiguration = NLog.LogManager.Configuration;
                loggingConfiguration.AddRule(target: new NLog.Windows.Forms.RichTextBoxTarget() { TargetForm = this, TargetRichTextBox = DebugConsole }, minLevel: NLog.LogLevel.Trace, maxLevel: NLog.LogLevel.Fatal);


                GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);

                _statusBarTimer.Interval = 300;
                _generalTimer.Interval = 500;

                var materials1 = new List<string>();
                var materials2 = new List<string>();
                var materials3 = new List<string>();
                var materials4 = new List<string>();

                cbMaterial1.DataSource = materials1;
                cbMaterial2.DataSource = materials2;
                cbMaterial3.DataSource = materials3;
                cbMaterial4.DataSource = materials4;
                T0CalType.DataSource = _calTypes.Clone();
                T1CalType.DataSource = _calTypes.Clone();
                ToolheadDropdown.DataSource = _toolheads;

                InitializeScreen();
            }
            catch (Exception ex)
            {
                var message = "An error occurred:";

                while (ex != null)
                {
                    message += "\n\n" + ex.Message;
                    ex = ex.InnerException;
                }

                MessageBox.Show(message, "Loading Exception", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Format();
            Subscribe();
            EnableUIButtons(false);
            buttonSideControl_Click(button1, e);
            button7_Click(sender, e);
            Console.SetOut(_formTextWriter);
            Console.WriteLine($"Using config folder: {_product.ConfigFilePath}");
        }

        private List<ModelNames> CanisterModels = new List<ModelNames>() {ModelNames.Canister0, ModelNames.Canister1, ModelNames.Canister2, ModelNames.Canister3 };

        private void HseEventHandler(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            switch (args.Severity)
            {
                case ErrorSeverity.NonCritical:
                    string message = $"No Action!\n " +
                        $"Please resolve\n" +
                        $"LOCATION: {args.Model}\n" +
                        $"DESCRIPTION: \n {args.Message}";
                    string title = $"Non Critical Event: {args.Model}-{args.ErrorCode}";


                    if (_product.IsCnCRunning && CanisterModels.Contains(args.Model) && args.ErrorCode == (uint)SmartFeederErrorCodes.FILAMENT_RUNOUT)
                    {
                        switch (args.Model)
                        {
                            case ModelNames.Canister0:
                                _swapCanisterNum = 0;
                                break;
                            case ModelNames.Canister1:
                                _swapCanisterNum = 1;
                                break;
                            case ModelNames.Canister2:
                                _swapCanisterNum = 2;
                                break;
                            case ModelNames.Canister3:
                                _swapCanisterNum = 3;
                                break;
                            default:
                                throw new Exception($"Unrecognized canister number: {args.Model}");
                        }
                        _swapFilament = true;
                    }
                    else
                    {
                        DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
                        if (result == DialogResult.OK)
                        {
                            _product.ResetLatchedErrors();
                        }
                    }
                    break;
                case ErrorSeverity.Critical:
                    _product.AbortAll();
                    message = $"MACHINE ABORTED!\n " +
                        $"Please resolve and Press Reset Latched Errors\n" +
                        $"LOCATION: {args.Model}\n" +
                        $"DESCRIPTION: \n {args.Message}";
                    title = $"Critical Event: {args.Model}-{args.ErrorCode}";

                    DialogResult result1 = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
                    if (result1 == DialogResult.OK)
                    {
                        _product.ResetLatchedErrors();
                    }
                    break;
                default:
                    return;
            }

        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.ActiveToolHeadId = ToolheadDropdown.SelectedIndex;
            HozzleSetTemp.Value = _heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = _heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = _heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
        }

        private void cbMaterial1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbMaterial2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cbMaterial3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cbMaterial4_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            if (_heaterEnabled[ToolheadDropdown.SelectedIndex])
            {
                _product.ToolHeads[ToolheadDropdown.SelectedIndex].Heater.Enable = false;

                btnSetHeaterTemp.Enabled = false;
                _heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                _product.ToolHeads[ToolheadDropdown.SelectedIndex].Heater.Enable = true;
                btnSetHeaterTemp.Enabled = true;
                _heaterEnabled[ToolheadDropdown.SelectedIndex] = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            _product.CurrentToolHead.Heater.Setpoint = ((double)HozzleSetTemp.Value);
            _heaterTemps[ToolheadDropdown.SelectedIndex] = (int)HozzleSetTemp.Value;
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
            if (_connected)
            {
                Logger.WriteInfo("Disconnecting ...");

                if (_product.IsConnected)
                {
                    _product.Disconnect();

                    if (_product is IAgitoProduct)
                    {
                        _product.StopStatusMonitor();  // I IAgitoProduct is in IHse280. Also this definition is in HSE280iBase but I think should be in a lower class?
                    }
                    else
                    {
                        throw new Exception($"Product is not an agito product.");
                    }
                }

                if (Hardware.Data.DataManager.Instance.IsPwmBoardConnected())
                {
                    Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
                }

                _connected = false;
                btnConnect.Text = "Connect";
                //Logger.WriteInfo("Disconnected");
            }
            else
            {
                Logger.WriteInfo("Connecting ...");

                _product.Connect();

                if (!_product.IsConnected)
                {
                    //throw new Exception("Communication Failed");
                    Logger.WriteError("Communication Failed - Connect Aborted");
                    return;
                }

                _connected = true;

                // JJF -- Remove status strip. I replaced with manually updating controls. 
                //if (!statusStripWorker.IsBusy)
                //{
                //    statusStripWorker.RunWorkerAsync();
                //}

                // Initialize topo buttons to current topo if disabled or for T0 or T1
                CheckTopoState();

                btnConnect.Text = "Disconnect";

                // Initpasswordialize the Z offset variables
                //dynamicAdjust = _product.DynamicZOffset;

                Essentium3D.Hse.Models.HseBase.DisableEvents |= HseEvents.EXTRUDER_CURRENT_SATURATION;
                //Logger.WriteInfo("Connected");

                nudExtruderCurrent.Minimum = (_product.CurrentToolHead.Extruder as Axis).ContinuousCurrent + 100;
                nudExtruderCurrent.Maximum = (_product.CurrentToolHead.Extruder as Axis).MaxMotorCurrent - 1500;
                nudExtruderCurrent.Value = (_product.CurrentToolHead.Extruder as Axis).PeakCurrent;

                if (_product.IsPrintDisconnected)
                {
                    var response = MessageBox.Show("Print Disconnection detected!!! \n Do you want to abort the machine?", "Print Disconnection Detected", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (response == DialogResult.Yes)
                    {
                        _product.AbortAll();
                    }
                    _product.IsPrintDisconnected = false;
                }

            }

            //enable/disable buttons
            EnableUIButtons(_connected);
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            try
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
                        Logger.WriteError("Homing Sequence was not successful!");

                        return;
                    }
                });

                if (_product.IsHomeSuccessful)
                {

                    lbTotalAdjustment.Text = "0";

                    _product.EnableAll();

                    DisableAllHozzles();

                    Essentium3D.Hse.Models.HseBase.DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;
                }
            }
            finally
            {
                EnableUIButtons(true);
            }
        }

        private void btnJog_Click(object sender, EventArgs e)
        {
            // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it

            if (_product.IsMoving)
            {
                Logger.WriteInfo("Machine in motion please wait... Terry");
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
                Logger.WriteInfo(ex.ToString());
            }
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            if (_product.IsMoving)
            {
                Logger.WriteInfo("Machine in motion please wait... Terry");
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
                Logger.WriteInfo(ex.ToString());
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
                _filePath = openFileDialog1.FileName;
                file = Path.GetFileName(_filePath);

                _product.FileDirectory = Path.GetDirectoryName(_filePath);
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
                    Logger.WriteError("Error on offsets of T1");
                    return;
                }


                var involvedToolheads = _product.GetInvolvedToolheadsOnGcode(Path.Combine(_product.FileDirectory, _product.FileName));
                if (!_product.ValidateCanistersReadyToPrint(involvedToolheads))
                {
                    MessageBox.Show("Canisters are not ready to print");
                    return;
                }

                _product.StepMode = false;
                _product.FeedrateOverride = 100;

                int currentActiveToolhead = _product.ActiveToolHeadId;
                _product.ActiveToolHeadId = 0;
                _product.ToolHeads[_product.ActiveToolHeadId].Heater.Enable = true;
                _product.ActiveToolHeadId = 1;
                _product.ToolHeads[_product.ActiveToolHeadId].Heater.Enable = true;
                _product.ActiveToolHeadId = currentActiveToolhead;

                Task.Run(() =>
                {
                    if (cbAutoStartStop.Checked)
                        _product.StartDataLogging();

                    _swapFilament = false;
                    while (!_product.IsAborted)
                    {
                        if (_product.IsPaused)
                        {
                            _product.RestartCNC();
                        }
                        else
                        {
                            _product.StartCNC();
                        }
                        bool segmentsRemain = true;
                        bool isprinting = _product.IsCnCRunning;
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
                                Logger.WriteInfo($"{_product.ReportPrintProgress()}");
                                isprinting = _product.IsCnCRunning;




                                Thread.Sleep(_product.CncSettings.PrintLoopPeriod ?? 1000);
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                                if (cbAutoStartStop.Checked)
                                    _product.StopDataLogging();
                            }
                        }

                        if (_swapFilament)
                        {
                            _swapFilament = false;
                            Pause();
                            bool isSwapSuccessful = false; // Deprecated low level function
                            if (!isSwapSuccessful)
                            {
                                if (cbAutoStartStop.Checked)
                                    _product.StopDataLogging();

                                _product.AbortAll();
                            }
                            else
                            {
                                _product.ResumeCNC();
                            };
                        }
                        else // Put things in here that need to happen on exiting a print.
                        {
                            if (cbAutoStartStop.Checked)
                                _product.StopDataLogging();

                            _product.ToolHeads.ForEach(t => t.PartFan.Enable = false);
                            break;
                        }
                    }

                    _product.CloseGCodeStream(); // This definition is in IHse280iBase and I think should be moved to a lower class. 
                });

                //DisableAllHozzles();
                //EnableUIButtons(true);
            }
        }

        private void DisableAllHozzles()
        {
            var currentActiveToolhead = _product.ActiveToolHeadId;

            _product.ActiveToolHeadId = 0;
            _product.ToolHeads[currentActiveToolhead].Heater.Enable = false;
            _product.ActiveToolHeadId = 1;
            _product.ToolHeads[currentActiveToolhead].Heater.Enable = false;
            _product.ActiveToolHeadId = currentActiveToolhead;

            _heaterEnabled[0] = false;
            _heaterEnabled[1] = false;
            btnEnableHeater.Text = "Enable";
            btnSetHeaterTemp.Enabled = false;
            ToolheadDropdown.Enabled = true;
        }

        private void EnableUIButtons(bool enableDisable)
        {
            //check the status and enable/disable buttons
            btnHome.Enabled = enableDisable;
            btnZero.Enabled = enableDisable;
            btnPrint.Enabled = !string.IsNullOrEmpty(_filePath);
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
            _UibuttonsStatus = enableDisable;
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            _product.AbortAll();
            _mreEvent.Reset();
            DisableAllHozzles();
            EnableUIButtons(true);
            Logger.WriteInfo("Aborted");
        }

        private void btnBedHomeRoughTouch_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                ToolheadDropdown.TryInvoke(() =>
                {
                    ToolheadDropdown.Enabled = false;
                });
                _product.BedHomeRoughTouch(null, null, new CancellationTokenSource().Token);
                ToolheadDropdown.TryInvoke(() =>
                {
                    ToolheadDropdown.Enabled = true;
                });
            });
        }

        private async void btnBedMapping_Click(object sender, EventArgs e)
        {
            await Task.Run(() => _product.BedMapping(_product.ActiveToolHeadId, null, null, new CancellationTokenSource().Token));
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _product.JogDexExtruder((double)extruderUpDown.Value, Directions.NEGATIVE);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _product.JogDexExtruder((double)extruderUpDown.Value, Directions.POSITIVE);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _product.ResetLatchedErrors();
            Logger.WriteError("Latched Errors Reset");
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            _product.Recover();
            Logger.WriteInfo("Machine Recovered");
        }

        private void btnStartTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();

            (_product).SwapToolhead(_product.CurrentToolHead.ID, SwapToolheadMode.TOUCH_MODE);

            Logger.WriteInfo($"Starting Touch Routine on T{_product.ActiveToolHeadId}");

            // Start touch routine and abort if it has failed
            var result = _product.StartTouchRoutine(new CancellationTokenSource().Token, _product.ActiveToolHeadId);
            switch (result)
            {
                case TouchRoutineResult.Successful:
                    Logger.WriteInfo($"Sample: {_product.GetTouchSample()}");
                    break;
                default:
                    _product.AbortAll();
                    var message = $"Touch Routine T{_product.ActiveToolHeadId} {result.ToString()}";
                    _product.RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)result, ModelNames.TouchSensor, message));
                    break;
            }


        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            Logger.WriteInfo("Reseting User Programs");
            Task.Run(() =>
            {
                (_product as IAgitoProduct)?.ResetControllerPrograms();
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

        private void btnCheckSystem_Click(object sender, EventArgs e)
        {
            try
            {
                _product.CheckSystem();
                Logger.WriteInfo("System Checked");
            }
            catch (Exception ex)
            {
                Logger.WriteInfo(ex.ToString());
            }
        }

        private async void btnPrepareMachine_Enter(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteInfo("Preparing Machine...");

                await Task.Run(() =>
                {
                    _product.PrepareMachine();
                    _product.InitializeCanisters();
                });
            }
            catch (Exception ex)
            {
                Logger.WriteInfo(ex.ToString());
            }
        }

        private void btnStartDataLogging_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StartDataLogging();
                Logger.WriteInfo("Data Back Started");
            }
            catch (Exception ex)
            {
                Logger.WriteInfo(ex.ToString());
            }
        }

        private void btnStopDataLogging_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StopDataLogging();
                Logger.WriteInfo("Data Back Stopped");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnOpenLatestDataLog_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                _product.OpenLatestDataLog();

            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void MonProc(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            var worker = sender as BackgroundWorker;

            while (true)
            {
                try
                {
                    worker.ReportProgress(0);

                    Thread.Sleep(Int32.Parse(ConfigurationManager.AppSettings["RefreshRate"]));
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"Caught Exception in MonProc: {ex} {ex.StackTrace} {ex.InnerException}");
                }
            }
        }

        private void tbFeedrateOverride_Scroll(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            _product.FeedrateOverride = Math.Min(tbFeedrateOverride.Value, 100);
        }

        private void btnStopCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.StopCNC();
                Logger.WriteInfo("Stop CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnPauseCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.PauseCNC();
                Logger.WriteInfo("Pause CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnResumeCNC_Click(object sender, EventArgs e)
        {
            try
            {
                _product.ResumeCNC();
                Logger.WriteInfo("Resume CNC");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnDoStep_Click(object sender, EventArgs e)
        {
            try
            {
                _product.DoStepCNC();
                Logger.WriteInfo("Do Step");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void cbStepMode_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Enabled = cbStepMode.Checked;

            if (IsDesktopMode)
            {
                return;
            }

            if (cbStepMode.Checked == true)
            {
                try
                {
                    _product.StepMode = true;
                    Logger.WriteInfo("Step Mode Enabled");
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex.ToString());
                }
            }
            else
            {
                try
                {
                    _product.StepMode = false;
                    Logger.WriteInfo("Step Mode Disabled");
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex.ToString());
                }
            }
        }

        private void btnCloseRelay_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                Logger.WriteInfo($"Closing Relay H{_product.CurrentToolHead.ID}");
                _product.CloseSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnOpenRelay_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteInfo($"Opening Relay H{_product.CurrentToolHead.ID}");
                _product.OpenSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnStartCalTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();

            // Disable Topo
            _product.TopoEnable = TopoState.Disabled;

            // Set safe minimum z to bottom trigger
            (_product).CalibrationMinZ = double.Parse(tbCalMinZ.Text);

            // Start touch routine and abort if it has failed
            var result = _product.StartTouchRoutine(new CancellationTokenSource().Token, _product.ActiveToolHeadId, isCalibration: true);
            switch (result)
            {
                case TouchRoutineResult.Successful:
                    Logger.WriteInfo($"Sample: {_product.GetCalibrationTouchSample(_product.ActiveToolHeadId, isCalibration: true)}");
                    Logger.WriteInfo($"Source: {_product.GetCalibrationTouchSource()}");
                    break;
                default:
                    _product.AbortCalibrationRoutine();
                    var message = $"Start Calibration Touch, Touch Routine T{_product.ActiveToolHeadId} {result.ToString()}";
                    _product.RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)result, ModelNames.TouchSensor, message));
                    break;
            }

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
                    var probeResults = _product.GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), new CancellationTokenSource().Token, nSamples, dumpToCsv: cbSaveGridCSV.Checked, filenamePrefix: tbCSVPrefix.Text);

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


                var settingsT0 = _product.ToolHeads[0].Settings as IHseToolheadSettings;
                var settingsT1 = _product.ToolHeads[1].Settings as IHseToolheadSettings;

                settingsT0.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                settingsT0.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                settingsT0.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                settingsT1.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                settingsT1.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                settingsT1.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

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
                Logger.WriteError($"{ex}");
            }

            Task t = Task.Run(() =>
            {
                var results = _product.OffsetsAutoCalibrationRoutine(null, null, new CancellationTokenSource().Token);

                var settingsT0 = _product.ToolHeads[0].Settings as IHseToolheadSettings;
                var settingsT1 = _product.ToolHeads[1].Settings as IHseToolheadSettings;
                if (!(results.Item1 == double.NaN || results.Item2 == double.NaN || results.Item3 == double.NaN))
                {
                    tbXoffsetT1.TryInvoke(
                        () => tbXoffsetT1.Text = $"{results.Item1}"
                        );
                    tbYoffsetT1.TryInvoke(
                        () => tbYoffsetT1.Text = $"{results.Item2}"
                        );
                    tbZoffsetT1.TryInvoke(
                        () => tbZoffsetT1.Text = $"{results.Item3}"
                        );
                    tbAutoT0X.TryInvoke(
                        () => tbAutoT0X.Text = $"{settingsT0.CalibrationStartPoints[0]}"
                                );
                    tbAutoT0Y.TryInvoke(
                        () => tbAutoT0Y.Text = $"{settingsT0.CalibrationStartPoints[1]}"
                                );
                    tbAutoT1X.TryInvoke(
                        () => tbAutoT1X.Text = $"{settingsT1.CalibrationStartPoints[0]}"
                        );
                    tbAutoT1Y.TryInvoke(
                        () => tbAutoT1Y.Text = $"{settingsT1.CalibrationStartPoints[1]}"
                        );
                }
            });
        }

        private void btnSetPartFan_Click(object sender, EventArgs e)
        {
            var duty = (int)partFanUpDown.Value;
            if (duty > 0)
            {
                _product.ToolHeads[_product.ActiveToolHeadId].PartFan.Enable = true;
                _product.ToolHeads[_product.ActiveToolHeadId].PartFan.DutyCycle = duty;
            }
            else
            {
                _product.ToolHeads[_product.ActiveToolHeadId].PartFan.DutyCycle = 0;
                _product.ToolHeads[_product.ActiveToolHeadId].PartFan.Enable = false;
            }
        }

        private void btnSetBVFans_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var speed = (double)buildVolumeFanUpDown.Value;

            _product.BuildVolumeBlowerSettings.Refresh();

            _product.BuildVolumeBlowerSettings.OverrideSpeed = speed;

            _product.BuildVolumeBlowerSettings.Save();

            _product.SetAllBuildVolumeBlowerFans(speed);
        }

        private void btnSaveCalConfig_Click(object sender, EventArgs e)
        {
            try
            {

                var settingsT0 = _product.ToolHeads[0].Settings as IHseToolheadSettings;
                var settingsT1 = _product.ToolHeads[1].Settings as IHseToolheadSettings;
                settingsT0.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                settingsT0.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                settingsT0.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                settingsT1.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                settingsT1.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                settingsT1.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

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
                Logger.WriteError($"{ex}");
            }

            (_product.ToolHeads[0].Settings as ToolheadT0Settings).Save();
            (_product.ToolHeads[1].Settings as ToolheadT1Settings).Save();
            (_product.UserSettings).Save();
            (_product.CalibrationSettings).Save();

            //string machineParamsPath = $"{HSEFilePaths240.ESSENTIUM_FOLDER}{HSEFilePaths240.CONFIG_FOLDER}{HSEFileNames240.CALIBRATION_PARAMS}";
            //File.WriteAllText(machineParamsPath, JsonConvert.SerializeObject(_product.CalibrationSettings, Formatting.Indented));
        }

        private void cbVacuumBed_CheckedChanged(object sender, EventArgs e)
        {
            // JJF -- Adding vacuum bed control per SD-901
            // Referenece: https://essentium3d.atlassian.net.mcas.ms/browse/SD-901
            // PWM is initialized in: Essentium3D.Hse240.Models.Hse240.InitializeFanAndLights()

            var vacuum = (_product as IVacuumBedPWM);
            var dutyCycle = (double)numericUpDownVacuum.Value;
            vacuum.VacuumBedSetDutyCycle(dutyCycle);
            vacuum.VacuumBedSetEnable(cbVacuumBed.Checked); //SD-2100 Vacuum Bed disable fix
        }

        private void numericUpDownVacuum_ValueChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var vacuum = (_product as IVacuumBedPWM);
            var dutyCycle = (double)numericUpDownVacuum.Value;

            if (!vacuum.VacuumBedGetEnable())
            {
                return;
            }

            vacuum.VacuumBedSetDutyCycle(dutyCycle);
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
                Logger.WriteError($"{ex}");
            }
            _mreEvent.Set();

            Task.Run(() =>
            {
                var refTemp = _product.UserSettings.ToolheadStandbyTemps[_product.ActiveToolHeadId];

                // heat hozzle to reference temp to account for thermal expansion
                _product.CurrentToolHead.Heater.Setpoint = (refTemp);
                _product.CurrentToolHead.Heater.Enable = true;
                _product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.CurrentToolHead.Heater.Temperature - _product.CurrentToolHead.Heater.Setpoint) > 10.0)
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
                _product.SetBuildVolumeLights(cbBVLights.Checked);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnPark_Click(object sender, EventArgs e)
        {
            try
            {
                _product.Park();
                Logger.WriteInfo($"Parking...");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnConnectAxes_Click(object sender, EventArgs e)
        {
            try
            {
                (_product as IAgitoProduct)?.ConnectAxes(); 
                Logger.WriteInfo($"Connecting All Axes...");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private async void btnCommutateAxes_Click(object sender, EventArgs e)
        {
            try
            {
                EnableUIButtons(false);
                Logger.WriteInfo($"Commutating X Y Axes...");

                bool comtSuccessful = false;
                await Task.Run(() =>
                {
                    comtSuccessful = _product.CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);
                });

                if (comtSuccessful)
                    EnableUIButtons(true);

            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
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

                        _product.BedMapping(_product.ActiveToolHeadId, null, null, new CancellationTokenSource().Token);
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
                _product.StartDither();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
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
                Logger.WriteError(ex.ToString());
            }
        }

        private void btnTriggerSwap_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    SwapToolheadMode thMode = SwapToolheadMode.PRINT_MODE;
                    if (rbTouchMode.Checked)
                    {
                        thMode = SwapToolheadMode.TOUCH_MODE;
                    }
                    if (rbPrintMode.Checked)
                    {
                        thMode = SwapToolheadMode.PRINT_MODE;
                    }
                    int thSelected = 0;
                    if (rbT0.Checked)
                    {
                        thSelected = 0;
                    }
                    if (rbT1.Checked)
                    {
                        thSelected = 1;
                    }
                    (_product).SwapToolhead(thSelected, thMode);

                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex.ToString());
                }
            });
        }

        private void EnabelGrinderCntrls(bool enable)
        {
            btnSwapLaneT0.Enabled = enable;
            btnSwapLaneT1.Enabled = enable;
        }


        private void btnLockDistanceCalibration_Click(object sender, EventArgs e)
        {
            try
            {
                // Disable topo
                _product.TopoEnable = TopoState.Disabled;

                var settingsT0 = _product.ToolHeads[0].Settings as IHseToolheadSettings;
                var settingsT1 = _product.ToolHeads[1].Settings as IHseToolheadSettings;

                settingsT0.CalibrationStartPoints[0] = double.Parse(tbAutoT0X.Text);
                settingsT0.CalibrationStartPoints[1] = double.Parse(tbAutoT0Y.Text);
                settingsT0.CalibrationStartPoints[2] = double.Parse(tbAutoT0Z.Text);
                settingsT1.CalibrationStartPoints[0] = double.Parse(tbAutoT1X.Text);
                settingsT1.CalibrationStartPoints[1] = double.Parse(tbAutoT1Y.Text);
                settingsT1.CalibrationStartPoints[2] = double.Parse(tbAutoT1Z.Text);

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
                Logger.WriteError($"{ex}");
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
                _product.CurrentToolHead.Heater.Setpoint = (refTemp);
                _product.CurrentToolHead.Heater.Enable = true;
                _product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.CurrentToolHead.Heater.Temperature - _product.CurrentToolHead.Heater.Setpoint) > 10.0)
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
                    var print = SwapToolheadMode.PRINT_MODE;
                    var t0 = 0;
                    var t1 = 1;
                    var iterations = int.Parse(textBoxLoopIterations.Text);

                    for (var i = 0; i < iterations; i++)
                    {
                        (_product).SwapToolhead(t0, print);
                        Thread.Sleep(1000);
                        (_product).SwapToolhead(t1, print);
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex.ToString());
                }
            });
        }

        private void tcCanisterSelect(object sender, EventArgs e)
        {
            _activeCanister = tcCanisters.SelectedIndex;
        }

        private void btnSwapLaneT0_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deprecated Low level function");
        }

        private void btnSwapLaneT1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deprecated Low level function");
        }

        private async void btnLoadCan1_Click(object sender, EventArgs e)
        {
            btnLoadCan1.Enabled = false;

            try
            {
                var material = (string)cbMaterial1.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterLoad(0, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnLoadCan1.Enabled = true;
            }
        }

        private async void btnUnloadCan1_Click(object sender, EventArgs e)
        {
            btnUnloadCan1.Enabled = false;

            try
            {
                var material = (string)cbMaterial1.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterUnload(0, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnUnloadCan1.Enabled = true;
            }
        }

        private async void btnLoadCan2_Click(object sender, EventArgs e)
        {
            btnLoadCan2.Enabled = false;
            try
            {
                var material = (string)cbMaterial2.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterLoad(1, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnLoadCan2.Enabled = true;
            }
        }

        private async void btnUnloadCan2_Click(object sender, EventArgs e)
        {

            btnUnloadCan2.Enabled = false;
            try
            {
                var material = (string)cbMaterial2.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterUnload(1, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnUnloadCan2.Enabled = true;
            }
        }

        private async void btnLoadCan3_Click(object sender, EventArgs e)
        {
            btnLoadCan3.Enabled = false;
            try
            {
                var material = (string)cbMaterial3.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterLoad(2, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnLoadCan3.Enabled = true;
            }
        }

        private async void btnUnloadCan3_Click(object sender, EventArgs e)
        {

            btnUnloadCan3.Enabled = false;
            try
            {
                var material = (string)cbMaterial3.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterUnload(2, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnUnloadCan3.Enabled = true;
            }
        }

        private async void btnLoadCan4_Click(object sender, EventArgs e)
        {
            btnLoadCan4.Enabled = false;
            try
            {
                var material = (string)cbMaterial4.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterLoad(3, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnLoadCan4.Enabled = true;
            }
        }

        private async void btnUnloadCan4_Click(object sender, EventArgs e)
        {
            btnUnloadCan4.Enabled = false;
            try
            {
                var material = (string)cbMaterial4.SelectedItem;

                await Task.Run(() =>
                {
                    var result = _product.CanisterUnload(3, new CancellationTokenSource().Token);
                });
            }
            finally
            {
                btnUnloadCan4.Enabled = true;
            }
        }

        private void btnJogUpClick(object sender, EventArgs e)
        {
            _product.CanisterJog(_activeCanister, Directions.POSITIVE);
        }

        private void btnJogUpRelease(object sender, EventArgs e)
        {
            _product.CanisterStop(_activeCanister);
        }

        private void btnJogDownClick(object sender, EventArgs e)
        {
            _product.CanisterJog(_activeCanister, Directions.NEGATIVE);
        }

        private void btnJogDownRelease(object sender, EventArgs e)
        {
            _product.CanisterStop(_activeCanister);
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

        private void btnBedTempManualSet_Click(object sender, EventArgs e)
        {
            _product.SetBedTemperature((double)udBedTempManual.Value);
        }

        private void btnBuildVolumeTempScaler_Click(object sender, EventArgs e)
        {
            _product.BuildVolumeHeaterSettings.BuildVolumeTempScaler = (double)udBuildVolumeTempScaler.Value;
            _product.BuildVolumeHeaterSettings.Save();

            _product.BuildVolumeHeaterSettings.BuildVolumeH1Offset = (int)udBuildVolumeH1Offset.Value;
            _product.BuildVolumeHeaterSettings.Save();

            _product.BuildVolumeHeaterSettings.BuildVolumeH2Offset = (int)udBuildVolumeH2Offset.Value;
            _product.BuildVolumeHeaterSettings.Save();

            _product.BuildVolumeHeaterSettings.BuildVolumeH3Offset = (int)udBuildVolumeH3Offset.Value;
            _product.BuildVolumeHeaterSettings.Save();
        }

        private void btnBVTempManualSet_Click(object sender, EventArgs e)
        {
            _product.SetChamberTemperature((double)udBuildVolumeTempManual.Value);
        }

        private void checkBoxDoor_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var box = sender as CheckBox;
            var door = _product.HardwareDevices.Single<BuildVolumeDoor>();
            var state = DigitalHardwareBase.FromLogicalState(box.Checked);

            door.DoorState = door.ToDoorState(state);
        }

        private void dryerFan1_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var dryer = _product.HardwareDevices.Single<Dryer1>();
            var box = sender as CheckBox;
            var state = box.Checked;

            dryer.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        private void dryerFan2_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var dryer = _product.HardwareDevices.Single<Dryer2>();
            var box = sender as CheckBox;
            var state = box.Checked;

            dryer.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        private void redLight_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var light = _product.HardwareDevices.Single<RedBuildVolumeLight>();
            var box = sender as CheckBox;
            var state = box.Checked;

            light.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        private void greenLight_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var light = _product.HardwareDevices.Single<GreenBuildVolumeLight>();
            var box = sender as CheckBox;
            var state = box.Checked;

            light.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        private void yellowLight_CheckedChanged(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var light = _product.HardwareDevices.Single<YellowBuildVolumeLight>();
            var box = sender as CheckBox;
            var state = box.Checked;

            light.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        private void buttonSetMuxSettings_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = _supportedFilesFilter
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (Helpers.IsValidJson(File.ReadAllText(openFileDialog.FileName)))
                    {
                        var config = JsonConvert.DeserializeObject<UserConfig>(File.ReadAllText(openFileDialog.FileName));

                        DataManager.Instance.IoBoard.SetMuxConfig(config.mux);

                        textBoxMuxConfig.Text = Path.GetFileName(openFileDialog.FileName);
                    }
                    else
                    {
                        MessageBox.Show("Invalid JSON File.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception caught in IOBoardForm.ButtonSetMux_Click(): {ex.Message}", "Error");
            }
        }

        private void buttonSetGainSettings_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = _supportedFilesFilter
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (Helpers.IsValidJson(File.ReadAllText(openFileDialog.FileName)))
                    {
                        var config = JsonConvert.DeserializeObject<UserConfig>(File.ReadAllText(openFileDialog.FileName));

                        DataManager.Instance.IoBoard.SetGainConfig(config.gain);

                        textBoxGainSettings.Text = Path.GetFileName(openFileDialog.FileName);
                    }
                    else
                    {
                        MessageBox.Show("Invalid JSON File.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception caught in IOBoardForm.ButtonSetGain_Click(): {ex.Message}", "Error");
            }
        }

        private void buttonSetMapSettings_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = _supportedFilesFilter
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (Helpers.IsValidJson(File.ReadAllText(openFileDialog.FileName)))
                    {
                        var config = JsonConvert.DeserializeObject<UserConfig>(File.ReadAllText(openFileDialog.FileName));

                        DataManager.Instance.IoBoard.SetInputMap(config.map);

                        textBoxMapSettings.Text = Path.GetFileName(openFileDialog.FileName);
                    }
                    else
                    {
                        MessageBox.Show("Invalid JSON File.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception caught in IOBoardForm.ButtonSetMap_Click(): {ex.Message}", "Error");
            }
        }

        private void buttonSaveSettings_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            try
            {
                _product.HardwareDevices.Single<IoBoardV1>().SaveConfig();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception caught in IOBoardForm.ButtonSaveConfig_Click(): {ex.Message}", "Error");
            }
        }

        private void SplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            CenterControl(FindCenterContainer(tabControl2.SelectedTab));
        }

        private void buttonSideControl_Click(object sender, EventArgs e)
        {
            var index = int.Parse($"{(sender as Control).Tag}");

            if (index == 6)
            {
                splitContainer1.Panel2Collapsed = !splitContainer1.Panel2Collapsed;

                SplitContainer1_SplitterMoved(sender, null);

                return;
            }

            FormatButtons();

            var page = tabControl2.TabPages[index];
            var panel = FindCenterContainer(page);
            var button = sender as Button;

            if (!(panel is TransparentPanel))
            {
                panel = TransparentPanel.FromPanel(panel);
            }
            if (page.BackgroundImage == null)
            {
                page.BackgroundImageLayout = ImageLayout.Stretch;
                page.BackgroundImage = _image;
            }

            button.BackColor = Color.LightSlateGray;
            page.BorderStyle = BorderStyle.None;

            tabControl2.SelectedTab = page;

            CenterControl(panel);

            void FormatButtons()
            {
                button1.BackColor = BackColor;
                button2.BackColor = BackColor;
                button3.BackColor = BackColor;
                button4.BackColor = BackColor;
                button5.BackColor = BackColor;
                button6.BackColor = BackColor;
                button8.BackColor = BackColor;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            buttonSideControl_Click(button8, e);
        }

        private void formTextWriter_LineAppended(object sender, string e)
        {
            var maxBufferCount = 10;
            var maxConsoleLines = 300;

            _consoleLineBuffer.Add(e);

            if (_consoleLineBuffer.Count > maxBufferCount)
            {
                var remove = _consoleLineBuffer.Count - maxBufferCount;

                _consoleLineBuffer.RemoveRange(0, remove);
            }
            if (splitContainer1.Panel2Collapsed || _pauseConsole)
            {
                return;
            }
            if (_consoleLineBuffer.Count >= maxBufferCount)
            {
                DebugConsole.TryInvoke(() =>
                {
                    if (DebugConsole.Lines.Count() >= maxConsoleLines)
                    {
                        DebugConsole.Clear();
                    }

                    DebugConsole.Append(string.Concat(_consoleLineBuffer));
                });

                _consoleLineBuffer.Clear();
            }
        }

        private void richTextBoxConsole_MouseClick(object sender, MouseEventArgs e)
        {
            var clickFunctionality = 1;

            new Dictionary<int, Action>()
            {
                [0] = PauseConsole,
                [1] = UpdateConsole,
            }[clickFunctionality]();

            void UpdateConsole()
            {
                // Dump the buffer to console. 

                DebugConsole.TryInvoke(() =>
                {
                    DebugConsole.Append(string.Concat(_consoleLineBuffer));
                });

                _consoleLineBuffer.Clear();
            }

            void PauseConsole()
            {
                // Suspend updates to console.

                _pauseConsole ^= true;

                var color = _pauseConsole ? btnAbort.BackColor : Color.Black;
                var formatting = new string('#', 50);

                if (_pauseConsole)
                {
                    DebugConsole.Text += $"{Environment.NewLine}";
                    DebugConsole.Text += $"{formatting}{Environment.NewLine}";
                    DebugConsole.Text += $"CONSOLE PAUSED AT {DateTime.Now}";
                    DebugConsole.Text += $"{Environment.NewLine}";
                    DebugConsole.Text += $"{formatting}{Environment.NewLine}";
                    DebugConsole.ScrollToEnd();
                }

                splitContainer1.Format(4, color);

                Refresh();
            }
        }

        private void buttonBlowerAutoFanSpeedSet_Click(object sender, EventArgs e)
        {
            if (IsDesktopMode)
            {
                return;
            }

            var speed = (double)numericUpDownBlowerAutoSpeed.Value;

            _product.BuildVolumeBlowerSettings.Refresh();

            _product.BuildVolumeBlowerSettings.AutoOnSpeed = speed;

            _product.BuildVolumeBlowerSettings.Save();
        }

        private void nudExtruderCurrent_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (_product.IsConnected)
                {
                    int value = (int)nudExtruderCurrent.Value;
                    (_product.CurrentToolHead.Extruder as Axis).PeakCurrent = value;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void AgitoTestFormHse240_FormClosed(object sender, FormClosedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.TerminateMachine));
        }

        private async void btnFindAxesMaxLimit_Click(object sender, EventArgs e)
        {
            await Task.Run(() => _product.CalibrateAxesMaxLimit());
        }

        #endregion Events

        #region Methods

        private void Format()
        {
            var controls = Controls.ToList(true);
            var subControls = controls.Where(t => t.Parent?.Tag?.ToString() == "center")
                                      .Select(t => t.Controls.ToList(true))
                                      .SelectMany(t => t);
            var hoverColor = Color.LightSlateGray;
            var buttonColor = Color.LightGray;
            var splitterColor = Color.Black;

            Text = $"{VersionLabel}, Session ID: {_formTextWriter.SessionID}";
            BackColor = Color.White;
            Size = new Size(1300, 700);


            foreach (var tab in tabControl2.TabPages.Cast<TabPage>())
            {
                tab.AutoScroll = true;
                tab.Text = null;
            }

            foreach (var control in controls)
            {
                if (control is Button)
                {
                    var button = control as Button;
                    var id = -1;

                    button.FlatAppearance.MouseOverBackColor = hoverColor;
                    button.FlatAppearance.BorderSize = 0;
                    button.FlatStyle = FlatStyle.Flat;
                    button.BackColor = buttonColor;

                    if (int.TryParse(button.Tag?.ToString(), out id))
                    {
                        button.Click -= buttonSideControl_Click;
                        button.Click += buttonSideControl_Click;
                        button.BackColor = BackColor;
                    }
                }
                if (control is Label)
                {
                    var label = control as Label;

                    // Not supported well
                    // label.BackColor = Color.Transparent;
                }
            }

            foreach (var control in controls.Except(subControls).Where(t => t.Tag?.ToString() != "ignore"))
            {
                if (control is Button)
                {
                    var button = control as Button;

                    button.Size = new Size(128, 45);
                    button.MinimumSize = button.Size;
                }
            }

            foreach (var control in subControls)
            {
                if (control is Button)
                {
                    var button = control as Button;

                    button.BackColor = buttonColor;
                }
            }

            numericUpDownVacuum.Value = 96m;
            panelTabControlTop.BringToFront();
            panelTabControlBottom.BringToFront();
            panelTabControlTop.BackColor = BackColor;
            panelTabControlLeft.BackColor = BackColor;
            panelTabControlRight.BackColor = BackColor;
            panelTabControlBottom.BackColor = BackColor;
            DebugConsole.Text += $"Startup time stamp: {DateTime.Now}{Environment.NewLine}";
            DebugConsole.Text += $"Session ID: {_formTextWriter.SessionID}{Environment.NewLine}";
            DebugConsole.Text += $"{new string('-', 75)}{Environment.NewLine}";
            splitContainer1.Format(4, splitterColor);
            splitContainer1.SplitterDistance = 1000;
            splitContainer1.Panel2MinSize = 200;
            //splitContainer1.SplitterDistance = 265;
            richTextBoxConsole.BorderStyle = BorderStyle.None;
            richTextBoxConsole.BackColor = BackColor;
            panelFunctions.BorderStyle = BorderStyle.None;
            panelFunctions.BackColor = BackColor;
            panelMain.BackColor = BackColor;
            panelSidePanel.BackColor = BackColor;
            panelSidePanel.Width = 150;
            tableLayoutPanel2.BackColor = BackColor;
            panel3.BackColor = BackColor;
            panel10.BackColor = BackColor;
            panel31.BackColor = BackColor;
            panel33.BackColor = BackColor;
            panel34.BackColor = BackColor;
            button7.BackColor = BackColor;
            button8.BackColor = BackColor;
            btnAbort.BackColor = Color.FromArgb(230, Color.IndianRed);
            richTextBoxConsole.ReadOnly = true;
            richTextBoxConsole.ContextMenuStrip = SetupConsoleMenu();
        }

        private ContextMenuStrip SetupConsoleMenu()
        {
            if (_consoleMenu.Items.Count > 0)
            {
                return _consoleMenu;
            }

            _consoleMenu.Items.Add("Open File", default(Image), (s, e) =>
            {
                if (_formTextWriter.LastFileName == null)
                {
                    Console.WriteLine("Cannot open file");

                    return;
                }

                try
                {
                    Process.Start("notepad++.exe", $@"{_formTextWriter.LastFileName}");

                    return;
                }
                catch (Exception ex) { }

                try
                {
                    Process.Start("notepad.exe", $@"{_formTextWriter.LastFileName}");

                    return;
                }
                catch (Exception ex) { }
            });

            _consoleMenu.Items.Add("Open Folder", default(Image), (s, e) =>
            {
                if (_formTextWriter.LogDirectory == null)
                {
                    Console.WriteLine("Cannot open log directory");

                    return;
                }

                try
                {
                    Process.Start($@"{_formTextWriter.LogDirectory}");

                    return;
                }
                catch (Exception ex) { }
            });

            return _consoleMenu;
        }

        private void CenterControl(Control control)
        {
            var parent = control.Parent;
            var x = (int)((parent.Width - control.Width) / 2.0);
            var y = (int)((parent.Height - control.Height) / 2.0);

            control.Location = new Point(x, y);
            control.BackColor = BackColor;
        }

        private Control FindCenterContainer(TabPage page)
        {
            return page.Controls.ToList(false).Single(c => $"{c.Tag}" == "center");
        }

        private void Subscribe()
        {
            ResizeEnd -= FormSizeChanged;
            ResizeEnd += FormSizeChanged;
            tabControl2.SizeChanged -= FormSizeChanged;
            tabControl2.SizeChanged += FormSizeChanged;
            splitContainer1.SplitterMoved -= SplitContainer1_SplitterMoved;
            splitContainer1.SplitterMoved += SplitContainer1_SplitterMoved;
            _formTextWriter.LineAppended -= formTextWriter_LineAppended;
            _formTextWriter.LineAppended += formTextWriter_LineAppended;
            _generalTimer.Tick -= generalTimer_Tick;
            _generalTimer.Tick += generalTimer_Tick;
            _statusBarTimer.Tick -= statusBarTimer_Tick;
            _statusBarTimer.Tick += statusBarTimer_Tick;
            _generalTimer.Start();
            _statusBarTimer.Start();
        }

        private void statusBarTimer_Tick(object sender, EventArgs e)
        {
            this.TryInvoke(() =>
            {
                UpdateStatusBar();
            });
        }

        private void generalTimer_Tick(object sender, EventArgs e)
        {
            //Console.WriteLine(new string('~', 10000));

            this.TryInvoke(() => IoBoardTimerTick());

            void IoBoardTimerTick()
            {
                var device = DataManager.Instance.IoBoard;// _product.HardwareDevices.Single<IoBoardV1>();
                var isConnected = device.IsConnected();

                if (!isConnected)
                {
                    // BedInSetpoint_TBox.Enabled = isConnected;
                    // BedOutSetpoint_TBox.Enabled = isConnected;
                    // IR1Setpoint_TBox.Enabled = isConnected;
                    // IR2Setpoint_TBox.Enabled = isConnected;
                    // BedInEnableHeater_ChBox.Enabled = isConnected;
                    // BedOutEnableHeater_ChBox.Enabled = isConnected;
                    // IR1EnableHeater_ChBox.Enabled = isConnected;
                    // IR2EnableHeater_ChBox.Enabled = isConnected;
                    // DoorPin_ChBox.Enabled = isConnected;
                    // buttonSetMux.Enabled = isConnected;
                    // buttonSetGain.Enabled = isConnected;
                    // buttonSaveConfig.Enabled = isConnected;

                    return;
                }

                if (!_intializeIoBoardValues)
                {
                    // You can also create a status interface but it will not be dynamic. 
                    // You will need to manually add and remove io from that interface 
                    // rather than resolving what's already registered in the data manager. 

                    var map = _product.DataManager.GetHardwareStateMap();

                    if (map.Count <= 0)
                    {
                        return;
                    }

                    checkBoxDoor.Checked = Convert.ToBoolean(map[nameof(BuildVolumeDoor)]);
                    greenLight.Checked = Convert.ToBoolean(map[nameof(GreenBuildVolumeLight)]);
                    redLight.Checked = Convert.ToBoolean(map[nameof(RedBuildVolumeLight)]);
                    yellowLight.Checked = Convert.ToBoolean(map[nameof(YellowBuildVolumeLight)]);

                    try
                    {
                        dryerFan1.Checked = Convert.ToBoolean(map[nameof(Dryer1)]);
                        dryerFan2.Checked = Convert.ToBoolean(map[nameof(Dryer2)]);
                    }
                    catch { }

                    //var yellow = _product.HardwareDevices.Single<YellowBuildVolumeLight>();
                    //var green = _product.HardwareDevices.Single<GreenBuildVolumeLight>();
                    //var red = _product.HardwareDevices.Single<RedBuildVolumeLight>();
                    //var door = _product.HardwareDevices.Single<BuildVolumeDoor>();
                    //var dryer1 = _product.HardwareDevices.Single<Dryer1>();
                    //var dryer2 = _product.HardwareDevices.Single<Dryer2>();

                    //checkBoxDoor.Checked = door.State.ToLogicalState();
                    //greenLight.Checked = device.GetLightState(IOBoard.IOBoardLib.Enums.Light.GreenLight) == IOBoard.IOBoardLib.Enums.LightState.On;
                    //redLight.Checked = device.GetLightState(IOBoard.IOBoardLib.Enums.Light.YellowLight) == IOBoard.IOBoardLib.Enums.LightState.On;
                    //yellowLight.Checked = device.GetLightState(IOBoard.IOBoardLib.Enums.Light.RedLight) == IOBoard.IOBoardLib.Enums.LightState.On;


                    //BedInSetpoint_TBox.Text = $@"{device.GetHeaterSetpoint(HeaterChannel.InnerBed)}";
                    //BedOutSetpoint_TBox.Text = $@"{device.GetHeaterSetpoint(HeaterChannel.OuterBed)}";
                    //IR1Setpoint_TBox.Text = $@"{device.GetHeaterSetpoint(HeaterChannel.IR1)}";
                    //IR2Setpoint_TBox.Text = $@"{device.GetHeaterSetpoint(HeaterChannel.IR2)}";

                    //BedInEnableHeater_ChBox.Checked = device.GetHeaterEnabled(HeaterChannel.InnerBed);
                    //BedOutEnableHeater_ChBox.Checked = device.GetHeaterEnabled(HeaterChannel.OuterBed);
                    //IR1EnableHeater_ChBox.Checked = device.GetHeaterEnabled(HeaterChannel.IR1);
                    //IR2EnableHeater_ChBox.Checked = device.GetHeaterEnabled(HeaterChannel.IR2);

                    _intializeIoBoardValues = true;
                }

                try
                {
                    //Port_TBox.Text = device.GetPortName();
                    //Version_TBox.Text = device.GetVersion();

                    //Button1_ChBox.Checked = device.GetButtonState(1);
                    //Button2_ChBox.Checked = device.GetButtonState(2);
                    //Button3_ChBox.Checked = device.GetButtonState(3);
                    //Button4_ChBox.Checked = device.GetButtonState(4);
                    //Button5_ChBox.Checked = device.GetButtonState(5);
                    //Button6_ChBox.Checked = device.GetButtonState(6);

                    //BedInCurrentTemp_TBox.Text = $"{device.GetHeaterTemperature(HeaterChannel.InnerBed)}";
                    //BedOutCurrentTemp_TBox.Text = $"{device.GetHeaterTemperature(HeaterChannel.OuterBed)}";
                    //IR1CurrentTemp_TBox.Text = $"{device.GetHeaterTemperature(HeaterChannel.IR1)}";
                    //IR2CurrentTemp_TBox.Text = $"{device.GetHeaterTemperature(HeaterChannel.IR2)}";
                }
                catch { }

                try
                {
                    //var ch1State = device.GetHeaterState(HeaterChannel.InnerBed);
                    //var ch2State = device.GetHeaterState(HeaterChannel.OuterBed);
                    //var ch3State = device.GetHeaterState(HeaterChannel.IR1);
                    //var ch4State = device.GetHeaterState(HeaterChannel.IR2);
                    //var filamentStatus = device.GetFilamentBufferStatus();

                    //BedInCurrentTemp_TBox.BackColor = Convert.ToBoolean(ch1State.valid) ? Color.White : Color.Coral;
                    //BedOutCurrentTemp_TBox.BackColor = Convert.ToBoolean(ch2State.valid) ? Color.White : Color.Coral;
                    //IR1CurrentTemp_TBox.BackColor = Convert.ToBoolean(ch3State.valid) ? Color.White : Color.Coral;
                    //IR2CurrentTemp_TBox.BackColor = Convert.ToBoolean(ch4State.valid) ? Color.White : Color.Coral;

                    //BedInSetpoint_TBox.BackColor = Convert.ToBoolean(ch1State.active) ? Color.LightGreen : Color.White;
                    //BedOutSetpoint_TBox.BackColor = Convert.ToBoolean(ch2State.active) ? Color.LightGreen : Color.White;
                    //IR1Setpoint_TBox.BackColor = Convert.ToBoolean(ch3State.active) ? Color.LightGreen : Color.White;
                    //IR2Setpoint_TBox.BackColor = Convert.ToBoolean(ch4State.active) ? Color.LightGreen : Color.White;

                    //FilaBuff_ChBox.Checked = filamentStatus.HasFlag(FirmwareEnums.FilamentBufferStatus.FILAMENT_BUFFER1_ACTIVE);
                    //FilaBuff_ChBox2.Checked = filamentStatus.HasFlag(FirmwareEnums.FilamentBufferStatus.FILAMENT_BUFFER2_ACTIVE);
                }
                catch (Exception ex) { }

                try
                {
                    //var cans = device.GetCanisters();

                    //Can1_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister1);
                    //Can2_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister2);
                    //Can3_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister3);
                    //Can4_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister4);
                    //Can5_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister5);
                    //Can6_ChBox.Checked = cans.HasFlag(CanisterEnum.Canister6);
                }
                catch { }
            }

            this.TryInvoke(() =>
            {
                var smartFeeder = (_product as Essentium3D.Hse240.Models.Hse240).SmartFeeder;

                lbCanister0Torque.Text = $"{smartFeeder.Torques[0]}";
                lbCanister0State.Text = $"{smartFeeder.GetState(0)}";
                lbCanister1Torque.Text = $"{smartFeeder.Torques[1]}";
                lbCanister1State.Text = $"{smartFeeder.GetState(1)}";
                lbCanister2Torque.Text = $"{smartFeeder.Torques[2]}";
                lbCanister2State.Text = $"{smartFeeder.GetState(2)}";
                lbCanister3Torque.Text = $"{smartFeeder.Torques[3]}";
                lbCanister3State.Text = $"{smartFeeder.GetState(3)}";

            }
            );
        }

        private void FormSizeChanged(object sender, EventArgs e)
        {
            CenterControl(FindCenterContainer(tabControl2.SelectedTab));
            Refresh();
        }

        private void CheckTopoState()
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
                    Logger.WriteError("Error Reading Topo State.");
            }
        }

        private void Pause()
        {
            _product.IsPaused = true;
            _product.StopCNC();

            bool timedOut = SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 30 * 1000);

            _product.PushPrintState();
            Logger.WriteInfo("State Saved");

            // Some sleeps around the stop to settle the motors

            Thread.Sleep(500);

            _product.StopAll();

            if (!timedOut)
            {
                Logger.WriteInfo("Motion Wait TimedOut");
                _product?.AbortCNC();
            }

            Thread.Sleep(500);

            Logger.WriteInfo($"Paused on: {_product.ReportPrintProgress()}");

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
            _product.ToolHeads[0].Heater.Setpoint = (_product.UserSettings.ToolheadStandbyTemps[0]);
            _product.ToolHeads[1].Heater.Setpoint = (_product.UserSettings.ToolheadStandbyTemps[1]);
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


            var settingsT0 = _product.ToolHeads[0].Settings as IHseToolheadSettings;
            var settingsT1 = _product.ToolHeads[1].Settings as IHseToolheadSettings;

            tbAutoT0X.Text = $"{settingsT0.CalibrationStartPoints[0]:F2}";
            tbAutoT0Y.Text = $"{settingsT0.CalibrationStartPoints[1]:F2}";
            tbAutoT0Z.Text = $"{settingsT0.CalibrationStartPoints[2]:F2}";

            tbAutoT1X.Text = $"{settingsT1.CalibrationStartPoints[0]:F2}";
            tbAutoT1Y.Text = $"{settingsT1.CalibrationStartPoints[1]:F2}";
            tbAutoT1Z.Text = $"{settingsT1.CalibrationStartPoints[2]:F2}";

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
            cbMaterial1.SelectedItem = "None";
            cbMaterial2.SelectedItem = "None";
            cbMaterial3.SelectedItem = "None";
            cbMaterial4.SelectedItem = "None";

            udBuildVolumeH1Offset.Value = _product.BuildVolumeHeaterSettings.BuildVolumeH1Offset;
            udBuildVolumeH2Offset.Value = _product.BuildVolumeHeaterSettings.BuildVolumeH2Offset;
            udBuildVolumeH3Offset.Value = _product.BuildVolumeHeaterSettings.BuildVolumeH3Offset;
            udBuildVolumeTempScaler.Value = (decimal)_product.BuildVolumeHeaterSettings.BuildVolumeTempScaler;


            EnabelGrinderCntrls(true);
        }

        private string GetVersionLabel()
        {
#if RELEASE
            FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(System.Reflection.Assembly.GetExecutingAssembly().Location);

            // Extract the build version from the version information
            string buildVersion = versionInfo.ProductVersion;
            Version ver = new Version(buildVersion);
            return string.Format("{4}, Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);

#endif
#if DEBUG

            //Based on https://stackoverflow.com/questions/48421697/get-name-of-branch-into-code
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo("git.exe");

                startInfo.UseShellExecute = false;
                startInfo.WorkingDirectory = ".\\";
                startInfo.RedirectStandardInput = true;
                startInfo.RedirectStandardOutput = true;
                startInfo.Arguments = "rev-parse --abbrev-ref HEAD";

                Process process = new Process();
                process.StartInfo = startInfo;
                process.Start();

                string branchname = process.StandardOutput.ReadLine();

                startInfo.Arguments = "rev-parse --short HEAD";
                process.StartInfo = startInfo;
                process.Start();

                string commit = process.StandardOutput.ReadLine();

                startInfo.Arguments = $"show -s --format=%ci {commit}";
                process.StartInfo = startInfo;
                process.Start();

                string date = process.StandardOutput.ReadLine();

                return string.Format("{3}, Branch: {0}, Commit: {1}, Date: {2}", branchname, commit, date, Assembly.GetEntryAssembly().GetName().Name);

            }
            catch (Exception)
            {
                return $"{Assembly.GetEntryAssembly().GetName().Name}, Version: 0.0.0.0";
            }
#endif
        }

        private void UpdateStatusBar()
        {
            if (!(_product?.ToolHeads?.Count >= 2 && _product.IsConnected))
            {
                return;
            }
            try
            {
                var statusT0 = _product.ToolHeadStatusList[0] as Hse240ToolheadStatus;
                var statusCNC = _product.CNCStatus;
                var alarmsT0 = _product.ToolHeadAlarmsList[0] as Hse240ToolheadAlarms;
                var alarmsController101 = _product.ControllerAlarmList[0];

                X1Val.Text = $@"{statusT0.PositionX.Value}";
                Y1Val.Text = $@"{statusT0.PositionY.Value}";
                Z1Val.Text = $@"{statusT0.PositionZ.Value}";
                E1Val.Text = $@"{statusT0.PositionE.Value:00}/{statusT0.ECurrent.Value:0.00}";
                T1Val.Text = $@"{statusT0.H1Temperature.Value:00}/{statusT0.H1TargetTemperature.Value:00} {(statusT0.H1Enable.Value)}";
                lbX1Home.Text = $@"{statusT0.HomingStatX.Value}";
                lbX1Home.Text = $@"{statusT0.HomingStatX.Value}";
                lbY1Home.Text = $@"{statusT0.HomingStatY.Value}";
                X0Val.Text = $@"{statusT0.PositionX.Value}";
                Y0Val.Text = $@"{statusT0.PositionY.Value}";
                Z0Val.Text = $@"{statusT0.PositionZ.Value}";
                E0Val.Text = $@"{statusT0.PositionE.Value:00}/{statusT0.ECurrent.Value:0.00}";
                T0Val.Text = $@"{statusT0.HTemperature.Value:00}/{statusT0.HTargetTemperature.Value:00} {(statusT0.HEnable.Value)}";
                lbX0Home.Text = $@"{statusT0.HomingStatX.Value}";
                lbY0Home.Text = $@"{statusT0.HomingStatY.Value}";
                lbZ1Home.Text = $@"{statusT0.HomingStatZ.Value}";
                lblBedTempVal.Text = GetTempText(_product.HardwareDevices.Single<InnerBedHeater>());
                lblBVH1Val.Text = GetTempText(_product.HardwareDevices.Single<OuterBedHeater>());
                lblBVH2Val.Text = GetTempText(_product.HardwareDevices.Single<InfraredHeater1>());
                lblBVH3Val.Text = GetTempText(_product.HardwareDevices.Single<InfraredHeater2>());
                btnReset.ForeColor = _product.IsAborted ? Color.Red : Color.Black;
                lbFeedrateOverride.Text = $@"{statusCNC.FeedRateOverride.Value}";
                var hozzleSafety = _product.ActiveToolHeadId == 0 ? alarmsT0.Hozzle0Safety.Value : alarmsT0.Hozzle1Safety.Value;
                lbRelay.Text = $@"{(hozzleSafety ? "Open" : "Closed")}";
                Touch0Val.Text = $"{statusT0.TouchSensor.Value}";
                Touch1Val.Text = $"{statusT0.TouchSensor1.Value}";
                lbCalVal.Text = $@"{_product.CalibrationSensorStatus.Value}";

                if (statusCNC.IsPrinting.Value)
                {
                    var condition = statusCNC.FIFOInvolvedAxes.Value == (int)CNCMemberAxes.C;

                    lbFeedrate.Text = condition ? "0" : $@"{statusCNC.FeedRate.Value}";
                }
                else
                {
                    lbFeedrate.Text = $@"{_product.ToolHeadStatusList[_product.ActiveToolHeadId].Speed.Value}";
                }
                if (statusCNC.IsPrinting.Value)
                {
                    if (_UibuttonsStatus)
                    {
                        EnableUIButtons(false);
                    }
                }
                else
                {
                    if (!_UibuttonsStatus)
                    {
                        EnableUIButtons(true);
                    }
                }

            }
            catch (AgitoException ex)
            {
                Logger.WriteError($"Caught AgitoException in Update Loop: {ex} {ex.StackTrace} {ex.InnerException}");
            }

            string GetTempText(IHeater heater)
            {
                return $@"{heater.Temperature}/{heater.Setpoint} {(ON_OFF)heater.Enable.ToInt()}";
            }
        }

        #endregion Methods

        #region Nested

        public class FormTextWriter : TextWriter
        {
            #region Members

            public event EventHandler<string> TextChanged;
            public event EventHandler<string> LineAppended;

            /// <summary>
            /// There are approximately 150k characters in a file with 1k lines during a print. 
            /// To avoid creating files that are too large or with too many lines we can limit
            /// the overall character count using this constant. It affects memory allocation. 
            /// </summary>
            private const int _defaultMaxLength = 5 * 150_000;
            private readonly object _lock = new object();
            private static StringBuilder _sb;
            private string _lineBuffer;
            private int _fileCounter;
            private int _lineCounter;

            #endregion Members

            #region Properties

            public override Encoding Encoding => Encoding.ASCII;
            public DateTime LastFileTime { get; private set; }
            public string LastFileName { get; private set; }
            public string LogDirectory { get; }
            public long SessionID { get; }
            public int MaxLength { get; }

            #endregion Properties

            #region Constructor

            public FormTextWriter(string path, int maxLength = _defaultMaxLength) : this()
            {
                var timestamp = DateTime.Now;

                LogDirectory = $@"{path}\{timestamp.Ticks}\";
                SessionID = timestamp.Ticks;
                LastFileTime = timestamp;
                MaxLength = maxLength;

                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }
            }

            public FormTextWriter()
            {
                _sb = new StringBuilder();
            }

            #endregion Constructor

            #region Methods

            public override void Write(char value)
            {
                Write($"{value}");
            }

            public override void Write(string value)
            {
                lock (_lock)
                {
                    _lineBuffer += value;

                    if (_lineBuffer.EndsWith("\n") || _lineBuffer.EndsWith(Environment.NewLine))
                    {
                        _sb.Append(_lineBuffer);

                        var elapsed = DateTime.Now - LastFileTime;
                        var maxTime = elapsed.TotalMinutes >= 3;
                        var maxLines = _lineCounter++ >= 10000;
                        var maxSize = _sb.Length > MaxLength;

                        if (maxLines || maxSize || maxTime)
                        {
                            LogToFile();
                        }

                        LineAppended?.Invoke(this, _lineBuffer);

                        Trace.WriteLine(_lineBuffer);

                        _lineBuffer = null;
                    }
                }

                TextChanged?.Invoke(this, value);
            }

            private void LogToFile()
            {
                var file = $@"{LogDirectory}\{SessionID}-{_fileCounter++}.log";
                var text = $"{_sb}{Environment.NewLine}";

                if (_sb.Length <= 0)
                {
                    return;
                }
                if (File.Exists(file))
                {
                    File.AppendAllText(file, text);
                }
                else
                {
                    File.WriteAllText(file, text);
                }

                ResetLogTrackers(file);
            }

            private void ResetLogTrackers(string file)
            {
                LastFileTime = DateTime.Now;
                LastFileName = file;
                _lineCounter = 0;
                _sb.Clear();
            }

            #endregion Methods
        }

        public class UserConfig
        {
            // JJF -- Remove dependency on ioboard project completely. Should only come from hardware proj. 
            // HINT -- dont need to deserialize as entire object. use partial deserialization instead.
            public Essentium3D.IOBoard.IOBoardLib.POCO.GainConfig gain;
            public Essentium3D.IOBoard.IOBoardLib.POCO.MuxConfig mux;
            public Essentium3D.IOBoard.IOBoardLib.POCO.InputMap map;
        }

        public static class Helpers
        {
            public static bool IsValidJson(string strInput)
            {
                if (string.IsNullOrWhiteSpace(strInput)) { return false; }
                strInput = strInput.Trim();
                if ((strInput.StartsWith("{") && strInput.EndsWith("}")) || //For object
                    (strInput.StartsWith("[") && strInput.EndsWith("]"))) //For array
                {
                    try
                    {
                        var obj = JToken.Parse(strInput);
                        return true;
                    }
                    catch (JsonReaderException jex)
                    {
                        //Exception in parsing json
                        Debug.WriteLine(jex.Message);
                        return false;
                    }
                    catch (Exception ex) //some other exception
                    {
                        Debug.WriteLine(ex.ToString());
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }


        #endregion Nested

        private void btnCanisterStop_Click(object sender, EventArgs e)
        {
            _product.CanisterStop(_activeCanister);
        }

        private void btnSetAutoMode_Click(object sender, EventArgs e)
        {
            _product.CanisterSetAuto(_activeCanister);
        }

        private void panel25_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExtrudeCanister_MouseDown(object sender, MouseEventArgs e)
        {
            _product.JogDexExtruder((double)extruderUpDown.Value, Directions.POSITIVE);
        }

        private void btnExtrudeCanister_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
        }

        private void btnExtrude_MouseLeave(object sender, EventArgs e)
        {

            _product.CurrentToolHead.Extruder.Stop();
        }

        private void btnRetractCanister_MouseDown(object sender, MouseEventArgs e)
        {
            _product.JogDexExtruder((double)extruderUpDown.Value, Directions.NEGATIVE);
        }

        private void btnRetractCanister_MouseUp(object sender, MouseEventArgs e)
        {

            _product.CurrentToolHead.Extruder.Stop();
        }

        private void btnResetCanister_Click(global::System.Object sender, global::System.EventArgs e)
        {
            _product.SmartFeeder.ResetMotor(_activeCanister);
            (_product.SmartFeeder as ClearCoreSmartFeeder).ResetIntegral(_activeCanister);
        }

        #region IDescribe

        public string Describe(string Preface = "") { return "AgitoTestFormHse240"; }

        #endregion

        private void btnWipe_Click(object sender, EventArgs e)
        {
            _product.Wipe(_product.ActiveToolHeadId, null, null, WipeOptions.Blade);
        }

        private void btnWipeBrush_Click(object sender, EventArgs e)
        {
            _product.Wipe(_product.ActiveToolHeadId, null, null, WipeOptions.Brush);
        }

        private void btnWipeBoth_Click(object sender, EventArgs e)
        {
            _product.Wipe(_product.ActiveToolHeadId, null, null, WipeOptions.Both);
        }

        private void btnWipe_Click_1(object sender, EventArgs e)
        {
            _product.Wipe(_product.ActiveToolHeadId, null, null, WipeOptions.Blade);
        }
    }
}


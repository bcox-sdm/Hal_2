using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.DeD.Models;
using Essentium3D.Hardware.Enums;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.WeldView;
using MeasurePart.BaumerOM20;
using MeasurePart.BaumerOm20.Settings;
using MeasurePart.BLTouch;
using MeasurePart.BLTouch.Settings;
using NLog.Config;
using System;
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
    public partial class AgitoTestFormDeD : Form, IDescribe
    {
        public readonly string _configFilePath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";
        private string filePath = string.Empty;
        private bool connected;
        private bool _UIbuttonsStatus;
        private readonly DeDProduct _product;
        private readonly bool[] heaterEnabled = { false, false };
        private readonly int[] heaterTemps = { 220, 220 };
        private readonly string[] toolheads = new string[] { "Toolhead 0" };
        private readonly string[] calTypes = { "Small", "Large", "Flat", "FlatCalcY" };
        private readonly CalibrationType[] calTypesEnum = { CalibrationType.SmallToolhead, CalibrationType.LargeToolhead, CalibrationType.FlatSensor, CalibrationType.FlatSensorCalcY };

        private readonly ManualResetEvent _mreEvent = new ManualResetEvent(true);
        readonly StringBuilder stringBuilder = new StringBuilder();
        private bool _helpOpen;
        private MeasurePart_BLTouch BLTouch;
        private MeasurePart_Baumer Baumer;
        private WeldView4 WView;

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
                var ver = Assembly.GetExecutingAssembly().GetName().Version;
                return string.Format("{4}, Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);

            }
        }

        public AgitoTestFormDeD()
        {
            InitializeComponent();
            Console.SetOut(new FormTextWriter(stringBuilder));

            EnableUIButtons(false);

            try
            {
                Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

                _product = new DeDProduct();

                ProductSettings ProductDef = ProductSettings.Load($"{_configFilePath}{FileNames.PRODUCT_SETTINGS}").Backup().Save();
                switch (ProductDef.PartHeightSensor)
                {
                    case ProductSettings.PartHeightSensors.BaumerOM20:
                        BaumerOM20Settings baumerSettings = BaumerOM20Settings.Load($"{_featuresPath}{FileNames.BAUMER}").Backup().Save();
                        Baumer = new MeasurePart_Baumer(baumerSettings);
                        break;
                    case ProductSettings.PartHeightSensors.BLTouch:
                        BLTouchSettings bLTouchSettings = BLTouchSettings.Load($"{_featuresPath}{FileNames.BLTOUCH}").Backup().Save();
                        BLTouch = new MeasurePart_BLTouch(bLTouchSettings);
                        break;
                    default:
                        throw new NotImplementedException("Product height sensor specified not recognized");
                }

                var CameraConfig = CameraSettings.Load($"{_featuresPath}{FileNames.CAMERA_CONFIG}");
                WView = new WeldView4(CameraConfig);

                GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);
                GatedEventBase.Subscribe(AppEvents.LaserEnable, LaserEnableHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorZOffset, PartHeightSensorZOffsetHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeight, PartHeightHandler);

                ToolheadDropdown.DataSource = toolheads;

                this.Text = VersionLabel;
                InitializeScreen();

                _product.MachineMaker.DoSoftInit();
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
            LoggingConfiguration loggingConfiguration = NLog.LogManager.Configuration;
            loggingConfiguration.AddRule(target: new NLog.Windows.Forms.RichTextBoxTarget() { TargetForm = this, TargetRichTextBox = richTextBox1 }, minLevel: NLog.LogLevel.Trace, maxLevel: NLog.LogLevel.Fatal);
            NLog.LogManager.ReconfigExistingLoggers();
        }

        private void Form1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _product.MachineMaker.Shutdown(true);
        }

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
                    DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
                    if (result == DialogResult.OK)
                    {
                        _product.ResetLatchedErrors();
                    }
                    break;
                case ErrorSeverity.Critical:
                    Logger.WriteError($"Critical Error: {args.Describe()}");
                    _product.AbortAll();

                    cbLaserAiming.Invoke((MethodInvoker)delegate ()
                     {
                         cbLaserAiming.Checked = false;
                     });

                    tbLaserPower.Invoke((MethodInvoker)delegate ()
                    {
                        tbLaserPower.Value = 0;
                    });

                    cbEnableLaser.Invoke((MethodInvoker)delegate ()
                    {
                        cbEnableLaser.Checked = false;
                    });

                    cbArgonValve.Invoke((MethodInvoker)delegate ()
                    {
                        cbArgonValve.Checked = false;
                    });

                    message = $"MACHINE ABORTED!\n " +
                        $"Please resolve and Press Reset Latched Errors\n" +
                        $"LOCATION: {args.Model}\n" +
                        $"DESCRIPTION: \n {args.Message}";
                    title = $"Critical Event: {args.Model}-{args.ErrorCode}";

                    result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
                    if (result == DialogResult.OK)
                    {
                        _product.ResetLatchedErrors();
                    }
                    break;
                default:
                    break;
            }
        }

        private void InitializeScreen()
        {
            tbZJogSpeed.Text = $"{_product.UserSettings.ZSpeed}";
            tbXYJogSpeed.Text = $"{_product.UserSettings.XYSpeed}";
            extruderUpDown.Value = (decimal)_product.UserSettings.ESpeed;

            tbT0offsetX.Text = $"{_product.ToolHeads[0].Settings.Offsets[0]:F3}";
            tbT0offsetY.Text = $"{_product.ToolHeads[0].Settings.Offsets[1]:F3}";
            tbT0offsetZ.Text = $"{_product.ToolHeads[0].Settings.Offsets[2]:F3}";
            tbToolOffset.Text = $"{_product.ToolHeads[0].Settings.ToolOffset:F3}";

            double D = Math.Sqrt(_product.LaserSettings.DesiredArea / 3.1415 * 4);
            tbxDesiredMeltPoolD.Text = $"{D:F2}";
            tbxMeltPoolCorrectionFactor.Text = $"{_product.LaserSettings.CorrectionFactor:F3}";

            double[] p00 = new double[] { double.Parse(tbP00x.Text), double.Parse(tbP00y.Text) };
            double[] p11 = new double[] { double.Parse(tbP11x.Text), double.Parse(tbP11y.Text) };


            double minX = 10000;
            double maxX = -10000;
            double minY = 10000;
            double maxY = -10000;
            foreach (var point in (_product as DeDProduct).BedLevelPoints.Points)
            {
                minX = Math.Min(point[0], minX);
                minY = Math.Min(point[1], minY);
                maxX = Math.Max(point[0], maxX);
                maxY = Math.Max(point[1], maxY);
            }

            tbP00x.Text = $"{minX}";
            tbP00y.Text = $"{minY}";
            tbP11x.Text = $"{maxX}";
            tbP11y.Text = $"{maxY}";

        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            _product.ActiveToolHeadId = ToolheadDropdown.SelectedIndex;
            HozzleSetTemp.Value = heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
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
        }

        private void btnResetLimit_Click(object sender, EventArgs e)
        {

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if (connected)
            {
                Logger.WriteInfo("Disconnecting ...");

                if (_product.IsConnected)
                {
                    CommonEvents.Processor.DoTask(new TaskEvent(this, CommonEvents.Disconnect));

                    if (_product is IAgitoProduct)
                    {
                        _product.StopStatusMonitor();  // I IAgitoProduct is in IHse280. Also this definition is in HSE280iBase but I think should be in a lower class?
                    }
                    else
                    {
                        throw new Exception($"Product is not an agito product.");
                    }
                }

                connected = false;
                btnConnect.Text = "Connect";
                //Logger.WriteInfo("Disconnected");
            }
            else
            {
                Logger.WriteInfo("Connecting ...");

                _product.Connect();                                 // Note: in the present architecture, all modules depend on product for error reporting and use literal calls, so it must be started first.

                if (!_product.IsConnected)
                {
                    //throw new Exception("Communication Failed");
                    Logger.WriteError("Communication Failed - Connect Aborted");
                    return;
                }

                CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.Connect));

                connected = true;

                if (!statusStripWorker.IsBusy)
                {
                    statusStripWorker.RunWorkerAsync();
                }


                // Initialize topo buttons to current topo if disabled or for T0 or T1
                CheckTopoState();

                btnConnect.Text = "Disconnect";

                Essentium3D.Hse.Models.HseBase.DisableEvents |= HseEvents.EXTRUDER_CURRENT_SATURATION;

                _product.Laser.Disable();
                cbEnableLaser.Checked = false;
                _product.Laser.GasValveOpen = false;
                cbArgonValve.Checked = false;


                lbLaserPower.Text = $"0";
                _product.Laser.PowerOverride = 100;
                tbarLaserOverride.Value = (int)_product.Laser.PowerOverride;
                lbLaserOverride.Text = "100";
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
                else
                    Logger.WriteError("Error Reading Topo State.");
            }
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            Logger.WriteDebug("Home_Click");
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

            _product.SetHomePositions(); //Home and SetOffsets


            // reset adjustments
            lbTotalAdjustment.Text = "0";

            _product.EnableAll();
            DisableAllHozzles();
            Essentium3D.Hse.Models.HseBase.DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;

            EnableUIButtons(true);
        }

        // Renamed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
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
                _product.GroupMoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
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
                Logger.WriteError(ex.ToString());
            }

        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            // I think the zero z should be in the hal and not on this level so we can have more control of it and its no up to the UI programmer to accidentally forget something. 
            _product.zWasManuallyZeroed = true;

            var z = _product.CurrentToolHead.Z;
            var currentPosition = z.Position;
            z.Disable();
            z.SetPosition(0);
            z.SetPositionLimits(z.MinPositionLimit, z.MaxPositionLimit - currentPosition);
            z.Enable();

            (_product as DeDProduct).SetSyncAxesPosition(0);

            // reset adjustments
            lbTotalAdjustment.Text = "0";
        }

        private string FileSourceNoExtension;
        private int LayerCount;
        private string LayerFileName(int layer) { return $"{FileSourceNoExtension}, Layer {layer}.gcode"; }
        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            var delimiters = new char[] { ' ', ',' };
            var file = string.Empty;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog1.FileName;
                file = Path.GetFileName(filePath);
                FileSourceNoExtension = Path.GetFileNameWithoutExtension(filePath);
                StreamReader In = new StreamReader(filePath);

                // Create destination folder for layer files
                _product.FileDirectory = Path.Combine(Path.GetDirectoryName(filePath), $"{FileSourceNoExtension}_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}");
                if (Directory.Exists(_product.FileDirectory))
                    Directory.Delete(_product.FileDirectory, true); // Delete old files to avoid confusion
                Thread.Sleep(200);
                Directory.CreateDirectory(_product.FileDirectory);

                // Create separate layer files
                bool FoundFirstLayer = false;
                LayerCount = 1;
                var OutfileName = Path.Combine(_product.FileDirectory, LayerFileName(LayerCount));
                StreamWriter Out = new StreamWriter(OutfileName, false);
                while (!In.EndOfStream)
                {
                    string s = In.ReadLine().ToLower();
                    string[] tokens = s.Split(' ');
                    if (tokens.Length == 6)                         // Target line looks like this:   ; Layer 1, Z = 0.300
                    {
                        if (tokens[0] == ";" && tokens[3] == "z" && tokens[1] == "layer")
                        {
                            if (FoundFirstLayer)                    // Ignore first layer label to put header in first layer file
                            {
                                Out.Close();
                                Out = new StreamWriter(Path.Combine(_product.FileDirectory, LayerFileName(++LayerCount)), false);
                            }
                            else
                                FoundFirstLayer = true;
                        }
                    }
                    Out.WriteLine(s);
                }
                In.Close();
                Out.Close();

                CurrentFile.Text = filePath;
            }
            btnPrint.Enabled = !string.IsNullOrEmpty(file);
        }

        private int _CurrentLayer = 0;
        public int CurrentLayer
        {
            get { return _CurrentLayer; }
            set
            {
                _CurrentLayer = value;
                this.Invoke((Action)(() =>
                {
                    CurrentLayerText.Text = _CurrentLayer.ToString();
                    CurrentLayerText?.Update();
                }));
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Do you have the correct topo selected for this print?", "Topo Status", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                EnableUIButtons(false);

                _product.StepMode = ON_OFF.OFF;
                _product.FeedrateOverride = 100;

                _product.ActiveToolHeadId = 0;
                CurrentLayer = 1;

                Task.Run(() =>
                {
                    if (!cbArgonValve.Checked)
                    {
                        this.Invoke((Action)(() =>
                        {
                            cbArgonValve.Checked = true;
                            Thread.Sleep(_product.Laser.GasValveOpenDelay);
                            // Allow flow to start before continuing
                        }));
                    }

                    AgitoNuburoLaser _laser = _product.Laser as AgitoNuburoLaser;

                    while (CurrentLayer <= LayerCount)
                    {
                        _product.FileName = LayerFileName(CurrentLayer);

                        if (cbAutoStartStop.Checked)
                            _product.StartDataLogging();

                        if (_product.IsAborted)
                            break;

                        if (_product.IsPaused)
                        {
                            _product.RestartCNC();
                        }
                        else
                        {
                            _product.StartCNC();
                        }
                        bool segmentsRemain = true;
                        bool isprinting = _product.IsPrinting;
                        int i = 0;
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
                                if ((i & 1) == 1)
                                {
                                    Logger.WriteDebug($"{_product.ReportExtruderRegisters()}, LE: {_laser.IsEnabled}, PE: {_laser.IsPulseEnabled}");
                                    Logger.WriteInfo(_product.ReportPrintProgress());
                                }
                                i = (i + 1) % 60; //Log every minute
                                //if (i == 0)
                                //{
                                //    Logger.WriteInfo($"{_product.ReportPrintProgress()}");
                                //}
                                isprinting = _product.IsPrinting;


                                Thread.Sleep(_product.CncSettings.PrintLoopPeriod ?? 1000);
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                                if (cbAutoStartStop.Checked)
                                    _product.StopDataLogging();
                            }
                        }

                        this.Invoke((Action)(() =>
                        {
                            tbarLaserOverride.Value = (int)_product.Laser.PowerOverride;
                        }));

                        Logger.WriteDebug($"{_product.ReportExtruderRegisters()}, LE: {_laser.IsEnabled}, PE: {_laser.IsPulseEnabled}");

                        _product.StopCNC();

                        if (CurrentLayer != LayerCount && !_product.IsAborted && !_product.CheckAxesErrors())
                        {
                            _product.AdjustZOffset();

                            this.Invoke((Action)(() =>
                            {
                                tbT0offsetZ.Text = $"{_product.ToolHeads[0].Offsets[2]:F3}";
                                tbT0offsetZ?.Update();
                            }));
                        }

                        CurrentLayer++;

                        // Put things in here that need to happen on exiting a print.
                        if (cbAutoStartStop.Checked)
                            _product.StopDataLogging();
                    }

                    Logger.WriteInfo($"Finished on:\n {_product.ReportPrintProgress()}");

                    _wireCounter += _product.ToolHeads[0].Extruder.Position;

                    if (cbArgonValve.Checked)
                    {
                        Thread.Sleep(2000);                         // Arbitrary wait time for cooling before turning off argon flow

                        cbArgonValve.Invoke((MethodInvoker)delegate ()
                        {
                            cbArgonValve.Checked = false;
                        });
                    }

                });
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
                Logger.WriteError("Motion Wait TimedOut");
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

        }

        private void DisableAllHozzles()
        {
            var currentActiveToolhead = _product.ActiveToolHeadId;

            _product.ActiveToolHeadId = 0;
            _product.ToolHeads[currentActiveToolhead].Heater.Disable();
            _product.ActiveToolHeadId = currentActiveToolhead;

            heaterEnabled[0] = false;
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
            btnSelectFile.Enabled = true;
            btnJogRelative.Enabled = enableDisable;
            btnJogToPoint.Enabled = enableDisable;
            btnAutoBedLevel.Enabled = enableDisable;
            btnExtrude.Enabled = enableDisable;
            btnRetract.Enabled = enableDisable;
            ToolheadXLimit.Enabled = false;
            btnResetLimit.Enabled = false;
            btnBedMapping.Enabled = false;//enableDisable;
            rbtnDisableTopo.Enabled = enableDisable;
            rbtnEnable_Topo.Enabled = false;//enableDisable;
            rbtnEnableT0_Topo.Enabled = false;// enableDisable;
            btnEnableHeater.Enabled = false;
            btnMapBedIteration.Enabled = false;
            btnBedLevel.Enabled = false;
            btnSaveOffset.Enabled = true;
            btnStartGridProbe.Enabled = false;
            cbBVLights.Enabled = false;
            cbArgonValve.Enabled = true;
            btnCloseRelay.Enabled = false;
            btnStartDataLogging.Enabled = false;
            btnStopDataLogging.Enabled = false;
            btnOpenLatestDataLog.Enabled = false;
            btnStopCNC.Enabled = false;
            btnPauseCNC.Enabled = false;
            btnResumeCNC.Enabled = false;
            btnDoStep.Enabled = false;
            cbStepMode.Enabled = false;
            btnUpFirstLayer.Enabled = false;
            btnDownFirstLayer.Enabled = false;
            _UIbuttonsStatus = enableDisable;
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            _product.AbortAll();
            _mreEvent.Reset();
            EnableUIButtons(true);
            cbLaserAiming.Checked = false;
            tbLaserPower.Value = 0;
            cbEnableLaser.Checked = false;
            Logger.WriteInfo("Aborted");
        }

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                ToolheadDropdown.Invoke((MethodInvoker)delegate
                {
                    ToolheadDropdown.Enabled = false;
                });
                _product.StartABL();
                ToolheadDropdown.Invoke((MethodInvoker)delegate
                {
                    ToolheadDropdown.Enabled = true;
                });
            });
        }

        private async void btnBedMapping_Click(object sender, EventArgs e)
        {
            await Task.Run(() => _product.BedMapping(_product.ActiveToolHeadId, null, null, new CancellationTokenSource().Token));
        }

        //readonly HSE_240 _product = new HSE_240();
        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.SetPosition(0);
            _product.CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, (double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
            _wireCounter += _product.CurrentToolHead.Extruder.Position;
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.SetPosition(0);
            _product.CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, (double)extruderUpDown.Value);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
            _wireCounter += _product.CurrentToolHead.Extruder.Position;
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _product.ResetLatchedErrors();
            Logger.WriteInfo("Latched Errors Reset");
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            _product.Recover();
            Logger.WriteInfo("Machine Recovered");
        }

        private async void btnStartTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();
            await Task.Run(() =>
            {
                if (!_product.StartTouchRoutine(double.Parse(tbToolOffset.Text)))
                {
                    Logger.WriteError("Fail Touch routine");
                }
            });
            tbT0offsetX.Text = $"{_product.ToolHeads[0].Offsets[0]:F3}";
            tbT0offsetY.Text = $"{_product.ToolHeads[0].Offsets[1]:F3}";
            tbT0offsetZ.Text = $"{_product.ToolHeads[0].Offsets[2]:F3}";
            tbToolOffset.Text = $"{_product.ToolHeads[0].Settings.ToolOffset:F3}";
        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            Logger.WriteInfo("Reseting User Programs");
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

        private void btnCheckSystem_Click(object sender, EventArgs e)
        {
            try
            {
                _product.CheckSystem();
                Logger.WriteInfo("System Checked");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
        }

        private async void btnPrepareMachine_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteInfo("Preparing Machine...");
                await Task.Run(() =>
                {
                    _product.PrepareMachine();
                });
                Logger.WriteInfo("Machine Ready");
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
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
                Logger.WriteError(ex.ToString());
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
                    Logger.WriteError($"Caught Exception in MonProc: {ex} {ex.StackTrace} {ex.InnerException}");
                }
            }
        }

        private bool bEStopPressed = false;

        private void updateStatusBar(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            try
            {
                var statusT0 = _product.ToolHeadStatusList[0] as AgitoDEDToolStatus;
                ICncStatus statusCNC = _product.CNCStatus;
                // ISyncBedStatus statusBed = _product.SyncBedStatus; // no syncronized bed on 240 may have to change hmi here AlexiE

                //Alarms
                //ISyncAxesAlarms alarmsSyncAxes = _product.SyncAxesAlarms; // no syncronized bed on 240 may have to change hmi here AlexiE
                AgitoDEDToolAlarms alarmsT0 = _product.ToolHeadAlarmsList[0] as AgitoDEDToolAlarms;
                IControllerAlarm alarmsController101 = _product.ControllerAlarmList[0];

                string sbText = stringBuilder.ToString();

                //if (debugText.Text.Length != sbText.Length)
                //{
                //    string diff = sbText.Substring(debugText.Text.Length);
                //    debugText.AppendText(diff);
                //    debugText.SelectionStart = debugText.Text.Length;
                //    debugText.ScrollToCaret();
                //}

                if (_product?.ToolHeads?.Count >= 1 && _product.IsConnected)
                {


                    X0Val.Text = $@"{statusT0.PositionX.Value}";
                    Y0Val.Text = $@"{statusT0.PositionY.Value}";
                    Z0Val.Text = $@"{statusT0.PositionZ.Value}";
                    E0Val.Text = $@"{statusT0.PositionE.Value:00.00}/{statusT0.ECurrent.Value:00.00} {statusT0.MotorOnE.Value}";

                    lbX0Home.Text = $@"{statusT0.HomingStatX.Value}";
                    lbY0Home.Text = $@"{statusT0.HomingStatY.Value}";
                    lbZ1Home.Text = $@"{statusT0.HomingStatZ.Value}";

                    lbLaserErrorSignal.Invoke((MethodInvoker)delegate ()
                    {
                        lbLaserErrorSignal.Text = _product.LaserErrorSignal.Value ? "On" : "Off";
                    });

                    lbWarningStatus.Invoke((MethodInvoker)delegate ()
                    {
                        lbWarningStatus.Text = $"{_product.LaserWarningSignal.Value}";
                    });

                    lbLaserStatus.Invoke((MethodInvoker)delegate ()
                    {
                        lbLaserStatus.Text = $"{_product.LaserStatus.Value}";
                    });

                    lbWireCounter.Invoke((MethodInvoker)delegate ()
                    {
                        lbWireCounter.Text = $"{_wireCounter:F2}";
                    });

                    //lblBedTempVal.Text = $@"{_product.IoBoard.GetHeaterTemperature(HeaterChannel.InnerBed)}/{_product.IoBoard.GetHeaterSetpoint(HeaterChannel.InnerBed)} {(ON_OFF)Convert.ToInt32(_product.IoBoard.GetHeaterEnabled(HeaterChannel.InnerBed))}";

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


                    //Sensors
                    Touch0Val.Text = $"{statusT0.TouchSensor.Value}";
                    WireTouchVal.Text = $"{statusT0.WireInContact.Value}";
                    if (statusT0.EStopPressed.Value != bEStopPressed)
                    {
                        bEStopPressed = statusT0.EStopPressed.Value;
                        btnStartLaser.Enabled = !bEStopPressed;
                        cbEnableLaser.Enabled = !bEStopPressed;
                        EStopPressed.Text = $"{statusT0.EStopPressed.Value}";
                        Logger.WriteInfo("EStop " + (bEStopPressed ? "Pressed" : "Released"));
                    }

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
                }
            }
            catch (AgitoException ex)
            {
                Logger.WriteError($"Caught AgitoException in Update Loop: {ex} {ex.StackTrace} {ex.InnerException}");
            }
            catch (ArgumentOutOfRangeException)
            {
            }
            catch (Exception ex)
            {
            }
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
            if (cbStepMode.Checked == true)
            {
                try
                {
                    _product.StepMode = ON_OFF.ON;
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
                    _product.StepMode = ON_OFF.OFF;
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
            try
            {
                Logger.WriteInfo($"Closing Relay {_product.CurrentToolHead.Heater.HeaterID}");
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
                Logger.WriteInfo($"Opening Relay {_product.CurrentToolHead.Heater.HeaterID}");
                _product.OpenSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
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

                    var probeResults = _product.GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), new CancellationTokenSource().Token, nSamples, minZ,
                                                                                                            dumpToCsv: cbSaveGridCSV.Checked, filenamePrefix: tbCSVPrefix.Text);

                    Console.WriteLine($"Result Matrix:\n{probeResults.ProbeMatrix.ToMatrixString()}");
                }
                catch
                {
                }
            });
        }

        private void btnSaveOffsets_Click(object sender, EventArgs e)
        {
            try
            {
                _product.ToolHeads[0].Settings.Offsets[0] = double.Parse(tbT0offsetX.Text);
                _product.ToolHeads[0].Settings.Offsets[1] = double.Parse(tbT0offsetY.Text);
                _product.ToolHeads[0].Settings.Offsets[2] = double.Parse(tbT0offsetZ.Text);
                _product.ToolHeads[0].Offsets = _product.ToolHeads[0].Settings.Offsets;
                _product.ToolHeads[0].Settings.ToolOffset = double.Parse(tbToolOffset.Text);

                (_product.ToolHeads[0].Settings as DeD.Settings.ToolheadT0Settings).Save();

                (_product.ToolHeads[0].Settings as DeD.Settings.ToolheadT0Settings).Save();

                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.PartHeightSensorXOffset, new DoubleArgs() { D = double.Parse(TouchOffsetX.Text) },
                                               new TaskEvent(this, AppEvents.PartHeightSensorYOffset, new DoubleArgs() { D = double.Parse(TouchOffsetY.Text) },
                                               new TaskEvent(this, AppEvents.PartHeightSensorZOffset, new DoubleArgs() { D = double.Parse(TouchOffsetZ.Text) }))));
            }
            catch (Exception ex)
            {
                Logger.WriteError($"{ex}");
            }
        }

        private void btnSaveMeltPoolConstants_Click(object sender, EventArgs e)
        {
            try
            {
                double D = double.Parse(tbxDesiredMeltPoolD.Text);
                double DesiredArea = 3.1415 / 4 * D * D;
                _product?.Laser?.SaveMeltPoolConstants(DesiredArea, double.Parse(tbxMeltPoolCorrectionFactor.Text));
            }
            catch (Exception ex)
            {
                Logger.WriteError($"{ex}");
            }
        }

        private void btnSetPartFan_Click(object sender, EventArgs e)
        {
            Logger.WriteInfo("No implementation for DeD.");
        }

        private void btnSetBVFans_Click(object sender, EventArgs e)
        {
            Logger.WriteInfo("No implementation for DeD.");
        }


        private void cbArgonValve_CheckedChange(object sender, EventArgs e)
        {

            try
            {
                if (_product.IsConnected)
                {
                    _product.Laser.GasValveOpen = cbArgonValve.Checked;
                }
            }
            catch (Exception)
            {

                throw;
            }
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

        private void cbBVLights_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                Logger.WriteInfo("Build Volume Lights Not Available on DeD");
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
                _product.ConnectAxes(); // This is Hse280iBase.Methods but should be put in a lower class. Alexie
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

                await Task.Run(() =>
                {
                    _product.CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);
                });

                bool comtSuccessful = true;

                if (_product.ToolHeads[0].X.IsCommutated)
                {
                    Logger.WriteInfo($" X0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" X0 Commutation Failed");
                    comtSuccessful &= false;
                }
                if (_product.ToolHeads[0].Y.IsCommutated)
                {
                    Logger.WriteInfo($" Y0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" Y0 Commutation Failed");
                    comtSuccessful &= false;
                }

                if (comtSuccessful)
                    EnableUIButtons(true);

            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.ToString());
            }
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

        double Gain => double.Parse(ConfigurationManager.AppSettings["PercentToWattsGain"]);
        double Offset => double.Parse(ConfigurationManager.AppSettings["PercentToWattsOffset"]);

        double GetWattsFromPercentage(int value)
        {
            double watts = Gain * value + Offset;
            watts = Math.Max(watts, 0);
            return watts;
        }

        private bool LaserEnabled = false;
        private void cbEnableLaser_CheckedChanged(object sender, EventArgs e)
        {
            if (LaserEnabled != cbEnableLaser.Checked)
            {
                if (bEStopPressed)
                {
                    cbEnableLaser.Checked = false;
                }
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.LaserEnable, new BoolArgs() { B = cbEnableLaser.Checked }));
            }
        }

        private void LaserEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Sender != this)
            {
                cbEnableLaser.Invoke((MethodInvoker)delegate
                {
                    LaserEnabled = Args.B;
                    cbEnableLaser.Checked = Args.B;

                    if (!LaserEnabled)
                    {
                        tbLaserPower.Value = 0;
                        lbLaserPower.Text = $"{GetWattsFromPercentage(tbLaserPower.Value)}";
                        lbVolts.Text = $"{tbLaserPower.Value / 10.0}";
                    }
                });
            }
        }

        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            TouchOffsetX.Invoke((MethodInvoker)delegate ()
            {
                TouchOffsetX.Text = $"{Args.D:F3}";
            });
        }

        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            TouchOffsetY.Invoke((MethodInvoker)delegate ()
            {
                TouchOffsetY.Text = $"{Args.D:F3}";
            });
        }

        private void PartHeightSensorZOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            TouchOffsetZ.Invoke((MethodInvoker)delegate ()
            {
                TouchOffsetZ.Text = $"{Args.D:F3}";
            });
        }

        private void PartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeight.Invoke((MethodInvoker)delegate ()
            {
                PartHeight.Text = $"{Args.D:F3}";
            });
        }

        private void cbLaserAiming_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbLaserAiming.Checked)
                {
                    _product.Laser.StartAiming();
                }
                else
                {
                    _product.Laser.StopAiming();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void tbLaserPower_Scroll(object sender, EventArgs e)
        {
            try
            {
                _product.Laser.SetPower(tbLaserPower.Value);
                lbLaserPower.Text = $"{GetWattsFromPercentage(tbLaserPower.Value)}";
                lbVolts.Text = $"{tbLaserPower.Value / 10.0}";
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnStartLaser_Click(object sender, EventArgs e)
        {
            try
            {
                int testTime = int.Parse(nudTestTime.Text);
                _product.Laser.SetPower(tbLaserPower.Value);
                lbLaserPower.Text = $"{GetWattsFromPercentage(tbLaserPower.Value)}";
                lbVolts.Text = $"{tbLaserPower.Value / 10.0}";
                _product.Laser.StartLaser();
                Task.Delay(testTime).Wait();
                _product.Laser.StopLaser();
                _product.Laser.SetPower(0);
                tbLaserPower.Value = 0;
                lbLaserPower.Text = $"{GetWattsFromPercentage(tbLaserPower.Value)}";
                lbVolts.Text = $"{tbLaserPower.Value / 10.0}";
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.Message);
            }
        }

        private void btnForceZPos_Click(object sender, EventArgs e)
        {
            try
            {
                double newPos = (double)nupForceZPosition.Value;
                if (_product.IsConnected)
                {
                    _product.zWasManuallyZeroed = true;

                    var z = _product.CurrentToolHead.Z;
                    var currentPosition = z.Position;
                    z.Disable();
                    z.SetPosition(newPos);
                    z.SetPositionLimits(z.MinPositionLimit, z.MaxPositionLimit - currentPosition + newPos);
                    z.Enable();

                    (_product as DeDProduct).SetSyncAxesPosition(newPos);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex.Message);
            }

        }

        private void btnCreateABLPoints_Click(object sender, EventArgs e)
        {
            try
            {
                double[] p00 = new double[] { double.Parse(tbP00x.Text), double.Parse(tbP00y.Text) };
                double[] p11 = new double[] { double.Parse(tbP11x.Text), double.Parse(tbP11y.Text) };

                var points = ABLConfigurator.Get5PointsFromCorners(p00, p11);
                (_product as DeDProduct).BedLevelPoints.Points = points;
                (_product as DeDProduct).BedLevelPoints.Save();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private async void btnFind0Bed_Click(object sender, EventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.FindBed));
        }

        private void btnDeployBLT_Click(object sender, EventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.MeasurePartPrepare));
        }

        private void btnStowBLT_Click(object sender, EventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.MeasurePartDone));
        }

        private void btnMoveToBLTouch_Click(object sender, EventArgs e)
        {
            if (_product.IsConnected)
            {
                _product.BLTouchAndHeadMove(true);
            }
        }

        private void btnMoveToHead_Click(object sender, EventArgs e)
        {
            if (_product.IsConnected)
            {
                _product.BLTouchAndHeadMove(false);
            }
        }

        double _wireCounter;

        private void btnResetWire_Click(object sender, EventArgs e)
        {
            _wireCounter = 0;
        }

        private void btnDisable_Click(object sender, EventArgs e)
        {
            try
            {
                if (_product.IsConnected)
                {
                    _product.CurrentToolHead.Extruder.Disable();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void tbarLaserOverride_Scroll(object sender, EventArgs e)
        {
            try
            {
                if (_product.IsConnected)
                {
                    _product.Laser.PowerOverride = (uint)tbarLaserOverride.Value;
                    lbLaserOverride.Text = $"{tbarLaserOverride.Value}";
                }

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void btnSetOrigin_Click(object sender, EventArgs e)
        {
            _product.SetOrigin();
            tbT0offsetX.Text = $"{_product.ToolHeads[0].Offsets[0]:F3}";
            tbT0offsetY.Text = $"{_product.ToolHeads[0].Offsets[1]:F3}";
        }

        #region IDescribe

        public void Log(string message)
        {
            Logger.WriteDebug(message);
        }

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface}{typeof(AgitoTestFormDeD).Name}"; }

        #endregion

        private void btnMeasureHeight_Click(object sender, EventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.MeasurePartPrepare, new BaseArgs(),
                                           new TaskEvent(this, AppEvents.MeasurePartHeight, new DoubleArgs() { D = _product.CurrentToolHead.Z.Position })));
        }
    }
}

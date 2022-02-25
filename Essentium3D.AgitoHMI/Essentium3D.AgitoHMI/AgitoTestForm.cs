using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Data;

namespace Essentium3D.AgitoHMI
{
    public partial class AgitoTestForm : Form
    {
        private string filePath = string.Empty;
        private bool connected;
        private bool _UIbuttonsStatus;
        private readonly IHse280 _product;
        private readonly bool[] heaterEnabled = { false, false };
        private readonly int[] heaterTemps = { 220, 220 };
        private readonly string[] toolheads = new string[] { "Toolhead 0", "Toolhead 1" };
        private readonly string[] calTypes = { "Small", "Large", "Flat", "FlatCalcY" };
        //private readonly CalibrationType[] calTypesEnum = { CalibrationType.SmallToolhead, CalibrationType.LargeToolhead, CalibrationType.FlatSensor, CalibrationType.FlatSensorCalcY };
        double permanentAdjust;
        double dynamicAdjust;
        private bool _helpOpen;
        private readonly ManualResetEvent _mreEvent = new ManualResetEvent(true);
        readonly StringBuilder stringBuilder = new StringBuilder();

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

        public AgitoTestForm()
        {
            InitializeComponent();
            Console.SetOut(new FormTextWriter(stringBuilder));

            EnableUIButtons(false);

            try
            {
                _product = DataManager.Instance.Setup<Hse280iProduct>(new Hse280iProduct());
            }
            catch (Exception ex)
            {
                string message = "Please resolve\n" +
                                 $"{ex.Message}\n{ex.InnerException.Message}";
                string title = $"Loading Exception";
                DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

            _product.CriticalEvent += HAL_EventHandler_CriticalEvent;
            _product.NonCriticalEvent += HAL_EventHandler_NonCriticalEvent;

            ToolheadDropdown.DataSource = toolheads;
            T0CalType.DataSource = calTypes.Clone();
            T1CalType.DataSource = calTypes.Clone();

            this.Text = VersionLabel;
            InitializeScreen();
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
            if (_product.IsConnected)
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
            tbZJogSpeed.Text = $"{_product.UserParameters.ZSpeed}";
            tbXYJogSpeed.Text = $"{_product.UserParameters.XYSpeed}";
            tbXoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[0]}";
            tbYoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[1]}";
            tbZoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[2]}";
            tbHoffsetT1.Text = $"{_product.ToolHeads[1].Offsets[3]}";
            extruderUpDown.Value = (decimal)_product.UserParameters.ESpeed;

            //tbAutoT0X.Text = $"{product.CalibrationParameters.T0StartX:F2}";
            //tbAutoT0Y.Text = $"{product.CalibrationParameters.T0StartY:F2}";
            //tbAutoT0Z.Text = $"{product.CalibrationParameters.T0StartZ:F2}";

            //tbAutoT1X.Text = $"{product.CalibrationParameters.T1StartX:F2}";
            //tbAutoT1Y.Text = $"{product.CalibrationParameters.T1StartY:F2}";
            //tbAutoT1Z.Text = $"{product.CalibrationParameters.T1StartZ:F2}";

            //tbACIncCoarse.Text = $"{product.CalibrationParameters.CoarseIncrement}";
            //tbACIncFine.Text = $"{product.CalibrationParameters.FineIncrement}";

            //tbACGridNCoarse.Text = $"{product.CalibrationParameters.CoastGridN}";
            //tbACGridNFine.Text = $"{product.CalibrationParameters.FineGridN}";

            //tbACSmallIncCoarse.Text = $"{product.CalibrationParameters.CoarseIncrementSmall}";
            //tbACSmallIncFine.Text = $"{product.CalibrationParameters.FineIncrementSmall}";

            //tbACSmallGridNCoarse.Text = $"{product.CalibrationParameters.CoastGridNSmall}";
            //tbACSmallGridNFine.Text = $"{product.CalibrationParameters.FineGridNSmall}";

            //tbAutoMinZ.Text = $"{product.CalibrationParameters.MinZ:F3}";
            //tbAutoRefTemp0.Text = $"{product.CalibrationParameters.refTemp:F3}";
            //tbAutoRefTemp1.Text = $"{product.CalibrationParameters.refTemp1:F3}";

            //T0CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == product.CalibrationParameters.T0CalibrationMethod);
            //T1CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == product.CalibrationParameters.T1CalibrationMethod);

            tbACFlatInc.Text = $"{_product.CalibrationParameters.FlatIncrement:F3}";
            tbACFlatN.Text = $"{_product.CalibrationParameters.FlatNumberOfPoints}";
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
                _product.DisableHeater();

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                _product.EnableHeater();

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

                    if (_product is IAgitoProduct)
                    {
                        (_product).StopRefreshData();
                    }
                    else
                    {
                        throw new Exception($"Product is not an agito product.");
                    }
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
                    (_product).StartRefreshData();
                }
                else
                {
                    throw new Exception($"Product is not an agito product.");
                }

                connected = true;

                if (!statusStripWorker.IsBusy)
                {
                    statusStripWorker.RunWorkerAsync();
                }


                // Initialize topo buttons to current topo if disabled or for T0 or T1
                CheckTopoState();
                btnConnect.Text = "Disconnect";

                // Initialize the Z offset variables
                dynamicAdjust = _product.DynamicZOffset;

                _product.DisableEvents |= HSE_Events.EXTRUDER_CURRENT_SATURATION;
                //Logger.WriteLine("Connected");
            }

            //enable/disable buttons
            EnableUIButtons(connected);
        }

        void CheckTopoState()
        {
            //TODO: Add TopoCheck to StatusHandler
            if (connected && _product.IsConnected)
            {
                TopoState currentTopo = _product.TopoEnable;
                if (currentTopo == TopoState.Disabled)
                {
                    rbtnDisableTopo.Checked = true;
                }
                else if (currentTopo == TopoState.Enabled)
                {
                    rbtnEnableTopo.Checked = true;
                }
                else
                {
                    Logger.WriteLine("Error Reading Topo State.");
                }
            }
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            _product.TopoEnable = TopoState.Disabled;

            EnableUIButtons(false);
            bool isHomeRoutineSuccesful = false;

            await Task.Run(() =>
            {
                isHomeRoutineSuccesful = _product.HomeAll();
                while (_product.IsHoming)
                {
                    Thread.Sleep(500);
                }
            });

            if (isHomeRoutineSuccesful)
            {
                _product.SetHomePositions();
            }
            else
            {
                Logger.WriteLine("Homing Sequence was not successful!");
            }


            LimitValue.Text = "Default";
            _product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            _product.ToolHeads[1].X.SetPositionLimits(150, 905);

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
            var z = _product.CurrentToolHead.Z;
            z.Disable();
            //((HSE280iBase)product).Z2.Disable();
            //((HSE280iBase)product).Z3.Disable();
            z.SetPosition(0);
            //((HSE280iBase)product).Z3.Enable();
            //((HSE280iBase)product).Z2.Enable();
            z.Enable();

            // reset adjustments
            lbTotalAdjustment.Text = "0";
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            string file = string.Empty;

            openFileDialog1.Filter = "GCode files|*.txt;*.nc;*.gcode|All files (*.*)|*.*";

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
                    // If Topo is enabled zero out the Z cal parameters for T1.
                    if (_product.TopoEnable == TopoState.Enabled)
                        _product.ToolHeads[1].Offsets = new double[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), 0, double.Parse(tbHoffsetT1.Text) };
                    else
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
                _product.EnableHeater();
                _product.ActiveToolHeadId = 1;
                _product.EnableHeater();
                _product.ActiveToolHeadId = currentActiveToolhead;

                Task.Run(() =>
                {
                    if (cbAutoStartStop.Checked)
                        _product.StartDataLogging();
                    _product.StartCNC();

                    bool isPrinting = _product.IsPrinting;

                    while (isPrinting)
                    {
                        try
                        {
                            (_product).FillBuffer();

                            if (_product.IsAborted)
                            {
                                break;
                            }

                            Logger.WriteLine($"{(_product)?.ReportPrintProgress()}");

                            isPrinting = _product.IsPrinting;

                            if (_product.MCodeBedRequest)
                            {
                                _product.MCodeBedRequest = false;
                            }
                            if (_product.MCodeIR1Request)
                            {
                                _product.MCodeIR1Request = false;
                            }
                            if (_product.MCodeIR2Request)
                            {
                                _product.MCodeIR2Request = false;
                            }
                            if (_product.MCodeFFRequest)
                            {
                                _product.MCodeFFRequest = false;
                            }

                            Thread.Sleep(_product.CNCParameters.PrintLoopPeriod ?? 1000);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteLine($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                        }
                    }
                    if (cbAutoStartStop.Checked)
                        _product.StopDataLogging();
                    ((HSE280iBase)_product).CloseGCodeStream();

                    // If checked, commit any dynamic offset accumulated during a print to permanent offset. 
                    if (commitDynamicZAdjust.Checked)
                    {
                        var z = _product.CurrentToolHead.Z;
                        z.Disable();

                        // Set the new permanent z position. 
                        // The DynamicZOffset will not be applied at this point because it is zeroed if not in a print.  
                        _product.ToolHeads[0].Z.SetPosition(z.Position + _product.DynamicZOffset);

                        z.Enable();

                        // Update the two adjustment variables 
                        permanentAdjust += _product.DynamicZOffset;

                        _product.DynamicZOffset = 0;
                        dynamicAdjust = 0;

                        // Update the label
                        //lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";

                    }
                });


                //DisableAllHozzles();
                //EnableUIButtons(true);
            }
        }

        private void DisableAllHozzles()
        {
            int currentActiveToolhead = _product.ActiveToolHeadId;
            _product.ActiveToolHeadId = 0;
            _product.DisableHeater();
            _product.ActiveToolHeadId = 1;
            _product.DisableHeater();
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
            btnAutoBedLevel.Enabled = enableDisable;
            btnExtrude.Enabled = enableDisable;
            btnRetract.Enabled = enableDisable;
            ToolheadXLimit.Enabled = enableDisable;
            btnResetLimit.Enabled = enableDisable;
            btnBedMapping.Enabled = enableDisable;
            rbtnDisableTopo.Enabled = enableDisable;
            rbtnEnableTopo.Enabled = enableDisable;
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

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            if (_product.ActiveToolHeadId == 0)
            {
                //product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
                _product.ToolHeads[0].Extruder.Disable();
                Task.Run(() =>
                {
                    ToolheadDropdown.Invoke((MethodInvoker)delegate
                    {
                        ToolheadDropdown.Enabled = false;
                    });
                    _product.AutoBedLevel(true);
                    ToolheadDropdown.Invoke((MethodInvoker)delegate
                    {
                        ToolheadDropdown.Enabled = true;
                    });
                });
            }
            else
            {
                Logger.WriteLine("ABL not supported on toolheads other than T0, please select T0");
            }

            // reset adjustments
            lbTotalAdjustment.Text = "0";
        }

        private void btnBedMapping_Click(object sender, EventArgs e)
        {
            Task.Run(() => (_product as Hse280iProduct).BedMappingWithABL(_product.ActiveToolHeadId, true));
            //Task.Run(() => product.BedMapping(product.ActiveToolHeadId));
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.SetPosition(0);
            _product.CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, (double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.Stop();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            _product.CurrentToolHead.Extruder.SetPosition(0);
            _product.CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, (double)extruderUpDown.Value);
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
            Logger.WriteLine("Latched Errors Reset");
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            _product.Recover();
            Logger.WriteLine("Machine Recovered");
        }

        private async void btnStartTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();
            _product.StartTouchRoutine();

            Logger.WriteLine($"Touch Routine on T{_product.ActiveToolHeadId} started");

            var t = await Task.Run(() =>
            {
                while (_product.IsTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                    {
                        return true;
                    }

                    Logger.WriteLine($"Sensor: {_product.CurrentToolHead.TouchSensor.Get()}");
                }

                Logger.WriteLine($"Sample: {_product.GetTouchSample()}");

                return true;
            });
        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            _product.ResetControllerPrograms();
            Logger.WriteLine("Reseting User Programs");

        }

        private void btnUpFirstLayer_Click(object sender, EventArgs e)
        {
            var z = _product.CurrentToolHead.Z;

            if (_product.IsPrinting || _product.IsPrintPaused)
            {
                // Max amount we can change in one instance. 
                //z.MapErrOffset = (double)numUDfirstLayer.Value;
                _product.DynamicZOffset = _product.DynamicZOffset + (double)numUDfirstLayer.Value;

                dynamicAdjust += (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj + (double)numUDfirstLayer.Value:F3}";
            }
            else
            {
                z.Disable();

                _product.ToolHeads[0].Z.SetPosition(z.Position + (double)numUDfirstLayer.Value);

                z.Enable();

                permanentAdjust += (double)numUDfirstLayer.Value;
                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj + (double)numUDfirstLayer.Value:F3}";
            }
            lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";
        }

        private void btnDownFirstLayer_Click(object sender, EventArgs e)
        {
            var z = _product.CurrentToolHead.Z;

            if (_product.IsPrinting || _product.IsPrintPaused)
            {
                // Max amount we can change in one instance. 
                // z.MapErrOffset = -(double)numUDfirstLayer.Value; // Need to get rid of all the MapErrOffset code if it works in the UP.
                _product.DynamicZOffset = _product.DynamicZOffset - (double)numUDfirstLayer.Value;

                dynamicAdjust -= (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj - (double)numUDfirstLayer.Value:F3}";
            }
            else
            {
                z.Disable();

                _product.ToolHeads[0].Z.SetPosition(z.Position - (double)numUDfirstLayer.Value);

                z.Enable();

                permanentAdjust -= (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj - (double)numUDfirstLayer.Value:F3}";
            }
            lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";
        }

        private void btnSynceEnable_Click(object sender, EventArgs e)
        {
            _product.SyncAxes_Enable();
            Logger.WriteLine("SyncAxes Enable");
        }

        private void btnSyncDisable_Click(object sender, EventArgs e)
        {
            _product.SyncAxes_Disable();
            Logger.WriteLine("SyncAxes Disable");
        }

        private void btnSyncRestart_Click(object sender, EventArgs e)
        {
            try
            {
                _product.SyncAxes_Reset();
                Logger.WriteLine("SyncAxes Restarted");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.Message);
            }

        }

        private void btnSyncAbort_Click(object sender, EventArgs e)
        {
            _product.SyncAxes_Abort();
            Logger.WriteLine("SyncAxes Aborted");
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
                    (_product as Hse280iProduct).PrepareMachine();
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
                _product.StartDataLogging();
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
                _product.StopDataLogging();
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
                _product.OpenLatestDataLog();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void MonProc(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            while (!worker?.CancellationPending ?? false)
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

            e.Cancel = true;
        }

        private void updateStatusBar(object sender, ProgressChangedEventArgs e)
        {
            try
            {
                //IProduct p = _product as IProduct;
                /*
                int initialToolhead = product.ActiveToolHead;
                product.ActiveToolHead  = 0;
                PrinterImage imageT0 = (PrinterImage)product.GetStatus();
                product.ActiveToolHead = 1;
                PrinterImage imageT1 = (PrinterImage)product.GetStatus();
                product.ActiveToolHead = initialToolhead;
                */

                IToolHeadStatus statusT0 = _product.ToolHeadStatusList[0];
                IToolHeadStatus statusT1 = _product.ToolHeadStatusList[1];
                ICNCStatus statusCNC = _product.CNCStatus;
                ISyncBedStatus statusBed = _product.SyncBedStatus;

                //Alarms
                //IHAL_EventHandler alarms = (_product.HAL_EventHandler as HSE240EventHandler); // For now. 
                ISyncAxesAlarms alarmsSyncAxes = _product.SyncAxesAlarms;
                IToolHeadAlarms alarmsT0 = _product.ToolHeadAlarmsList[0];
                IToolHeadAlarms alarmsT1 = _product.ToolHeadAlarmsList[1];
                IControllerAlarm alarmsController101 = _product.ControllerAlarmList[0];
                IControllerAlarm alarmsController103 = _product.ControllerAlarmList[1];

                string sbText = stringBuilder.ToString();

                if (debugText.Text.Length != sbText.Length)
                {
                    string diff = sbText.Substring(debugText.Text.Length);
                    debugText.AppendText(diff);
                    debugText.SelectionStart = debugText.Text.Length;
                    debugText.ScrollToCaret();
                }

                if (_product?.ToolHeads?.Count >= 2 && _product.IsConnected && connected)
                {
                    X1Val.Text = $@"{statusT1.PositionX.Value}";
                    Y1Val.Text = $@"{statusT1.PositionY.Value}";
                    Z1Val.Text = $@"{statusT1.PositionZ.Value} {statusBed.PositionZ2.Value} {statusBed.PositionZ3.Value}";
                    E1Val.Text = $@"{statusT1.PositionE.Value}/{statusT1.ECurrent.Value}";
                    T1Val.Text = $@"{statusT1.HTemperature.Value}/{statusT1.HTargetTemperature.Value} {(statusT1.HEnable.Value)}";

                    lbX1Home.Text = $@"{statusT1.HomingStatX.Value}";
                    lbY1Home.Text = $@"{statusT1.HomingStatY.Value}";

                    X0Val.Text = $@"{statusT0.PositionX.Value}";
                    Y0Val.Text = $@"{statusT0.PositionY.Value}";
                    Z0Val.Text = $@"{statusT0.PositionZ.Value}";
                    E0Val.Text = $@"{statusT0.PositionE.Value}/{statusT0.ECurrent.Value}";
                    T0Val.Text = $@"{statusT0.HTemperature.Value}/{statusT0.HTargetTemperature.Value} {(statusT0.HEnable.Value)}";

                    lbX0Home.Text = $@"{statusT0.HomingStatX.Value}";
                    lbY0Home.Text = $@"{statusT0.HomingStatY.Value}";
                    lbZ1Home.Text = $@"{statusT0.HomingStatZ.Value}";

                    BtnReset.ForeColor = _product.IsAborted ? Color.Red : Color.Black;

                    lbZ2Home.Invoke((MethodInvoker)delegate ()
                    {
                        lbZ2Home.Text = $"{statusBed.HomingStatZ2.Value}";
                    });

                    lbZ3Home.Invoke((MethodInvoker)delegate ()
                    {
                        lbZ3Home.Text = $"{statusBed.HomingStatZ3.Value}";
                    });

                    lbSyncStatus.Invoke((MethodInvoker)delegate ()
                    {
                        lbSyncStatus.Text = $"{alarmsSyncAxes.IsSynchronized.Value}";
                        lbSyncStatus.ForeColor = !alarmsSyncAxes.IsSynchronized.Value ? Color.Red : Color.Black;
                        jogPointZ.BackColor = !alarmsSyncAxes.IsSynchronized.Value ? Color.Red : Color.White;
                        jogRelativeZ.BackColor = !alarmsSyncAxes.IsSynchronized.Value ? Color.Red : Color.White;
                    });

                    lbFeedrate.Invoke((MethodInvoker)delegate ()
                    {
                        lbFeedrate.Text = $@"{_product.Feedrate}";

                    });

                    lbFeedrateOverride.Invoke((MethodInvoker)delegate ()
                    {
                        lbFeedrateOverride.Text = $@"{statusCNC.FeedRateOverride.Value}";
                    });

                    lbRelay.Invoke((MethodInvoker)delegate ()
                    {
                        lbRelay.Text = $@"{_product.ToolHeadAlarmsList[_product.ActiveToolHeadId].HozzleSafety.Value}";
                    });

                    lbKValue.Invoke((MethodInvoker)delegate ()
                    {
                        switch (_product.CurrentToolHead.ID)
                        {
                            case HSE_ToolHeadID.T0:
                                lbKValue.Text = $@"{statusT0.KValue.Value}";
                                break;
                            case HSE_ToolHeadID.T1:
                                lbKValue.Text = $@"{statusT1.KValue.Value}";
                                break;
                            default:
                                break;
                        }

                    });

                    //Sensors
                    Touch0Val.Text = $@"{statusT0.TouchSensor.Value}";
                    Touch1Val.Text = $@"{statusT1.TouchSensor.Value}";
                    lbCalVal.Text = $@"{_product.CalibrationSensor.Get()}";
                    lbPressureVal.Text = $@"{_product.PressureSensorStatus.Value}";
                    lbVacuumVal.Text = $@"{_product.VacuumBedStatus.Value}";

                    string loggerStr = "";
                    switch (_product.LoggerState.Value)
                    {
                        case LoggerState.NOT_LOGGING:
                            loggerStr = "Off";
                            break;
                        case LoggerState.LOGGING:
                            loggerStr = "Enabled";
                            break;
                        case LoggerState.TEMPORARY_PAUSED:
                            loggerStr = "Paused";
                            break;
                        default:
                            break;
                    }
                    lbLoggerEnabled.Text = loggerStr;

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
                    //CheckTopoState();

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
                _product.UnPauseCNC();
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
            ((HSE280iBase)_product).CalibrationMinZ = double.Parse(tbCalMinZ.Text);

            var t = Task.Run(() =>
            {
                Logger.WriteLine($"Waiting for hozzle to settle at ref temp");

                var refTemp = _product.UserParameters.ToolheadStandbyTemps[_product.ActiveToolHeadId];

                // heat hozzle to reference temp to account for thermal expansion
                _product.CurrentToolHead.Heater.Enable();
                _product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.CurrentToolHead.Heater.GetTemp() - _product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreEvent.WaitOne(100))
                        return;
                }

                _product.StartCalibrationTouchRoutine();
                Logger.WriteLine($"Touch Routine on Calibration Sensor started");

                while (!_product.IsCalibrationTouchActive && _product.IsSynchronized)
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
            var shh = (HSE280iBase)_product;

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

                    _mreEvent.Set();

                    //double refTemp = product.CalibrationParameters.refTemp;
                    //if (product.ActiveToolHeadId == 1)
                    //    refTemp = product.CalibrationParameters.refTemp1;

                    // heat hozzle to reference temp to account for thermal expansion
                    //product.CurrentToolHead.Heater.SetTemp(refTemp);
                    _product.CurrentToolHead.Heater.Enable();
                    _product.CurrentToolHead.Extruder.Disable();

                    // wait for hozzle heat up or cool down
                    while (Math.Abs(_product.CurrentToolHead.Heater.GetTemp() - _product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return;
                    }

                    var probeResults = (_product).GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), nSamples, minZ,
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
                // Disable topo
                _product.TopoEnable = TopoState.Disabled;

                //product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                //product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                //product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                //product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                //product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                //product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                //product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                //product.CalibrationParameters.MinZ = double.Parse(tbAutoMinZ.Text);
                //product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                //product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                //product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationParameters.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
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
            }
        }

        private void btnSaveCalConfig_Click(object sender, EventArgs e)
        {
            try
            {
                //product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                //product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                //product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                //product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                //product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                //product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                //product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                _product.CalibrationParameters.MinZ = double.Parse(tbAutoMinZ.Text);
                //product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                //product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                //product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationParameters.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }

            string machineParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.CALIBRATION_PARAMS}";
            File.WriteAllText(machineParamsPath, JsonConvert.SerializeObject(_product.CalibrationParameters, Formatting.Indented));
        }

        private void cbVacuumBed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                _product.VacuumBed.Set(cbVacuumBed.Checked);
                string state = cbVacuumBed.Checked ? "Enabled" : "Disabled";
                Logger.WriteLine($"Vacuum Bed {state}");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void rbtnDisableTopo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnDisableTopo.Checked)
                _product.TopoEnable = TopoState.Disabled;
        }
      
        private void rbtnEnableTopo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableTopo.Checked)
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

                //product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                //product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                //product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                //product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                //product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                //product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                //product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                //product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                //product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                //product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                //product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                //product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                //product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                //product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                //product.CalibrationParameters.MinZ = double.Parse(tbAutoMinZ.Text);
                //product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                //product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                //product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                //product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                _product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                _product.CalibrationParameters.FlatNumberOfPoints = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }
            //if (product.CalibrationParameters.T0CalibrationMethod != CalibrationType.FlatSensor ||
            //    product.CalibrationParameters.T1CalibrationMethod != CalibrationType.FlatSensor)
            //{
            //    MessageBox.Show("Trigger Distance Calibration needs FlatSensor calibration to be setup", "ZPrime Calibration", MessageBoxButtons.OK);
            //}
            //else
            //{
            //    _mreEvent.Set();

            //    Task.Run(() => 
            //    {
            //        //double refTemp = product.CalibrationParameters.refTemp;
            //        //if (product.ActiveToolHeadId == 1)
            //        //    refTemp = product.CalibrationParameters.refTemp1;

            //        // heat hozzle to reference temp to account for thermal expansion
            //        product.CurrentToolHead.Heater.SetTemp(refTemp);
            //        product.CurrentToolHead.Heater.Enable();
            //        product.CurrentToolHead.Extruder.Disable();

            //        // wait for hozzle heat up or cool down
            //        while (Math.Abs(product.CurrentToolHead.Heater.GetTemp() - product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
            //        {
            //            if (!_mreEvent.WaitOne(100))
            //                return;
            //        }

            //        product.TriggerDistanceCalibration();

            //    });
            //}
        }

        private void cbBVLights_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                _product.BuildVolumeLights[0].Set(cbBVLights.Checked);
                _product.BuildVolumeLights[1].Set(cbBVLights.Checked);
                string state = cbBVLights.Checked ? "Enabled" : "Disabled";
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
                (_product).ConnectAxes();
                Logger.WriteLine($"Connecting All Axes...");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnCommutateAxes_Click(object sender, EventArgs e)
        {
            try
            {
                EnableUIButtons(false);
                Logger.WriteLine($"Commutating X Y Axes...");
                (_product).CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);
                Thread.Sleep(1000);

                bool comtSuccessful = true;
                foreach (IToolHeadHSE th in _product.ToolHeads)
                {
                    Logger.WriteLine($" {th.ID}");
                    if (th.X.IsCommutated)
                    {
                        Logger.WriteLine($" X{(int)th.ID} Commutation Successful");
                    }
                    else
                    {
                        Logger.WriteLine($" X{(int)th.ID} Commutation Failed");
                        comtSuccessful &= false;
                    }
                    if (th.Y.IsCommutated)
                    {
                        Logger.WriteLine($" X{(int)th.ID} Commutation Successful");
                    }
                    else
                    {
                        Logger.WriteLine($" Y{(int)th.ID} Commutation Failed");
                        comtSuccessful &= false;
                    }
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
            (_product as HSE280iBase)?.SaveOffsets((double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text)));

            _product.ToolHeads[1].Offsets = new[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text), double.Parse(tbHoffsetT1.Text) };
        }

        private void btnLoadUserPrograms_Click(object sender, EventArgs e)
        {
            string file101 = string.Empty;
            string file103 = string.Empty;

            openFileDialog1.Filter = "User Program files|*.cupb2|All files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file101 = openFileDialog1.FileName;
            }
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file103 = openFileDialog1.FileName;
            }

            if (file101 != string.Empty && file103 != string.Empty)
            {
                Console.WriteLine($"{file101} {file103}");
                connected = false;
                Thread.Sleep(1000);
                (_product as HSE280iBase)?.LoadUserProgram(file101, file103);
            }
            else
            {
                return;
            }

            Task.Run(() =>
            {
                while (!(_product as HSE280iBase).up101Done || !(_product as HSE280iBase).up103Done)
                {
                    Thread.Sleep(500);
                }

                if (_product is IAgitoProduct)
                {
                    (_product).StartRefreshData();
                }
                else
                {
                    throw new Exception($"Product is not an agito product.");
                }

                connected = true;

                Console.WriteLine("UserProgram Load Done");
            });
        }

        private void SetKValue_Click(object sender, EventArgs e)
        {
            try
            {
                if (_product.IsConnected)
                {
                    _product.CurrentToolHead.Extruder.KValue = double.Parse(tbKValue.Text);
                    Logger.WriteLine($"Set E{(int)_product.CurrentToolHead.ID} KValue = {_product.CurrentToolHead.Extruder.KValue}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnWipe_Click(object sender, EventArgs e)
        {
            (_product as Hse280iProduct)?.Wipe(_product.ActiveToolHeadId);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            buttonHelp_Click(this, e);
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
    }
}

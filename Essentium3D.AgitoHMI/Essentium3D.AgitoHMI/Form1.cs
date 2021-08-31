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

namespace Essentium3D.AgitoHMI
{
    public partial class Form1 : Form
    {
        private string filePath = string.Empty;
        private bool connected;
        private bool _UIbuttonsStatus;
        private readonly IProduct product;
        private readonly bool[] heaterEnabled = { false, false };
        private readonly int[] heaterTemps = { 220, 220 };
        private readonly string[] toolheads = new string[] { "Toolhead 0", "Toolhead 1" };
        private readonly string[] calTypes = {"Small", "Large", "Flat", "FlatCalcY"};
        private readonly CalibrationType[] calTypesEnum = {CalibrationType.SmallToolhead, CalibrationType.LargeToolhead, CalibrationType.FlatSensor, CalibrationType.FlatSensorCalcY};
        double permanentAdjust;
        double dynamicAdjust;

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

        public Form1()
        {
            InitializeComponent();
            Console.SetOut(new FormTextWriter(stringBuilder));

            EnableUIButtons(false);

            try
            {
                product = new DualHeadHSE();
            }
            catch (Exception ex)
            {
                string message = "Please resolve\n" +
                                 $"{ex.Message}\n{ex.InnerException.Message}";
                string title = $"Loading Exception";
                DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

            product.HAL_EventHandler.CriticalEvent += HAL_EventHandler_CriticalEvent;
            product.HAL_EventHandler.NonCriticalEvent += HAL_EventHandler_NonCriticalEvent;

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
                product.ResetLatchedErrors();
            }
        }

        private void HAL_EventHandler_CriticalEvent(object sender, HAL_EventArgs e)
        {
            if(product.IsConnected)
                product.AbortAll();
            string message = $"MACHINE ABORTED!\n " +
                $"Please resolve and Press Reset Latched Errors\n" +
                $"LOCATION: {e.Location}\n" +
                $"DESCRIPTION: \n {e.Message}";
            string title = $"Critical Event: {e.Event}";

            DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0x40000);
            if (result == DialogResult.OK)
            {
                product.ResetLatchedErrors();
            }

        }

        private void InitializeScreen()
        {
            tbZJogSpeed.Text = $"{product.UserParameters.ZSpeed}";
            tbXYJogSpeed.Text = $"{product.UserParameters.XYSpeed}";
            tbXoffsetT1.Text = $"{product.ToolHeads[1].Offsets[0]}";
            tbYoffsetT1.Text = $"{product.ToolHeads[1].Offsets[1]}";
            tbZoffsetT1.Text = $"{product.ToolHeads[1].Offsets[2]}";
            tbHoffsetT1.Text = $"{product.ToolHeads[1].Offsets[3]}";
            extruderUpDown.Value = (decimal)product.UserParameters.ESpeed;

            tbAutoT0X.Text = $"{product.CalibrationParameters.T0StartX:F2}";
            tbAutoT0Y.Text = $"{product.CalibrationParameters.T0StartY:F2}";
            tbAutoT0Z.Text = $"{product.CalibrationParameters.T0StartZ:F2}";

            tbAutoT1X.Text = $"{product.CalibrationParameters.T1StartX:F2}";
            tbAutoT1Y.Text = $"{product.CalibrationParameters.T1StartY:F2}";
            tbAutoT1Z.Text = $"{product.CalibrationParameters.T1StartZ:F2}";

            tbACIncCoarse.Text = $"{product.CalibrationParameters.CoarseIncrement}";
            tbACIncFine.Text = $"{product.CalibrationParameters.FineIncrement}";

            tbACGridNCoarse.Text = $"{product.CalibrationParameters.CoastGridN}";
            tbACGridNFine.Text = $"{product.CalibrationParameters.FineGridN}";

            tbACSmallIncCoarse.Text = $"{product.CalibrationParameters.CoarseIncrementSmall}";
            tbACSmallIncFine.Text = $"{product.CalibrationParameters.FineIncrementSmall}";

            tbACSmallGridNCoarse.Text = $"{product.CalibrationParameters.CoastGridNSmall}";
            tbACSmallGridNFine.Text = $"{product.CalibrationParameters.FineGridNSmall}";

            tbAutoMinZ.Text = $"{product.CalibrationParameters.minZ:F3}";
            tbAutoRefTemp0.Text = $"{product.CalibrationParameters.refTemp:F3}";
            tbAutoRefTemp1.Text = $"{product.CalibrationParameters.refTemp1:F3}";

            T0CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == product.CalibrationParameters.T0CalibrationMethod);
            T1CalType.SelectedIndex = Array.FindIndex(calTypesEnum, i => i == product.CalibrationParameters.T1CalibrationMethod);

            tbACFlatInc.Text = $"{product.CalibrationParameters.FlatIncrement:F3}";
            tbACFlatN.Text = $"{product.CalibrationParameters.FlatN}";
        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            product.ActiveToolHeadId = ToolheadDropdown.SelectedIndex;
            HozzleSetTemp.Value = heaterTemps[ToolheadDropdown.SelectedIndex];
            btnSetHeaterTemp.Enabled = heaterEnabled[ToolheadDropdown.SelectedIndex];
            btnEnableHeater.Text = heaterEnabled[ToolheadDropdown.SelectedIndex] ? "Disable" : "Enable";
        }

        private void EnableHeater_Click(object sender, EventArgs e)
        {
            if (heaterEnabled[ToolheadDropdown.SelectedIndex])
            {
                product.DisableHeater();

                btnSetHeaterTemp.Enabled = false;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = false;
                btnEnableHeater.Text = "Enable";
            }
            else
            {
                product.EnableHeater();

                btnSetHeaterTemp.Enabled = true;
                heaterEnabled[ToolheadDropdown.SelectedIndex] = true;
                btnEnableHeater.Text = "Disable";
            }
        }

        private void SetHeaterTemp_Click(object sender, EventArgs e)
        {
            product.SetHeaterTemp((double)HozzleSetTemp.Value);
            heaterTemps[ToolheadDropdown.SelectedIndex] = (int)HozzleSetTemp.Value;
        }

        private void ToolheadXLimit_Scroll(object sender, EventArgs e)
        {
            LimitValue.Text = ToolheadXLimit.Value.ToString();

            product.ToolHeads[0].X.SetPositionLimits(-5, ToolheadXLimit.Value - 75);
            product.ToolHeads[1].X.SetPositionLimits(ToolheadXLimit.Value + 75, 905);
        }

        private void btnResetLimit_Click(object sender, EventArgs e)
        {
            LimitValue.Text = "Default";

            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            //connect code here
            if (connected)
            {
                Logger.WriteLine("Disconnecting ...");
                if (product.IsConnected)
                {
                    product.Disconnect();
                    product.StopRefreshData();
                }

                connected = false;
                btnConnect.Text = "Connect";
                //Logger.WriteLine("Disconnected");
            }
            else
            {
                Logger.WriteLine("Connecting ...");
                product.Connect();
                if (!product.IsConnected)
                {
                    //throw new Exception("Communication Failed");
                    Logger.WriteLine("Communication Failed - Connect Aborted");
                    return;
                }

                product.StartRefreshData();

                connected = true;

                if (!statusStripWorker.IsBusy)
                {
                    statusStripWorker.RunWorkerAsync();
                }


                // Initialize topo buttons to current topo if disabled or for T0 or T1
                CheckTopoState();
                btnConnect.Text = "Disconnect";

                // Initialize the Z offset variables
                dynamicAdjust = product.DynamicZOffset;

                product.HAL_EventHandler.DisableEvents |= HSE_Events.EXTRUDER_CURRENT_SATURATION;
                //Logger.WriteLine("Connected");
            }

            //enable/disable buttons
            EnableUIButtons(connected);
        }

        void CheckTopoState()
        {
            //TODO: Add TopoCheck to StatusHandler
            if(connected && product.IsConnected)
            {
                TopoState currentTopo = product.TopoEnable;
                if (currentTopo == TopoState.Disabled)
                {
                    rbtnDisableTopo.Checked = true;
                }
                else if (currentTopo == TopoState.Enabled)
                {
                    rbtnEnableTopo.Checked = true;
                }
                else
                    Logger.WriteLine("Error Reading Topo State.");
            }
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            product.TopoEnable = TopoState.Disabled;

            EnableUIButtons(false);
            bool isHomeRoutineSuccesful = false;

            await Task.Run(() =>
            {
                isHomeRoutineSuccesful = product.HomeAll();
                while (product.IsHoming)
                {
                    Thread.Sleep(500);
                }
            });

            if (isHomeRoutineSuccesful)
            {
                product.SetHomePositions();
            }
            else
            {
                Logger.WriteLine("Homing Sequence was not successful!");
            }
            

            LimitValue.Text = "Default";
            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);

            // reset adjustments
            lbTotalAdjustment.Text = "0";

            product.EnableAll();
            DisableAllHozzles();
            product.HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;

            EnableUIButtons(true);
        }

        // Renammed the button it connects to to btnJogRelative but I can't seem to rename this to match it
        private void btnJog_Click(object sender, EventArgs e)
        {
            if (product.IsMoving)
            {
                Logger.WriteLine("Machine in motion please wait... Terry");
                return;
            }
            try
            {

                product.ZSpeed = double.Parse(tbZJogSpeed.Text);
                product.XYSpeed = double.Parse(tbXYJogSpeed.Text);
                product.GroupMoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
            }
            catch(Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnJogToPoint_Click(object sender, EventArgs e)
        {
            if (product.IsMoving)
            {
                Logger.WriteLine("Machine in motion please wait... Terry");
                return;
            }
            try
            {
                product.ZSpeed = double.Parse(tbZJogSpeed.Text);
                product.XYSpeed = double.Parse(tbXYJogSpeed.Text);
                product.MoveToPoint(Convert.ToDouble(jogPointX.Text), Convert.ToDouble(jogPointY.Text), Convert.ToDouble(jogPointZ.Text));
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }

        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            var z = product.CurrentToolHead.Z;
            z.Disable();
            //((SingleHeadHSE)product).Z2.Disable();
            //((SingleHeadHSE)product).Z3.Disable();
            z.SetPosition(0);
            //((SingleHeadHSE)product).Z3.Enable();
            //((SingleHeadHSE)product).Z2.Enable();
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

                product.FileDirectory = Path.GetDirectoryName(filePath);
                product.FileName = file;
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
                    if (product.TopoEnable == TopoState.Enabled)
                        product.ToolHeads[1].Offsets = new double[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), 0, double.Parse(tbHoffsetT1.Text)};
                    else
                        product.ToolHeads[1].Offsets = new double[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text), double.Parse(tbHoffsetT1.Text) };

                }
                catch (Exception ex)
                {
                    Logger.WriteLine("Error on offsets of T1");
                    return;
                }

                product.StepMode = ON_OFF.OFF;
                product.FeedrateOverride = 100;

                int currentActiveToolhead = product.ActiveToolHeadId;
                product.ActiveToolHeadId = 0;
                product.EnableHeater();
                product.ActiveToolHeadId = 1;
                product.EnableHeater();
                product.ActiveToolHeadId = currentActiveToolhead;

                Task.Run(() =>
                {
                    if(cbAutoStartStop.Checked)
                        product.StartDataLogging();
                    product.StartCNC();
                    bool isPrinting = product.IsPrinting;
                    while (isPrinting)
                    {
                        try
                        {
                            product.FillBuffer();
                            if (product.IsAborted)
                            {
                                break;
                            }
                            Logger.WriteLine($"{(product as IAgitoProduct)?.ReportPrintProgress()}");
                            isPrinting = product.IsPrinting;

                            if (product.MCodeBedRequest)
                            {
                                product.MCodeBedRequest = false;
                            }
                            if (product.MCodeIR1Request)
                            {
                                product.MCodeIR1Request = false;
                            }
                            if (product.MCodeIR2Request)
                            {
                                product.MCodeIR2Request = false;
                            }
                            if (product.MCodeFFRequest)
                            {
                                product.MCodeFFRequest = false;
                            }

                            Thread.Sleep(product.UserParameters.PrintLoopPeriod ?? 1000);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteLine($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                        }
                    }
                    if (cbAutoStartStop.Checked)
                        product.StopDataLogging();
                    ((SingleHeadHSE)product).CloseGCodeStream();
                       
                    // If checked, commit any dynamic offset accumulated during a print to permanent offset. 
                    if(commitDynamicZAdjust.Checked)
                    {
                        var z = product.CurrentToolHead.Z;
                        z.Disable();

                        // Set the new permanent z position. 
                        // The DynamicZOffset will not be applied at this point because it is zeroed if not in a print.  
                        product.ToolHeads[0].Z.SetPosition(z.Position + product.DynamicZOffset);

                        z.Enable();

                        // Update the two adjustment variables 
                        permanentAdjust += product.DynamicZOffset;
                        
                        product.DynamicZOffset = 0;
                        dynamicAdjust = 0;

                        // Update the label
                        lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";

                    }
                });


                //DisableAllHozzles();
                //EnableUIButtons(true);
            }
        }

        private void DisableAllHozzles()
        {
            int currentActiveToolhead = product.ActiveToolHeadId;
            product.ActiveToolHeadId = 0;
            product.DisableHeater();
            product.ActiveToolHeadId = 1;
            product.DisableHeater();
            product.ActiveToolHeadId = currentActiveToolhead;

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
            product.AbortAll();
            _mreEvent.Reset();
            DisableAllHozzles();
            EnableUIButtons(true);
            Logger.WriteLine("Aborted");
        }

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            if (product.ActiveToolHeadId == 0)
            {
                //product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
                product.ToolHeads[0].Extruder.Disable();
                Task.Run(() =>
                {
                    ToolheadDropdown.Invoke((MethodInvoker)delegate {
                        ToolheadDropdown.Enabled = false;
                    });
                    product.AutoBedLevel(true);
                    ToolheadDropdown.Invoke((MethodInvoker)delegate {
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
            Task.Run(() => product.BedMappingWithABL(product.ActiveToolHeadId, true));
            //Task.Run(() => product.BedMapping(product.ActiveToolHeadId));
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            product.CurrentToolHead.Extruder.SetPosition(0);
            product.CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, (double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            product.CurrentToolHead.Extruder.Stop();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            product.CurrentToolHead.Extruder.SetPosition(0);
            product.CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, (double)extruderUpDown.Value);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            product.CurrentToolHead.Extruder.Stop();
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            product.ResetLatchedErrors();
            Logger.WriteLine("Latched Errors Reset");
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            product.RecoverMachine();
            Logger.WriteLine("Machine Recovered");
        }

        private void btnStartTouch_Click(object sender, EventArgs e)
        {
            _mreEvent.Set();
            product.StartTouchRoutine();
            Logger.WriteLine($"Touch Routine on T{product.ActiveToolHeadId} started");
            Task t = Task.Run(() => {
                while(product.IsTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;
                    Logger.WriteLine($"Sensor: {product.CurrentToolHead.TouchSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {product.GetTouchSample()}");
            });

        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            (product as IAgitoProduct).ResetControllerPrograms();
            Logger.WriteLine("Reseting User Programs");

        }

        private void btnUpFirstLayer_Click(object sender, EventArgs e)
        {
            var z = product.CurrentToolHead.Z;

            if (product.IsPrinting || product.IsPrintPaused)
            {
                // Max amount we can change in one instance. 
                //z.MapErrOffset = (double)numUDfirstLayer.Value;
                product.DynamicZOffset = product.DynamicZOffset + (double)numUDfirstLayer.Value;

                dynamicAdjust += (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj + (double)numUDfirstLayer.Value:F3}";
            }
            else
            {
                z.Disable();

                product.ToolHeads[0].Z.SetPosition(z.Position + (double)numUDfirstLayer.Value);

                z.Enable();

                permanentAdjust += (double)numUDfirstLayer.Value;
                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj + (double)numUDfirstLayer.Value:F3}";
            }
            lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";
        }

        private void btnDownFirstLayer_Click(object sender, EventArgs e)
        {
            var z = product.CurrentToolHead.Z;

            if (product.IsPrinting || product.IsPrintPaused)
            {
                // Max amount we can change in one instance. 
                // z.MapErrOffset = -(double)numUDfirstLayer.Value; // Need to get rid of all the MapErrOffset code if it works in the UP.
                product.DynamicZOffset = product.DynamicZOffset - (double)numUDfirstLayer.Value;

                dynamicAdjust -= (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj - (double)numUDfirstLayer.Value:F3}";
            }
            else
            {
                z.Disable();

                product.ToolHeads[0].Z.SetPosition(z.Position - (double)numUDfirstLayer.Value);

                z.Enable();

                permanentAdjust -= (double)numUDfirstLayer.Value;

                //double adj = double.Parse(lbTotalAdjustment.Text);
                //lbTotalAdjustment.Text = $"{adj - (double)numUDfirstLayer.Value:F3}";
            }
            lbTotalAdjustment.Text = $"{dynamicAdjust + permanentAdjust:F3}";
        }

        private void btnSynceEnable_Click(object sender, EventArgs e)
        {
            product.SyncAxes_Enable();
            Logger.WriteLine("SyncAxes Enable");
        }

        private void btnSyncDisable_Click(object sender, EventArgs e)
        {
            product.SyncAxes_Disable();
            Logger.WriteLine("SyncAxes Disable");
        }

        private void btnSyncRestart_Click(object sender, EventArgs e)
        {
            try
            {
                product.SyncAxes_Reset();
                Logger.WriteLine("SyncAxes Restarted");
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.Message);
            }

        }

        private void btnSyncAbort_Click(object sender, EventArgs e)
        {
            product.SyncAxes_Abort();
            Logger.WriteLine("SyncAxes Aborted");
        }

        private void btnCheckSystem_Click(object sender, EventArgs e)
        {
            try
            {
                product.CheckSystem();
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
                    product.PrepareMachine();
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
                product.StartDataLogging();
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
                product.StopDataLogging();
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
                product.OpenLatestDataLog();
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

        private void updateStatusBar(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            try
            {


                IProduct p = product as IProduct;
                /*
                int initialToolhead = product.ActiveToolHead;
                product.ActiveToolHead  = 0;
                PrinterImage imageT0 = (PrinterImage)product.GetStatus();
                product.ActiveToolHead = 1;
                PrinterImage imageT1 = (PrinterImage)product.GetStatus();
                product.ActiveToolHead = initialToolhead;
                */

                IStatusHandler status = product.StatusHandler;
                IToolHeadStatus statusT0 = product.StatusHandler.ToolHeadStatusList[0];
                IToolHeadStatus statusT1 = product.StatusHandler.ToolHeadStatusList[1];
                ICNCStatus statusCNC = product.StatusHandler.CNCStatus;
                IBedStatus statusBed = product.StatusHandler.BedStatus;
                IMiscStatus miscStatus = product.StatusHandler.MiscStatus;

                //Alarms
                IHAL_EventHandler alarms = product.HAL_EventHandler;
                ISyncAxesAlarms alarmsSyncAxes = product.HAL_EventHandler.SyncAxesAlarms;
                IToolHeadAlarms alarmsT0 = product.HAL_EventHandler.ToolHeadAlarmsList[0];
                IToolHeadAlarms alarmsT1 = product.HAL_EventHandler.ToolHeadAlarmsList[1];
                IControllerAlarm alarmsController101 = product.HAL_EventHandler.ControllerAlarmList[0];
                IControllerAlarm alarmsController103 = product.HAL_EventHandler.ControllerAlarmList[1];
                IPeripheralsAlarms alarmsPeripherals = product.HAL_EventHandler.PeripheralsAlarms;

                string sbText = stringBuilder.ToString();

                if (debugText.Text.Length != sbText.Length)
                {
                    string diff = sbText.Substring(debugText.Text.Length);
                    debugText.AppendText(diff);
                    debugText.SelectionStart = debugText.Text.Length;
                    debugText.ScrollToCaret();
                }

                if (product?.ToolHeads?.Count >= 2 && product.IsConnected && connected)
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

                    BtnReset.ForeColor = product.IsAborted ? Color.Red : Color.Black;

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
                        if (statusCNC.IsPrinting.Value)
                        {
                            string speed;

                            if (statusCNC.FIFOInvolvedAxes.Value == (int) CNCMemberAxes.C)
                                speed = "0";
                            else
                                speed = $@"{statusCNC.FeedRate.Value}";
                            lbFeedrate.Text = speed;
                        }
                        else

                            lbFeedrate.Text = $@"{status.ToolHeadStatusList[product.ActiveToolHeadId].Speed.Value}";

                    });

                    lbFeedrateOverride.Invoke((MethodInvoker)delegate ()
                    {
                        lbFeedrateOverride.Text = $@"{statusCNC.FeedRateOverride.Value}";
                    });

                    lbRelay.Invoke((MethodInvoker)delegate ()
                    {
                        lbRelay.Text = $@"{alarms.ToolHeadAlarmsList[product.ActiveToolHeadId].HozzleSafety.Value}";
                    });

                    lbKValue.Invoke((MethodInvoker)delegate ()
                    {
                        switch (product.CurrentToolHead.ID)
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
                    lbCalVal.Text = $@"{miscStatus.CalibrationSensor.Value}";
                    lbPressureVal.Text = $@"{alarmsPeripherals.PressureSensor.Value}";
                    lbVacuumVal.Text = $@"{alarmsPeripherals.VacuumBed.Value}";

                    string loggerStr = "";
                    switch (miscStatus.LoggerState.Value)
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
                        if(_UIbuttonsStatus)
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
            catch (ArgumentOutOfRangeException )
            {
            }
            catch (Exception ex)
            {

            }
        }

        private void tbFeedrateOverride_Scroll(object sender, EventArgs e)
        {
            product.FeedrateOverride = tbFeedrateOverride.Value;
        }

        private void btnStopCNC_Click(object sender, EventArgs e)
        {
            try
            {
                product.StopCNC();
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
                product.PauseCNC();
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
                product.UnPauseCNC();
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
                product.DoStepCNC();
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
                    product.StepMode = ON_OFF.ON;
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
                    product.StepMode = ON_OFF.OFF;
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
                Logger.WriteLine($"Closing Relay {product.CurrentToolHead.Heater.HeaterID}");
                product.CloseSafetyRelay();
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
                Logger.WriteLine($"Opening Relay {product.CurrentToolHead.Heater.HeaterID}");
                product.OpenSafetyRelay();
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
            product.TopoEnable = TopoState.Disabled;

            // Set safe minimum z to bottom trigger
            ((SingleHeadHSE)product).CalibrationMinZ = double.Parse(tbCalMinZ.Text);


            
            Task t = Task.Run(() => {
                Logger.WriteLine($"Waiting for hozzle to settle at ref temp");
                
                double refTemp = product.CalibrationParameters.refTemp;
                if (product.ActiveToolHeadId == 1)
                    refTemp = product.CalibrationParameters.refTemp1;

                // heat hozzle to reference temp to account for thermal expansion
                product.CurrentToolHead.Heater.SetTemp(refTemp);
                product.CurrentToolHead.Heater.Enable();
                product.CurrentToolHead.Extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(product.CurrentToolHead.Heater.GetTemp() - product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreEvent.WaitOne(100))
                        return;
                }

                product.StartCalibrationTouchRoutine();
                Logger.WriteLine($"Touch Routine on Calibration Sensor started");

                while (!product.IsCalibrationTouchActive && product.IsSynchronized)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;
                    Logger.WriteLine($"Sensor: {product.CalibrationSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {product.GetCalibrationTouchSample()}");
                Logger.WriteLine($"Source: {product.GetCalibrationTouchSource()}");
            });
        }

        private void btnStartGridProbe_Click(object sender, EventArgs e)
        {
            SingleHeadHSE shh = (SingleHeadHSE)product;

            Task t = Task.Run(() =>
            {
                try
                {
                    // Disable Topo
                    product.TopoEnable = TopoState.Disabled;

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

                    double refTemp = product.CalibrationParameters.refTemp;
                    if (product.ActiveToolHeadId == 1)
                        refTemp = product.CalibrationParameters.refTemp1;

                    // heat hozzle to reference temp to account for thermal expansion
                    product.CurrentToolHead.Heater.SetTemp(refTemp);
                    product.CurrentToolHead.Heater.Enable();
                    product.CurrentToolHead.Extruder.Disable();

                    // wait for hozzle heat up or cool down
                    while (Math.Abs(product.CurrentToolHead.Heater.GetTemp() - product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return;
                    }

                    var probeResults = product.GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), nSamples, minZ,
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
                product.TopoEnable = TopoState.Disabled;

                product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                product.CalibrationParameters.minZ = double.Parse(tbAutoMinZ.Text);
                product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                product.CalibrationParameters.FlatN = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }

            Task t = Task.Run(product.OffsetsAutoCalibrationRoutine);
        }

        private void btnSetPartFan_Click(object sender, EventArgs e)
        {
            if (int.TryParse(tbPartFan.Text, out int fanSpeed))
            {
                product.CurrentToolHead.PartFan.Enable = (fanSpeed > 0); // enable fan when set over 0
                product.CurrentToolHead.PartFan.DutyCycle = fanSpeed;
            }
        }

        private void btnSaveCalConfig_Click(object sender, EventArgs e)
        {
            try
            {
                product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                product.CalibrationParameters.minZ = double.Parse(tbAutoMinZ.Text);
                product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                product.CalibrationParameters.FlatN = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }

            string machineParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.CALIBRATION_PARAMS}";
            File.WriteAllText(machineParamsPath, JsonConvert.SerializeObject(product.CalibrationParameters, Formatting.Indented));
        }

        private void cbVacuumBed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                product.VacuumBed.Set(cbVacuumBed.Checked);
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
           if(rbtnDisableTopo.Checked)
                product.TopoEnable = TopoState.Disabled;
        }
        private void rbtnEnableTopo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableTopo.Checked)
                product.TopoEnable = TopoState.Enabled;
        }
        private void rbtnEnableT0_Topo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableT0_Topo.Checked)
                product.TopoEnable = TopoState.SetToT0;
        }

        private void rbtnEnableT1_Topo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEnableT1_Topo.Checked)
                product.TopoEnable = TopoState.SetToT1;
        }

        private void btnTriggerDistanceCalibration_Click(object sender, EventArgs e)
        {
            try
            {
                // Disable topo
                product.TopoEnable = TopoState.Disabled;

                product.CalibrationParameters.T0StartX = double.Parse(tbAutoT0X.Text);
                product.CalibrationParameters.T0StartY = double.Parse(tbAutoT0Y.Text);
                product.CalibrationParameters.T0StartZ = double.Parse(tbAutoT0Z.Text);

                product.CalibrationParameters.T1StartX = double.Parse(tbAutoT1X.Text);
                product.CalibrationParameters.T1StartY = double.Parse(tbAutoT1Y.Text);
                product.CalibrationParameters.T1StartZ = double.Parse(tbAutoT1Z.Text);

                product.CalibrationParameters.CoarseIncrement = double.Parse(tbACIncCoarse.Text);
                product.CalibrationParameters.FineIncrement = double.Parse(tbACIncFine.Text);

                product.CalibrationParameters.CoastGridN = int.Parse(tbACGridNCoarse.Text);
                product.CalibrationParameters.FineGridN = int.Parse(tbACGridNFine.Text);

                product.CalibrationParameters.CoarseIncrementSmall = double.Parse(tbACSmallIncCoarse.Text);
                product.CalibrationParameters.FineIncrementSmall = double.Parse(tbACSmallIncFine.Text);

                product.CalibrationParameters.CoastGridNSmall = int.Parse(tbACSmallGridNCoarse.Text);
                product.CalibrationParameters.FineGridNSmall = int.Parse(tbACSmallGridNFine.Text);

                product.CalibrationParameters.minZ = double.Parse(tbAutoMinZ.Text);
                product.CalibrationParameters.refTemp = double.Parse(tbAutoRefTemp0.Text);
                product.CalibrationParameters.refTemp1 = double.Parse(tbAutoRefTemp1.Text);

                product.CalibrationParameters.T0CalibrationMethod = calTypesEnum[T0CalType.SelectedIndex];
                product.CalibrationParameters.T1CalibrationMethod = calTypesEnum[T1CalType.SelectedIndex];

                product.CalibrationParameters.FlatIncrement = double.Parse(tbACFlatInc.Text);
                product.CalibrationParameters.FlatN = int.Parse(tbACFlatN.Text);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
            }
            if (product.CalibrationParameters.T0CalibrationMethod != CalibrationType.FlatSensor ||
                product.CalibrationParameters.T1CalibrationMethod != CalibrationType.FlatSensor)
            {
                MessageBox.Show("Trigger Distance Calibration needs FlatSensor calibration to be setup", "ZPrime Calibration", MessageBoxButtons.OK);
            }
            else
            {
                _mreEvent.Set();

                Task.Run(() => 
                {
                    double refTemp = product.CalibrationParameters.refTemp;
                    if (product.ActiveToolHeadId == 1)
                        refTemp = product.CalibrationParameters.refTemp1;

                    // heat hozzle to reference temp to account for thermal expansion
                    product.CurrentToolHead.Heater.SetTemp(refTemp);
                    product.CurrentToolHead.Heater.Enable();
                    product.CurrentToolHead.Extruder.Disable();

                    // wait for hozzle heat up or cool down
                    while (Math.Abs(product.CurrentToolHead.Heater.GetTemp() - product.CurrentToolHead.Heater.GetSetPoint()) > 10.0)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return;
                    }

                    product.TriggerDistanceCalibration();
                    
                });
            }
        }

        private void cbBVLights_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                product.BuildVolumeLights1.Set(cbBVLights.Checked);
                product.BuildVolumeLights2.Set(cbBVLights.Checked);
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
                product.Park();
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
                product.ConnectAxes();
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
                product.CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE );
                Thread.Sleep(1000);

                bool comtSuccessful = true;
                foreach (IToolHeadHSE th in product.ToolHeads)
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
                if(comtSuccessful)
                    EnableUIButtons(true);



            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnSaveOffsets_Click(object sender, EventArgs e)
        {
            (product as SingleHeadHSE)?.SaveOffsets((double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text)));

            product.ToolHeads[1].Offsets = new[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text), double.Parse(tbHoffsetT1.Text) };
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
                (product as SingleHeadHSE)?.LoadUserProgram(file101, file103);
            }
            else
            {
                return;
            }

            Task.Run(() =>
            {
                while (!(product as SingleHeadHSE).up101Done || !(product as SingleHeadHSE).up103Done)
                {
                    Thread.Sleep(500);
                }

                product.StartRefreshData();

                connected = true;

                Console.WriteLine("UserProgram Load Done");
            });
        }

        private void SetKValue_Click(object sender, EventArgs e)
        {
            try
            {
                if(product.IsConnected)
                {
                    product.CurrentToolHead.Extruder.KValue = double.Parse(tbKValue.Text);
                    Logger.WriteLine($"Set E{(int)product.CurrentToolHead.ID} KValue = {product.CurrentToolHead.Extruder.KValue}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnWipe_Click(object sender, EventArgs e)
        {
            (product as DualHeadHSE)?.Wipe(product.ActiveToolHeadId);
        }
    }
}

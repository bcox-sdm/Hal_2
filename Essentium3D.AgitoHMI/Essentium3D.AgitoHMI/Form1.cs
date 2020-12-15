using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text;
using System.ComponentModel;
using System.Reflection;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.Statistics;

namespace Essentium3D.AgitoHMI
{
    public partial class Form1 : Form
    {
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

            product = new DualHeadHSE();

            ToolheadDropdown.DataSource = toolheads;

            this.Text = VersionLabel;
            InitializeScreen();
        }

        private void InitializeScreen()
        {
            tbZJogSpeed.Text = $"{product.UserParameters.ZSpeed}";
            tbXYJogSpeed.Text = $"{product.UserParameters.XYSpeed}";
            tbXoffsetT1.Text = $"{product.ToolHeads[1].Offsets[0]}";
            tbYoffsetT1.Text = $"{product.ToolHeads[1].Offsets[1]}";
            tbZoffsetT1.Text = $"{product.ToolHeads[1].Offsets[2]}";
            extruderUpDown.Value = (decimal)product.UserParameters.ESpeed;

        }

        private void ToolheadDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            product.ActiveToolHead = ToolheadDropdown.SelectedIndex;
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
                //StartMonitoring();
                if (!statusStripWorker.IsBusy)
                {
                    statusStripWorker.RunWorkerAsync();
                }

                btnConnect.Text = "Disconnect";
                //Logger.WriteLine("Connected");
            }

            //enable/disable buttons
            EnableUIButtons(connected);
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            EnableUIButtons(false);

            await Task.Run(() =>
            {

                product.HomeAll();
                while (product.IsHoming)
                {
                    Thread.Sleep(500);
                }
                if (!product.IsHomeSuccessful)
                {
                    //throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
                    Logger.WriteLine("Homing Sequence was not successful!");
                    return;
                }
            });

            product.SetHomePositions(); //Home and SetOffsets

            LimitValue.Text = "Default";
            product.ToolHeads[0].X.SetPositionLimits(-5, 750);
            product.ToolHeads[1].X.SetPositionLimits(150, 905);

            product.EnableAll();
            DisableAllHozzles();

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
                product.MoveRelative(new MoveRelativeCommand(Convert.ToDouble(jogRelativeX.Text), Convert.ToDouble(jogRelativeY.Text), Convert.ToDouble(jogRelativeZ.Text)));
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
            ((SingleHeadHSE)product).Z1.Disable();
            //((SingleHeadHSE)product).Z2.Disable();
            //((SingleHeadHSE)product).Z3.Disable();
            product.ToolHeads[0].Z.SetPosition(0);
            //((SingleHeadHSE)product).Z3.Enable();
            //((SingleHeadHSE)product).Z2.Enable();
            ((SingleHeadHSE)product).Z1.Enable();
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

        private async void btnPrint_Click(object sender, EventArgs e)
        {
           
            EnableUIButtons(false);
            try
            {
                product.ToolHeads[1].Offsets = new double[] { double.Parse(tbXoffsetT1.Text), double.Parse(tbYoffsetT1.Text), double.Parse(tbZoffsetT1.Text) };
            }
            catch(Exception ex)
            {
                Logger.WriteLine("Error on offsets of T1");
                return;
            }

            product.StepMode = ON_OFF.OFF;
            product.FeedrateOverride = 100;

            int currentActiveToolhead = product.ActiveToolHead;
            product.ActiveToolHead = 0;
            product.EnableHeater();
            product.ActiveToolHead = 1;
            product.EnableHeater();
            product.ActiveToolHead = currentActiveToolhead;

            await Task.Run(() =>
            {

                product.StartCNC();
                bool isprinting = product.IsPrinting;
                while (isprinting)
                {
                    try
                    {
                        product.FillBuffer();
                        if (product.IsAborted)
                        {
                            break;
                        }
                        Logger.WriteLine($"{product.ReportPrintProgress()}");
                        isprinting = product.IsPrinting;
                        Thread.Sleep(product.UserParameters.PrintLoopPeriod ?? 1000);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteLine($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                    }
                }
            });


            //DisableAllHozzles();
            EnableUIButtons(true);
        }

        private void DisableAllHozzles()
        {
            int currentActiveToolhead = product.ActiveToolHead;
            product.ActiveToolHead = 0;
            product.DisableHeater();
            product.ActiveToolHead = 1;
            product.DisableHeater();
            product.ActiveToolHead = currentActiveToolhead;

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


        private readonly IProduct product;

        private void btnAbort_Click(object sender, EventArgs e)
        {
            _mreEvent.Reset();
            product.AbortAll();
            DisableAllHozzles();
            EnableUIButtons(true);
            Logger.WriteLine("Aborted");
        }

        private void btnAutoBedLevel_Click(object sender, EventArgs e)
        {
            product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
            product.ToolHeads[0].Extruder.Disable();
            Task.Run(() => product.StartABL());
            //product.StartTouchRoutine(mre);
        }

        private void btnRetract_MouseDown(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.SetPosition(0);
            product.ToolHeads[product.ActiveToolHead].Extruder.JogVelocity(Directions.NEGATIVE, (double)extruderUpDown.Value);
        }

        private void btnRetract_MouseUp(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.Stop();
        }

        private void btnExtrude_MouseDown(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.SetPosition(0);
            product.ToolHeads[product.ActiveToolHead].Extruder.JogVelocity(Directions.POSITIVE, (double)extruderUpDown.Value);
        }

        private void btnExtrude_MouseUp(object sender, MouseEventArgs e)
        {
            product.ToolHeads[product.ActiveToolHead].Extruder.Stop();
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
            Logger.WriteLine($"Touch Routine on T{product.ActiveToolHead} started");
            Task t = Task.Run(() => {
                while(product.IsTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;
                    Logger.WriteLine($"Sensor: {product.ToolHeads[product.ActiveToolHead].TouchSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {product.GetTouchSample()}");
            });

        }

        private void btnResetUP_Click(object sender, EventArgs e)
        {
            product.ResetControllerPrograms();
            Logger.WriteLine("Reseting User Programs");

        }

        private void btnUpFirstLayer_Click(object sender, EventArgs e)
        {
            ((SingleHeadHSE)product).Z1.Disable();
            //((SingleHeadHSE)product).Z2.Disable();
            //((SingleHeadHSE)product).Z3.Disable();
            product.ToolHeads[0].Z.SetPosition(product.ToolHeads[0].Z.Position + (double)numUDfirstLayer.Value);
            //((SingleHeadHSE)product).Z3.Enable();
            //((SingleHeadHSE)product).Z2.Enable();
            ((SingleHeadHSE)product).Z1.Enable();
        }

        private void btnDownFirstLayer_Click(object sender, EventArgs e)
        {
            ((SingleHeadHSE)product).Z1.Disable();
            //((SingleHeadHSE)product).Z2.Disable();
            //((SingleHeadHSE)product).Z3.Disable();
            product.ToolHeads[0].Z.SetPosition(product.ToolHeads[0].Z.Position - (double)numUDfirstLayer.Value);
            //((SingleHeadHSE)product).Z3.Enable();
            //((SingleHeadHSE)product).Z2.Enable();
            ((SingleHeadHSE)product).Z1.Enable();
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
                product.StartDataBack();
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
                product.StopDataBack();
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
                product.OpenDataBack();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void MonProc(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            IProduct p = product as IProduct;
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

                string sbText = stringBuilder.ToString();

                if (debugText.Text.Length != sbText.Length)
                {
                    string diff = sbText.Substring(debugText.Text.Length);
                    debugText.AppendText(diff);
                    debugText.SelectionStart = debugText.Text.Length;
                    debugText.ScrollToCaret();
                }
                
                if (product?.ToolHeads?.Count >= 2 && product.IsConnected)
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
                        lbSyncStatus.Text = $"{statusBed.IsSynchronized.Value}";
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

                            lbFeedrate.Text = $@"{status.ToolHeadStatusList[product.ActiveToolHead].Speed.Value}";
                        
                    });

                    lbFeedrateOverride.Invoke((MethodInvoker)delegate ()
                    {
                        lbFeedrateOverride.Text = $@"{statusCNC.FeedRateOverride.Value}";
                    });

                    lbRelay.Invoke((MethodInvoker)delegate ()
                    {
                        lbRelay.Text = $@"{status.ToolHeadStatusList[product.ActiveToolHead].HozzleSafety.Value}";
                    });

                    //Sensors
                    Touch0Val.Text = $@"{statusT0.TouchSensor.Value}";
                    Touch1Val.Text = $@"{statusT1.TouchSensor.Value}";
                    lbCalVal.Text = $@"{miscStatus.CalibrationSensor.Value}";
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
                product.ResumeCNC();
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
                Logger.WriteLine($"Closing Relay {product.ToolHeads[product.ActiveToolHead].Heater.HeaterID}");
                product.CloseSafetyRelay();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
        }

        private void btnStartCalTouch_Click(object sender, EventArgs e)
        {

            _mreEvent.Set();

            // Set safe minimum z to bottom trigger
            ((SingleHeadHSE)product).CalibrationMinZ = double.Parse(tbCalMinZ.Text);

            product.StartCalibrationTouchRoutine();
            Logger.WriteLine($"Touch Routine on Calibration Sensor started");
            Task t = Task.Run(() => {
                while (!product.IsCalibrationTouchActive)
                {
                    if (!_mreEvent.WaitOne(300))
                        return;
                    Logger.WriteLine($"Sensor: {product.CalibrationSensor.Get()}");
                }
                Logger.WriteLine($"Sample: {product.GetCalibrationTouchSample()}");
            });
        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void cbCalAverage_CheckedChanged(object sender, EventArgs e)
        {

        }

        private ManualResetEvent _mreEvent = new ManualResetEvent(true);

        private Vector<double> colMean(Matrix<double> A)
        {
            Matrix<double> B = Matrix<double>.Build.Dense(1, A.RowCount, (i, j) => 1);

            return (B * A).Row(0) / A.ColumnCount;
        }

        private Vector<double> rowMean(Matrix<double> A)
        {
            Matrix<double> B = Matrix<double>.Build.Dense( A.ColumnCount, 1, (i, j) => 1);

            return (A * B).Column(0) / A.RowCount;
        }

        private (Matrix<double>, List<List<double>>) GridProbe((double, double, double) startCord, (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;
            (double incX, double incY) = increments;
            (int numX, int numY) = nxn;

            List<List<double>> rawSamples = new List<List<double>>();
            List<List<double>> avgSamples = new List<List<double>>();

            Matrix<double> samples = new DenseMatrix(numY, numX);

            SingleHeadHSE shh = (SingleHeadHSE)product;
            ToolHead currentToolhead = toolHead < 0 ? shh.ToolHeads[shh.ActiveToolHead] : shh.ToolHeads[toolHead];

            _mreEvent.Set();

            // Set safe minimum z to bottom trigger
            shh.CalibrationMinZ = minZ;

            // Move away in Z
            currentToolhead.Z.MoveRelative(Directions.POSITIVE, shh.MachineParameters.BedLevelingZSafeDistance,
                shh.MachineParameters.BedLevelingZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (samples, rawSamples);
            }

            Logger.WriteLine($"Starting At: {startX} {startY}");

            // Move to first X Y position
            currentToolhead.X.MoveAbsolute(startX, shh.MachineParameters.BedLevelingXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, shh.MachineParameters.BedLevelingXYSpeed);

            while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (samples, rawSamples);
            }

            Thread.Sleep(1000);

            // point count
            int n = 0;

            // Do X points slow
            for (int x = 0; x < numX; x++)
            {
                // Do Y points fast
                for (int y = 0; y < numY; y++)
                {
                    // Move to safe Z
                    currentToolhead.Z.MoveAbsolute(startZ, shh.MachineParameters.BedLevelingZSpeed);

                    while (currentToolhead.Z.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return (samples, rawSamples);
                    }

                    double cumsum = 0.0;
                    // multi-sample point
                    for (int s = 0; s < nSamples; s++)
                    {
                        n += 1;
                        Logger.WriteLine($"Sample {n} of {numX * numY * nSamples}");
                        // Start routine
                        shh.StartCalibrationTouchRoutine();
                        Console.Write("Probing");

                        // Wait for routine
                        while (!product.IsCalibrationTouchActive)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return (samples, rawSamples);
                            //Console.Write(".");
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return (samples, rawSamples);
                        }

                        Console.WriteLine("Done");

                        double sample = product.GetCalibrationTouchSample(); // + (new Random()).NextDouble() / 4;

                        Logger.WriteLine($"Sample @ ({startX + incX * x:F3} {startY + incY * y:F3}): {sample:F3}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add(new List<double>() { startX + incX * x, startY + incY * y, sample });

                        if (x % 2 == 0)
                        {

                            samples[y, x] = sample;
                        }
                        else
                        {
                            samples[numY - y - 1, x] = sample;
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return (samples, rawSamples);
                        }

                        // Move to safe Z
                        currentToolhead.Z.MoveAbsolute(startZ, shh.MachineParameters.BedLevelingZSpeed);

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return (samples, rawSamples);
                        }
                    }
                    avgSamples.Add(new List<double>() { currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples });

                    // Don't shift on last point
                    if (y < (numY - 1))
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE,
                            incY, shh.MachineParameters.BedLevelingXYSpeed);
                    }

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return (samples, rawSamples);
                    }
                }

                // Move to next X row
                currentToolhead.X.MoveRelative(Directions.POSITIVE, incX,
                    shh.MachineParameters.BedLevelingXYSpeed);

                while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                {
                    if (!_mreEvent.WaitOne(100))
                        return (samples, rawSamples);
                }
            }

            StringWriter results = new StringWriter();

            results.WriteLine("Results:");
            foreach (List<double> p in avgSamples)
            {
                results.WriteLine($"{p[0]:F3},{p[1]:F3},{p[2]:F3}");
            }

            Logger.WriteLine(results.ToString());

            return (samples, avgSamples);
        }


        private void btnStartGridProbe_Click(object sender, EventArgs e)
        {
            SingleHeadHSE shh = (SingleHeadHSE)product;

            Task t = Task.Run(() =>
            {
                try
                {
                    double startX = double.Parse(tbCalStartX.Text);
                    double startY = double.Parse(tbCalStartY.Text);
                    double startZ = double.Parse(tbCalStartZ.Text);

                    double incX = double.Parse(tbCalIncX.Text);
                    double incY = double.Parse(tbCalIncY.Text);

                    int numX = int.Parse(tbCalGridX.Text);
                    int numY = int.Parse(tbCalGridY.Text);

                    int nSamples = int.Parse(tbCalSamples.Text);

                    double minZ = double.Parse(tbCalMinZ.Text);

                    (Matrix<double> mSamples, List<List<double>> lSamples) = GridProbe((startX, startY, startZ), (incX, incY), (numX, numY), nSamples, minZ);

                    Console.WriteLine($"Result Matrix:\n{mSamples.ToMatrixString()}");
                }
                catch
                {

                }
            });
        }

        private void btnAutoCal_Click(object sender, EventArgs e)
        {
            Task t = Task.Run(() =>
            {
                try
                {
                    double startX = double.Parse((product.ActiveToolHead == 0 ? tbAutoT0X : tbAutoT1X).Text);
                    double startY = double.Parse((product.ActiveToolHead == 0 ? tbAutoT0Y : tbAutoT1Y).Text);
                    double startZ = double.Parse((product.ActiveToolHead == 0 ? tbAutoT0Z : tbAutoT1Z).Text);

                    double coarseInc = double.Parse(tbAutoCoarseInc.Text);
                    double fineInc = double.Parse(tbFineInc.Text);

                    int coarseN = int.Parse(tbAutoCoarseN.Text);
                    int fineN = int.Parse(tbFineN.Text);

                    double minZ = double.Parse(tbAutoMinZ.Text);
                    double refTemp = double.Parse(tbAutoRefTemp.Text);
                    Matrix<double> mSamplesCoarse, mSamplesFine;
                    List<List<double>> lSamplesCoarse, lSamplesFine;
                    double minSample, maxSample;
                    int samplePos, r, c;
                    double minX, minY, maxX, maxY;

                    int toolHead = product.ActiveToolHead;

                    var tmpTool = product.ActiveToolHead;
                    product.ActiveToolHead = 0;
                    product.SetHeaterTemp(refTemp);
                    product.EnableHeater();
                    product.ActiveToolHead = 1;
                    product.SetHeaterTemp(refTemp);
                    product.EnableHeater();
                    product.ActiveToolHead = tmpTool;

                    // T0 Coarse Probe

                    (mSamplesCoarse, lSamplesCoarse) = GridProbe((startX, startY, startZ), (coarseInc, coarseInc), (coarseN, coarseN), 1, minZ, toolHead);
                    if (!_mreEvent.WaitOne(1))
                        return;

                    var rowMeanV = rowMean(mSamplesCoarse);
                    var colMeanV = colMean(mSamplesCoarse);

                    var maxRowMean = rowMeanV.AsArray().Max();
                    var maxRowMeanPos = Array.IndexOf(rowMeanV.AsArray(), maxRowMean);
                    var maxColMean = colMeanV.AsArray().Max();
                    var maxColMeanPos = Array.IndexOf(colMeanV.AsArray(), maxColMean);

                    maxSample = mSamplesCoarse.AsColumnMajorArray().Max();
                    samplePos = Array.IndexOf(mSamplesCoarse.Storage.AsColumnMajorArray(), maxSample);
                    (r, c) = (maxRowMeanPos, maxColMeanPos);
                    (maxX, maxY) = (startX + coarseInc * c, startY + coarseInc * r);

                    Console.WriteLine("Result Matrix");
                    Console.WriteLine($"{mSamplesCoarse.ToMatrixString()}");
                    Console.WriteLine($"Maximum: {maxX} {maxY} {maxSample}");

                    // T0 Fine Probe

                    startX = maxX - fineInc * ((fineN - 1) / 2);
                    startY = maxY - fineInc * ((fineN - 1) / 2);

                    (mSamplesFine, lSamplesFine) = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead);
                    if (!_mreEvent.WaitOne(1))
                        return;

                    minSample = mSamplesFine.AsColumnMajorArray().Min();
                    samplePos = Array.IndexOf(mSamplesFine.Storage.AsColumnMajorArray(), minSample);
                    (r, c) = (samplePos % fineN, samplePos / fineN);
                    (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

                    Console.WriteLine("Result Matrix");
                    Console.WriteLine($"{mSamplesFine.ToMatrixString()}");
                    Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

                    // T0 Validation Probe

                    startX = minX - fineInc * ((fineN - 1) / 2);
                    startY = minY - fineInc * ((fineN - 1) / 2);

                    (mSamplesFine, lSamplesFine) = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead);
                    if (!_mreEvent.WaitOne(1))
                        return;

                    minSample = mSamplesFine.AsColumnMajorArray().Min();
                    samplePos = Array.IndexOf(mSamplesFine.Storage.AsColumnMajorArray(), minSample);
                    (r, c) = (samplePos % fineN, samplePos / fineN);
                    (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

                    Console.WriteLine("Result Matrix");
                    Console.WriteLine($"{mSamplesFine.ToMatrixString()}");
                    Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

                    // Move Everything Back

                    product.ToolHeads[product.ActiveToolHead].Z.MoveRelative(Directions.POSITIVE, 25, double.Parse(tbZJogSpeed.Text));

                    while (product.ToolHeads[product.ActiveToolHead].Z.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return;
                    }

                    //product.ToolHeads[0].X.MoveAbsolute(20, double.Parse(tbXYJogSpeed.Text));
                    //product.ToolHeads[0].Y.MoveAbsolute(20, double.Parse(tbXYJogSpeed.Text));

                    //while (product.ToolHeads[0].X.IsInMotion || product.ToolHeads[0].Y.IsInMotion)
                    //{
                    //    if (!_mreEvent.WaitOne(100))
                    //        return;
                    //}

                    tmpTool = product.ActiveToolHead;
                    product.ActiveToolHead = 0;
                    product.SetHeaterTemp(0);
                    product.DisableHeater();
                    product.ActiveToolHead = 1;
                    product.SetHeaterTemp(0);
                    product.DisableHeater();
                    product.ActiveToolHead = tmpTool;
                }
                catch
                {

                }
            });
        }
    }
}

using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Support.Interfaces;

using System;
using System.Text;
using System.Threading;

namespace Essentium3D.HAL.Builder.Models
{
    public abstract class Hse240Base : HseCommon
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        public override string ConfigFilePath => $"{HSEFilePathCommon.CONFIG_BASE_PATH}{HSEFilePaths240.CONFIG_FOLDER}";
        public event EventHandler<double> RaiseCalibrationProgressUpdate;

        private double _totalProbeSamples = 1;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;

        #endregion Members

        #region Properties
        /// <summary>
        /// Controls the the enabing of 80v power to the machine.
        /// </summary>
        public IDigitalOutput SoftEnable { get; set; }
        public IDigitalOutput[] BuildVolumeLights { get; set; } = new IDigitalOutput[2];

        public IStatusItem<bool>[] BuildVolumeLightsStatus { get; } = new IStatusItem<bool>[2];

        public IStatusItem<int> MCodeBedSetPoint { get; }

        public IStatusItem<int> MCodeIR1SetPoint { get; }

        public IStatusItem<int> MCodeIR2SetPoint { get; }

        public IStatusItem<int> MCodeFFSetPoint { get; }

        public IStatusItem<int> MCodeFFPotSetPoint { get; }

        public IDigitalInput CalibrationSensor { get; protected set; }

        public IStatusItem<bool> CalibrationSensorStatus { get; protected set; }

        public IMcodeStatus McodeStatus { get; set; }

        public IStatusItem<bool> MCodeBedRequest { get => McodeStatus.MCodeBedRequest; set => Controller101.SetRegister(Registers240.Controller101.MCODE_REQUEST_BED, value.Value); }

        public IStatusItem<bool> MCodeIR1Request { get => McodeStatus.MCodeIR1Request; set => Controller101.SetRegister(Registers240.Controller101.MCODE_REQUEST_IR1, value.Value); }

        public IStatusItem<bool> MCodeIR2Request { get => McodeStatus.MCodeIR2Request; set => Controller101.SetRegister(Registers240.Controller101.MCODE_REQUEST_IR2, value.Value); }

        public IStatusItem<bool> MCodeFFRequest { get => McodeStatus.MCodeFFRequest; set => Controller101.SetRegister(Registers240.Controller101.MCODE_REQUEST_FF, value.Value); }

        public override double PrintProgress { get; }

        public virtual bool IsPrintPaused { get; set; }

        public override double DynamicZOffset { get; set; }

        public override double TopoDisipationDistance { get; set; }

        public double CalibrationProgress => GetCalibrationStatus();

        public FileWatcherList<GoToPoint> BedMappingPoints = new FileWatcherList<GoToPoint>();

        public FileWatcherList<Point3D> BedMappingResults = new FileWatcherList<Point3D>();

        public IStatusItem<LoggerState> LoggerState { get; protected set; }

        public Registers240 Registers240 { get; } = new Registers240();

        #endregion Properties

        #region Methods

        #region Public

        public override void AbortCalibrationRoutine()
        {
            throw new BaseNotImplementedException();
        }

        
        public override void AbortAll()
        {
            IsAborted = true;
            IsPrintPaused = false;
            AbortCalibrationRoutine();
            base.AbortAll();
            TopoEnable = TopoState.DisableHead;
        }

        public override void BedHomeRoughTouch()
        {
            throw new BaseNotImplementedException();
        }

        public override void BedMapping(int toolHead = 0)
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateAxes()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateAxesList()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateCncAxes()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateCommunicationPorts()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateControllers()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateParameters()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreatePeripherals()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateToolHead()
        {
            throw new BaseNotImplementedException();
        }

        public override dynamic GetStatus()
        {
            throw new BaseNotImplementedException();
        }

        public override void SetHomePositions()
        {
            throw new BaseNotImplementedException();
        }

        public override bool HomeAll()
        {
            throw new BaseNotImplementedException();
        }

        public override TopoState GetTopoState()
        {
            throw new BaseNotImplementedException();
        }

        public override void SetTopoState(TopoState topoState)
        {
            throw new BaseNotImplementedException();
        }

        public sealed override void StartDataLogging()
        {
            throw new NotImplementedException();
        }

        public sealed override void StopDataLogging()
        {
            throw new NotImplementedException();
        }

        public override void OpenLatestDataLog()
        {
            throw new NotImplementedException();
        }

        public sealed override void CloseSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelayClose.Set(true);
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelayClose.Set(false);
        }

        public sealed override void OpenSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelayOpen.Set(true);

            Thread.Sleep(100);

            _currentToolhead.HozzleSafetyRelayOpen.Set(false);
        }

        public sealed override void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            double X = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.X];
            double Y = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            double Z = _currentToolhead._z.Position + _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Z];

            if (retractExtruder)
            {
                double eSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];
                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            double prevXYSpeed = XYSpeed;
            double prevZSpeed = ZSpeed;
            XYSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];
            MoveToPoint(X, Y, Z, true);
            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;
        }
        
        /// <summary>
        /// Pulses digital output to enable machine. (this is a substitute for the hardware enable button).
        /// </summary>
        public void SoftwarePowerEnable()
        {

            SoftEnable.Set(true);
            Thread.Sleep(100); //Wait for subroutine to process
            SoftEnable.Set(false);
        }

        public sealed override void PrepareMachine()
        {
            Logger.WriteLine("Start Prepare Machine Routine");
            Logger.WriteLine("Downloading Parameters..");
            MainAxes.ForEach(a => a.Disable());
            MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            _toolHeads.ForEach(th => th.ConfigureRTD());
            SetDefaultLimits();

            Logger.WriteLine("Resetting Hozzle Safetty Relay...");
            _toolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelayClose.Set(true);
                Thread.Sleep(100);
                t.HozzleSafetyRelayClose.Set(false);

                //send the hozzle CTE ratio to the user programs. 
                Controller101.SetRegister<int>(t.Reg_HozzleCTE_Num.ToString(), t.Settings.Hozzle_CTE_Num);
                Controller101.SetRegister<int>(t.Reg_HozzleCTE_Den.ToString(), t.Settings.Hozzle_CTE_Den);


                Controller101.SetRegister<int>(t.Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.GetId()]);
            });

            SoftwarePowerEnable();

            Logger.WriteLine("Recovering Standby Machine Status...");
            Recover();
            Logger.WriteLine("Done Prepare Machine Routine");
        }

        public sealed override void Recover()
        {
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
        }

        public sealed override string ReportVendorSpecificError()
        {
            StringBuilder sb = new StringBuilder();
            ToolHeadAlarmsList.ForEach(t => sb.Append(t.ReportVendorError()));
            ControllerAlarmList.ForEach(c => sb.Append(c.ReportVendorError()));
            return sb.ToString();
        }

        #endregion Public

        #region Protected

        /// <summary>
        /// Event wrapper for progress updates during calibration
        /// </summary>
        protected virtual void OnRaiseCalibrationProgressUpdate()
        {
            // Make a temporary copy of the event to avoid possibility of
            // a race condition if the last subscriber unsubscribes
            // immediately after the null check and before the event is raised.
            EventHandler<double> raiseEvent = RaiseCalibrationProgressUpdate;

            // Event will be null if there are no subscribers
            raiseEvent?.Invoke(this, CalibrationProgress);
        }

        #endregion Protected

        #region Private

        private double GetCalibrationStatus()
        {
            return ((_currentCalibrationStage + _currentProbeSample / _totalProbeSamples) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;
        }

        #endregion Private

        #endregion Methods

        #region Nested

        public class BaseNotImplementedException : NotImplementedException
        {
            public BaseNotImplementedException() : base("Implemented in derived class.")
            {

            }
        }

        #endregion Nested
    }
}

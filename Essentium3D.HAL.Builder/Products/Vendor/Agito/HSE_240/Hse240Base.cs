using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240
{
    public class Hse240Base : HseCommon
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

        public override string ConfigFilePath => $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";

        public event EventHandler<double> RaiseCalibrationProgressUpdate;
        
        private double _totalProbeSamples = 1;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;

        #endregion Members

        #region Properties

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

        public IStatusItem<bool> MCodeBedRequest { get => McodeStatus.MCodeBedRequest; set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_BED, value.Value); }

        public IStatusItem<bool> MCodeIR1Request { get => McodeStatus.MCodeIR1Request; set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR1, value.Value); }

        public IStatusItem<bool> MCodeIR2Request { get => McodeStatus.MCodeIR2Request; set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR2, value.Value); }

        public IStatusItem<bool> MCodeFFRequest { get => McodeStatus.MCodeFFRequest; set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_FF, value.Value); }

        public override double PrintProgress { get; }
        
        public override TopoState TopoEnable { get; set; }
        
        public override double DynamicZOffset { get; set; }
        
        public override double TopoDisipationDistance { get; set; }

        public double CalibrationProgress => GetCalibrationStatus();


        public FileWatcherList<GoToPoint> BedMappingPoints = new FileWatcherList<GoToPoint>();

        public FileWatcherList<Point3D> BedMappingResults = new FileWatcherList<Point3D>();

        public IStatusItem<LoggerState> LoggerState { get; protected set; }



        #endregion Properties

        #region Constructor


        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public

        public override void CreateStatus()
        {
            base.CreateStatus();
        }

        public override void AbortCalibrationRoutine()
        {
            throw new NotImplementedException();
        }

        public override void BedHomeRoughTouch()
        {
            throw new NotImplementedException();
        }

        public override void BedMapping(int toolHead = 0)
        {
            throw new NotImplementedException();
        }

        public override void CloseSafetyRelay()
        {
            throw new NotImplementedException();
        }

        public override void CreateAxes()
        {
            throw new NotImplementedException();
        }

        public override void CreateAxesList()
        {
            throw new NotImplementedException();
        }

        public override void CreateCncAxes()
        {
            //throw new NotImplementedException();
        }

        public override void CreateCommunicationPorts()
        {
            throw new NotImplementedException();
        }

        public override void CreateControllers()
        {
            throw new NotImplementedException();
        }

        public override void CreateParameters()
        {
            throw new NotImplementedException();
        }

        public override void CreatePeripherals()
        {
            throw new NotImplementedException();
        }

        public override void CreateToolHead()
        {
            throw new NotImplementedException();
        }

        public override dynamic GetStatus()
        {
            throw new NotImplementedException();
        }

        public override void OpenLatestDataLog()
        {
            throw new NotImplementedException();
        }

        public override void OpenSafetyRelay()
        {
            throw new NotImplementedException();
        }


        public override void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            throw new NotImplementedException();
        }

        public override void PrepareMachine()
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
            });

            Logger.WriteLine("Recovering Standby Machine Status...");
            Recover();
            Logger.WriteLine("Done Prepare Machine Routine");
        }

        public override void Recover()
        {
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
        }

        public override string ReportVendorSpecificError()
        {
            throw new NotImplementedException();
        }

        public override void SetHomePositions()
        {
            throw new NotImplementedException();
        }

        public override void StartDataLogging()
        {
            throw new NotImplementedException();
        }

        public override void StopDataLogging()
        {
            throw new NotImplementedException();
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
            return ((_currentCalibrationStage + (_currentProbeSample / _totalProbeSamples)) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;
        }

        public override bool HomeAll()
        {
            throw new NotImplementedException();
        }

        public override TopoState GetTopoState()
        {
            throw new NotImplementedException();
        }

        public override void SetTopoState(TopoState topoState)
        {
            throw new NotImplementedException();
        }

        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }
}

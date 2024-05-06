using Common;
using Common.Events;
using CommonApp;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.DeD.Data;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Support.Models;
using MathNet.Numerics.LinearAlgebra.Double;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Common.GatedEvents;
using CommonApp.Events;
using CommonNet6;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Hse.Models.Agito;
using CommonNet6.Settings;
using Essentium3D.DeD.Models.GCode;
using Essentium3D.Hse.Interfaces.ToolHeads;
using System.ComponentModel;

namespace Essentium3D.DeD.Models
{
    public class DeDProduct : DeDProductBase, IAgitoProduct
    {
        #region Members
        private readonly string _axisFilePath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.AGITO_FOLDER}{FilePathCommon.AXES_FOLDER}";
        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";

        #endregion

        #region Properties
        public override double PrintProgress { get => _gcodeTotal != 0 ? _gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value) / (double)_gcodeTotal * 100.0 : 0; }


        AgitoStatusItem<LoggerState> _loggerState;
        public bool IsABLActive { get; protected set; }
        public FileWatcherList<Iteration> ABLIterations { get; set; } = new FileWatcherList<Iteration>();
        public FileWatcherList<GoToPoint> ABLPoints { get; set; } = new FileWatcherList<GoToPoint>();
        public BedLevelPointSettings BedLevelPoints { get; set; }
        public int ABLIndex { get; set; }
        public override HardwareCollection HardwareDevices { get; } = DataManager.Instance.Peripherals;
        public double ABLLastSample { get; set; }

        #region FOR PRODUCTS WITH SYNC BED 

        public SyncBedSettings SyncBedParameters { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z2 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z3 { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        #endregion FOR PRODUCTS WITH SYNC BED 
        #endregion

        #region Laser

        public LaserSettings LaserSettings { get; set; }

        public override long PrintTotalLines => throw new NotImplementedException();

        public override long PrintCurrentLine => throw new NotImplementedException();
        #endregion

        #region Events
        public event EventHandler<double> RaiseCalibrationProgressUpdate;

        #endregion Events

        #region Constructor

        public DeDProduct()
        {
            _statusSettings = StatusSettings.Load($"{ConfigFilePath}{FileNames.STATUS_PARAMS}");
            _eventSettingsCommon = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}");
            MinFirmwareVersion = Versions.MinFw;
            MinUserProgramVersion = Versions.MinUp;

            GatedEventBase.Subscribe(AppEvents.TouchPart, TouchPartHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeight, PartHeightHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.StartMove, StartMoveHandler);
            GatedEventBase.Subscribe(CommonEvents.StartMoveRelative, StartMoveHandler);
            GatedEventBase.Subscribe(CommonEvents.WaitForMove, WaitForMoveHandler);
            Build();
        }

        #endregion Constructor

        #region Build
        public override void CreateParameters()
        {
            AgitoSettings = AgitoSettings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.AGITO_PARAMS}").Backup().Save();
            EventSettings = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}").Backup().Save();
            UserSettings = UserSettingsCommon.Load($"{ConfigFilePath}{FileNames.USER_PARAMS}").Backup().Save();
            BedSettings = Settings.BedSettings.Load($"{base.ConfigFilePath}{FileNames.BED_PARAMS}").Backup().Save();
            CncSettings = CncSettingsCommon.Load($"{ConfigFilePath}{FileNames.CNC_PARAMS}").Backup().Save();
            CalibrationSettings = CalibrationSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_PARAMS}").Backup().Save();
            SyncBedParameters = SyncBedSettings.Load(($"{_featuresPath}{FileNames.SYNC_BED_PARAMS}")).Backup().Save();
            BedLevelPoints = BedLevelPointSettings.Load((($"{_featuresPath}{FileNames.BED_LEVEL_POINTS}"))).Backup().Save();
        }
        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.MESSENGER_101}");
            Messenger101.MessageErrorEvent -= Messenger101_MessageErrorEvent;
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            _messengers = new List<Messenger> { Messenger101 };
        }

        public override void CreateAxes()
        {
            X0 = new AgitoMainAxis(Settings.X0.Load($"{_axisFilePath}{FileNames.X}").Backup().Save().Cast(), Messenger101);
            Y0 = new AgitoMainAxis(Settings.Y0.Load($"{_axisFilePath}{FileNames.Y}").Backup().Save().Cast(), Messenger101);
            Z0 = new AgitoMainAxis(Z1.Load($"{_axisFilePath}{FileNames.Z}").Backup().Save().Cast(), Messenger101);
            Z2 = AxisFactory.Instance.Create($"{_axisFilePath}{FileNames.Z2}", Messenger101); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{_axisFilePath}{FileNames.Z3}", Messenger101); //Z3 xml configuration file
            E0 = new AgitoExtruder(Settings.E0.Load($"{_axisFilePath}{FileNames.E}").Backup().Save().Cast(), Messenger101);
        }

        public override void CreateAxesList()
        {
            Controller101Axes = new List<Axis> { X0, Y0, Z0, E0 }; //H0 - Need to figure out H0, this is not a driver but an IO module and does not have the same available commands.
            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z0 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 }; 
            Extruders = new List<AgitoExtruder> { E0 };
        }

        public override void CreateControllers()
        {
            Controller101 = ControllerFactory.Instance.Create($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controllers = new List<Controller> { Controller101 };
        }

        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(Registers.Controller101.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Registers.Controller101.EXTRUDER_K_VALUE_E0);
            E0.CncMotionMode = new Register(Registers.Controller101.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Registers.Controller101.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Registers.Controller101.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Registers.Controller101.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(Registers.Controller101.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();


            //Initialize CNC Axes
            Controller101.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };

            ConversionUtilities.ConfigurePathUnitsConversion(X0.InitialConfiguration.UserUnitsDenominator / X0.InitialConfiguration.UserUnitsNumerator);
            ConversionUtilities.ConfigureVerticalUnitsConversion(Z0.InitialConfiguration.UserUnitsDenominator / Z0.InitialConfiguration.UserUnitsNumerator);
        }

        public override void CreatePeripherals()
        {
            //Configure Calibration Sensor
            var calSensorConfig = CalibrationSensorSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_SENSOR_CONFIG}");

            var calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new AgitoDigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            CreateLaser();

        }

        private void CreateLaser()
        {
            LaserSettings = LaserSettings.Load($"{_featuresPath}{FileNames.LASER_PARAMS}").Backup().Save();
            Laser = new AgitoNuburoLaser(LaserSettings, Messenger101);
        }

        public override void CreateToolHead()
        {
            var settingsT0 = ToolheadT0Settings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_0}").Backup().Save();

            T0 = new AgitoDedToolhead(new List<Axis> { X0, Y0, Z0, E0 }, E0, settingsT0);
            T0.Reg_MoveToTouch = new Register(Registers.Controller101.EXTRUDE_TO_TOUCH);
            T0.Reg_MaxMoveToTouch = new Register(Registers.Controller101.MAX_Z_MOVEMENT_TO_TOUCH);
            T0.Reg_TouchSpeed = new Register(Registers.Controller101.TOUCH_SPEED);

            ToolHeads.Add(T0);
        }
        /// <summary>
        /// Create gcodes
        /// </summary>
        public override void CreateGcodes()
        {
            // Create base G/M/Tcodes
            base.CreateGcodes();

            //TODO: Refactor Codes to avoid having HSE mcodes on DED
            Codes.Remove("M104");
            Codes.Remove("M106");
            Codes.Remove("M109");
            Codes.Remove("M140");
            Codes.Remove("M141");
            Codes.Remove("M190");
            Codes.Remove("M191");
            Codes.Remove("M205");
            Codes.Remove("M400");
            Codes.Remove("M420");
            Codes.Remove("M900");

            //Remove HSE peripherals
            PeripheralMCode.Remove(106);
            PeripheralMCode.Remove(140);
            PeripheralMCode.Remove(141);
            PeripheralMCode.Remove(190);
            PeripheralMCode.Remove(191);

            // Create insances of machine specific gcode classes
            var G1 = new Gcode1();
            var G27 = new Gcode27();
            var G38 = new Gcode38();

            // Add machine specific gcodes to dictionary
            Codes.Add("G0", G1);
            Codes.Add("G1", G1);
            Codes.Add("G27", G27);
            Codes.Add("G38", G38);

            // Create instances of machine specific mcode classes  
            //Mcode107 M107 = new Mcode107(ToolHeads);

            // Add machine specific mcodes to dictionary

            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            TCode0 T0 = new TCode0();
            // Add machine specific mcodes to dictionary
            Codes.Add("T0", T0);

            // Add Laser specific mcodes to dictionary
            Codes.Add("M2", new Mcode2());
            Codes.Add("M3", new Mcode3());
            Codes.Add("M4", new Mcode4());
            Codes.Add("M5", new Mcode5());
            Codes.Add("M6", new Mcode6());
            Codes.Add("M7", new Mcode7());
            Codes.Add("M8", new Mcode8());
            Codes.Add("M9", new Mcode9());
            Codes.Add("M10", new Mcode10());
            Codes.Add("M11", new Mcode11());
            Codes.Add("M80", new Mcode80());
            Codes.Add("M81", new Mcode81());

            // ----------- Peripheral Mcode register dictionary -----------// 
        }


        /// <summary>
        /// Create status
        /// </summary>
        public override void CreateStatus()
        {
            base.CreateStatus();

            foreach (var toolHead in ToolHeads)
            {
                var dedToolHead = toolHead as AgitoDedToolhead;
                if (dedToolHead == null)
                    throw new Exception($"Must specify {typeof(AgitoDedToolhead).Name}");
                var toolHeadStatus = new AgitoDEDToolStatus(dedToolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            foreach (var toolHead in ToolHeads)
            {
                //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
                var toolHeadAlarms = new AgitoDEDToolAlarms(toolHead);

                ToolHeadAlarmsList.Add(toolHeadAlarms);
                _alarmsMonitor.agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());
            }

            // Add all product specific Status
            CNCStatus = new AgitoCncStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCncStatus).CreateStatusList());

            CreatePeripheralStatus();

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }

        protected override void CreatePeripheralStatus()
        {
            _loggerState = new AgitoStatusItem<LoggerState>(Messenger101, "ALoggerStatus[3]", x => (LoggerState)x);
            _statusMonitor.agitoStatusItems.Add(_loggerState);

            CalibrationSensorStatus = new AgitoStatusItem<bool>((CalibrationSensor as AgitoDigitalInput).IOSource, "FInPort", x => (x & 1 << (CalibrationSensor as AgitoDigitalInput).InputNum - 1) != 0);
            //_statusMonitor.agitoStatusItems.Add(CalibrationSensorStatus);

            // List of Mcode with the same conversion. 
            foreach (var mCode in PeripheralMCode)
            {
                foreach (var requestSetParamsBase in PeripheralMCode[mCode.Key].RequestSetParameterList)
                {
                    var requestSetParams = requestSetParamsBase as RequestSetParameters;
                    // Check if the request has been set for this argument and head for this MCode.
                    if (requestSetParams == null)
                    {
                        throw new Exception("StatusMonitor_OnCycledEnded, wrong type supplied");
                    }
                    else
                    {
                        // Add request monitor for each request setpoint param group in this mcode
                        Register requestRegisterSarg = requestSetParams.RequestRegister;
                        requestSetParams.RequestMonitor = new AgitoStatusItem<bool>(Messenger101, requestRegisterSarg.ToString(), x => x != 0);
                        _statusMonitor.agitoStatusItems.Add(requestSetParams.RequestMonitor);

                        // Add setpoint monitor for each request setpoint param group in this mcode
                        Register setpointtRegisterSarg = requestSetParams.SetpointRegister;
                        requestSetParams.SetpointMonitor = new AgitoStatusItem<double>(Messenger101, setpointtRegisterSarg.ToString(), x => x);
                        _statusMonitor.agitoStatusItems.Add(requestSetParams.SetpointMonitor);
                    }
                }
            }

            LaserStatus = new AgitoStatusItem<bool>(Messenger101, $"{LaserSettings.Port}DInPort", x => (x & (1 << LaserSettings.LaserStatusDIn - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(LaserStatus);

            LaserWarningSignal = new AgitoStatusItem<bool>(Messenger101, $"{LaserSettings.Port}DInPort", x => (x & (1 << LaserSettings.WarningSignalDIn - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(LaserWarningSignal);

            LaserErrorSignal = new AgitoStatusItem<bool>(Messenger101, $"{LaserSettings.Port}DInPort", x => (x & (1 << LaserSettings.ErrorSignalDIn - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(LaserErrorSignal);

        }

        #endregion Build

        #region Logging

        public override void StartDataLogging()
        {
            var BasePath = Path.GetFileNameWithoutExtension(FileName);

            string VideoInformationFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER, "VideoRecordingInfo.json");
            var Settings = LayerVideoSettings.Load(VideoInformationFile);
            Settings.FileName = Path.Combine(FileDirectory, $"{BasePath}.avi");
            Settings.Save();                                        // Save file name for video recording
            Messenger101.SetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON, true);
            Thread.Sleep(2000);                                      // Allow time for video recording to start

            // NOTE: ANY CHANGE ON LOG FILE FORMAT PLEASE CHANGE VERSION
            ConfigureLogger(Controller101);
            Controller101.DataLogger.LogFileName = $"{BasePath}.csv";
            Controller101.DataLogger.LogFilePath = FileDirectory + "\\";
                                                                    // Logger does not use Path.Combine() or put in separator
            List<string> columnNames = new List<string> { "TimeStamp[sec]", "Samples",
                "X_PosRef",         "X_Pos",        "X_VelRef",     "X_Vel",        "X_Current",
                "Y_PosRef",         "Y_Pos",        "Y_VelRef",     "Y_Vel",        "Y_Current",
                "Z_PosRef",         "Z_Pos",        "Z_VelRef",     "Z_Vel",        "Z_Current",
                "E_PosRef",         "E_Pos",        "E_VelRef",     "E_Vel",        "E_Current",
                "CNC_SegmentID",    "LaserPower",   "LaserFactor",  "MPArea",       "MPFormFactor", 
                "MPEccentricity",   "MPDia0",       "MPDia90",      "Cx",           "Cy"};

            LoggerHeader loggerHeader = new LoggerHeader
            {
                Version = new Version("1.0.3"),  // <---- CHANGE HERE 
                ProductModel = "DeD",
                ColumnNames = columnNames,
                Description = $"This file contains Axis data of: X, Y, Z, E, CNC Segment ID, LaserPower\n" +
                $"Conversions: X=[{X0.ConvertToCounts(1)} counts/mm], Y=[{Y0.ConvertToCounts(1)} counts/mm], Z=[{Z0.ConvertToCounts(1)} counts/mm], E=[{E0.ConvertToCounts(1)} counts/mm]\n" +
                $"Working Distance: {CurrentToolHead.Settings.ToolOffset:F3}" ,
                FileName = FileName,
                MachineID = "000",
            };
            Controller101.DataLogger.StartUploadTimer(loggerHeader);
        }

        private readonly Register LaserFactor = new Register(Registers.Controller101.MELT_POOL_LASER_FACTOR);
        private readonly Register MPArea = new Register(Registers.Controller101.MELT_POOL_AREA);
        private readonly Register MPFormFactor = new Register(Registers.Controller101.MELT_POOL_FORMFACTOR);
        private readonly Register MPEccentricity = new Register(Registers.Controller101.MELT_POOL_ECCENTRICITY);
        private readonly Register MPDiameter0 = new Register(Registers.Controller101.MELT_POOL_DIAMETER0);
        private readonly Register MPDiameter90 = new Register(Registers.Controller101.MELT_POOL_DIAMETER90);
        private readonly Register MPCentroidX = new Register(Registers.Controller101.MELT_POOL_CENTROID_X);
        private readonly Register MPCentroidY = new Register(Registers.Controller101.MELT_POOL_CENTROID_Y);

        protected void ConfigureLogger(Controller controller)
        {
            int check = controller.InitialConfiguration.DataLoggerGap;
            controller.DataLogger.Gap = check;
            controller.DataLogger.LogMode = controller.InitialConfiguration.DataLoggerMode;
            controller.DataLogger.UploadRefreshPeriod = controller.InitialConfiguration.UploadRefreshPeriod;
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);

            //// Port     A B C D Misc
            //// Group    1 2 3 4 5
            //// Axis     X Y Z E Misc

            // ADD Misc: CNC Segment ID, LaserPower, Laser Power Factor, melt pool parameters
            int group = 5;
            controller.DataLogger.ConfigureLogDataEntry((ToolHeads[0].X as Axis), $"CNCAStatus", isArray: true, 9, group: group, 1);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, "AOutPort", true, index: 1, group: group, entryNum: 2);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{LaserFactor.ArrayType}", true, LaserFactor.Index, group, 3);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPArea.ArrayType}",true, MPArea.Index, group, 4);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPFormFactor.ArrayType}", true, MPFormFactor.Index, group, 5);
            group = 6;
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPEccentricity.ArrayType}", true, MPEccentricity.Index, group, 1);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPDiameter0.ArrayType}", true, MPDiameter0.Index, group, 2);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPDiameter90.ArrayType}", true, MPDiameter90.Index, group, 3);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPCentroidX.ArrayType}", true, MPCentroidX.Index, group, 4);
            controller.DataLogger.ConfigureLogDataEntry(((AgitoNuburoLaser)Laser)._IOPort, $"{MPCentroidY.ArrayType}", true, MPCentroidY.Index, group, 5);
        }

        public override void StopDataLogging()
        {
            Logger.WriteDebug("StopDataLogging");
            Messenger101.SetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON, false);
            Controller101.DataLogger.StopUploadTimer();
            Logger.WriteDebug("StopDataLogging Done");
        }

        #endregion Logging

        public override void OpenLatestDataLog()
        {
            Process.Start(UserSettings.DefaultTextEditor, $"{Controller101.DataLogger.LogFilePath}{Controller101.DataLogger.LogFileName}");
        }

        #region File Processing

        public string LayerFileName(int layer) { return $"{FileSourceNoExtension}, Layer {layer}.gcode"; }

        private bool BeforeCommandsDone = false;
        private bool AfterCommandsDone = false;
        private List<string> FirstTrace;
        private List<string> BeforeTrace;
        private List<string> AfterTrace;

        private void ReadSpecialCommands(int layer)
        {
            if (layer == 1)
            {
                string filename = Path.Combine(ConfigFilePath, $"Commands before first trace.gcode");
                FirstTrace = new List<string>();
                if (File.Exists(filename))
                {
                    StreamReader In = new StreamReader(filename);
                    while (!In.EndOfStream)
                    {
                        FirstTrace.Add(In.ReadLine());
                    }
                    In.Close();
                }
            }

            if (!BeforeCommandsDone)
            {
                string filename = Path.Combine(ConfigFilePath, $"Layer {layer} commands before each trace.gcode");
                if (File.Exists(filename))
                {
                    BeforeTrace = new List<string>();
                    StreamReader In = new StreamReader(filename);
                    while (!In.EndOfStream)
                    {
                        BeforeTrace.Add(In.ReadLine());
                    }
                    In.Close();
                }
                else
                {
                    BeforeCommandsDone = true;
                }
            }

            if (!AfterCommandsDone)
            {
                string filename = Path.Combine(ConfigFilePath, $"Layer {layer} commands after each trace.gcode");
                if (File.Exists(filename))
                {
                    AfterTrace = new List<string>();
                    StreamReader In = new StreamReader(filename);
                    while (!In.EndOfStream)
                    {
                        AfterTrace.Add(In.ReadLine());
                    }
                    In.Close();
                }
                else
                {
                    AfterCommandsDone = true;
                }
            }
        }

        private int LayerCount;
        private string FileSourceNoExtension;
        public int ProcessFile(string filePath)
        {
            var delimiters = new char[] { ' ', ',' };
            var file = Path.GetFileName(filePath);
            FileSourceNoExtension = Path.GetFileNameWithoutExtension(filePath);
            StreamReader In = new StreamReader(filePath);

            // Create destination folder for layer files
            FileDirectory = Path.Combine(Path.GetDirectoryName(filePath), $"{FileSourceNoExtension}_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}");
            if (Directory.Exists(FileDirectory))
                Directory.Delete(FileDirectory, true); // Delete old files to avoid confusion
            Thread.Sleep(200);
            Directory.CreateDirectory(FileDirectory);

            // Create separate layer files
            bool FoundFirstLayer = false;
            bool ReadyToStartTrace = false;                     // Not ready for first trace until move to origin
            bool DidFirstTrace = false;
            BeforeCommandsDone = false;
            AfterCommandsDone = false;
            LayerCount = 1;
            ReadSpecialCommands(LayerCount);
            var OutfileName = Path.Combine(FileDirectory, LayerFileName(LayerCount));
            StreamWriter Out = new StreamWriter(OutfileName, false);
            while (!In.EndOfStream)
            {
                string s = In.ReadLine();
                string sLower = s.ToLower();
                string[] tokens = sLower.Split(' ');
                if (sLower.StartsWith("g1 e"))                  // Delete extuder-only motion
                {
                    continue;
                }
                else if (sLower.StartsWith("g1 z"))             // Delete z only movements
                {
                    continue;
                }
                else if (tokens[0] == "g1" && tokens.Length >= 4)
                {                                               // Movement command
                    if (tokens[3].Length > 0)
                    {
                        if (tokens[3].StartsWith('e') && ReadyToStartTrace)
                        {
                            if (!DidFirstTrace)
                            {
                                DidFirstTrace = true;
                                foreach (var item in FirstTrace)
                                {
                                    Out.WriteLine(item);            // First line in trace (s) will be added below
                                }
                            }
                            else
                            {
                                foreach (var item in BeforeTrace)
                                {
                                    Out.WriteLine(item);            // First line in trace (s) will be added below
                                }
                            }
                            ReadyToStartTrace = false;
                        }
                        else if (tokens[3].StartsWith('f') && !ReadyToStartTrace)
                        {                                           // Either a move or the last segment of a weld
                            string FeedrateStr = tokens[3].Substring(1, tokens[3].Length - 1);
                            if (int.TryParse(FeedrateStr, out int Feedrate))
                            {
                                if (Feedrate < 2000)                // Finishing a weld
                                {
                                    int i = s.IndexOf('F');
                                    Out.WriteLine($"{s.Substring(0, i)}E-{CncSettings.TraceEndWireRetraction:F2} {s.Substring(i, s.Length - i)}");
                                    foreach (var item in AfterTrace)
                                    {
                                        Out.WriteLine(item);
                                    }
                                    continue;                       // Already added line read
                                }
                                else                                // Starting a move
                                {
                                    ReadyToStartTrace = true;
                                }
                            }
                        }
                    }
                }
                else if (tokens.Length == 6)                        // Target line looks like this:   ; Layer 1, Z = 0.300
                {
                    if (tokens[0] == ";" && tokens[1] == "layer" && tokens[3] == "z")
                    {
                        ReadyToStartTrace = true;                   // Signal ready for a weld on a new layer in case it is already at the location and doesn't have a fast move first.
                        if (FoundFirstLayer)                        // Ignore first layer label to put header in first layer file
                        {
                            Out.Close();
                            Out = new StreamWriter(Path.Combine(FileDirectory, LayerFileName(++LayerCount)), false);
                            ReadSpecialCommands(LayerCount);
                        }
                        else
                            FoundFirstLayer = true;
                    }
                }
                Out.WriteLine(s);
            }
            In.Close();
            Out.Close();
            return LayerCount;                                      // Must be at least one layer
        }

        #endregion File Processing

        public override void StartCNC()
        {
            IsPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, ToolHeads.ToList<IToolhead>(), CncSettings, Codes);


            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            FillBuffer(CncSettings.ComputerBufferSize);
            Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");

            Controller101.CNCA.Start();
        }

        public override void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            ToolHeads.ForEach(t => t.Extruder.Enable());
            Controller101.CNCA.Start();

            foreach (var t in ToolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (var t in ToolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (var t in ToolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        public override void StopCNC()
        {
            IsPaused = false;
            Logger.WriteDebug("Stopping CNC...");
            _gcodeSegmentStreamer.Close();

            Controller101.CNCA.StopCNC();
        }

        public string CNCLoopExitStatus()
        {
            StringBuilder s = new StringBuilder();
            s.Append($"CNCsegment Last Printed: {Messenger101.GetParameter<int>($"CNCAStatus[9]", 'A')}, Last segment: {Messenger101.GetParameter<int>($"CNCAStatus[8]", 'A')}\n");
            s.Append($"X: Motion: {X0.MotionMode}, MotorOn: {X0.IsEnabled}, ConFlt: {X0.ConFlt}, end reason: {GetAttributesForEnum(X0.MotionReason)}\n");
            s.Append($"Y: Motion: {Y0.MotionMode}, MotorOn: {Y0.IsEnabled}, ConFlt: {Y0.ConFlt}, end reason: {GetAttributesForEnum(Y0.MotionReason)}\n");
            s.Append($"Z: Motion: {Z0.MotionMode}, MotorOn: {Z0.IsEnabled}, ConFlt: {Z0.ConFlt}, end reason: {GetAttributesForEnum(Z0.MotionReason)}\n");
            s.Append($"E: Motion: {E0.MotionMode}, MotorOn: {E0.IsEnabled}, ConFlt: {E0.ConFlt}, end reason: {GetAttributesForEnum(E0.MotionReason)}\n");
            return s.ToString();
        }

        public string GetAttributesForEnum(Enum enumValue)
        {
            string[] fields = enumValue.ToString().Split(',');
            StringBuilder Attributes = new StringBuilder();
            foreach (string s in fields)
            {
                var field = enumValue.GetType().GetField(s.Trim());
                if (field != null)
                {
                    if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                    {
                        if (Attributes.Length > 0)
                            Attributes.Append(", ");
                        Attributes.Append(attribute.Description);
                    }
                }
                else
                {
                    Logger.WriteError($"Unrecognized {s} in enumValue: {enumValue}");
                }
            }
            return Attributes.ToString();
        }


        public GridProbeResult GridProbe((double, double, double) startCord, (double, double) increments, (int, int) nxn, CancellationToken canToken, int nSamples = 1, double minZ = -1, int toolHead = -1, bool dumpToCsv = false, string filenamePrefix = "", bool isBedMapping = false)
        {
            (var startX, var startY, var startZ) = startCord;
            (var incX, var incY) = increments;
            (var numX, var numY) = nxn;

            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];
            var rawSamples = new List<(double, double, double, TriggerSourceType)>();
            var avgSamples = new List<(double, double, double, TriggerSourceType)>();
            var samples = new DenseMatrix(numY, numX);

            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                var message = $"Grid Probe: Z axis not syncronized.";

                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));

                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
            }

            _mre.Set();

            var safeDistance = 0.00;
            var routineZSpeed = 0.00;
            var routineXYSpeed = 0.00;

            if (isBedMapping)
            {
                throw new NotImplementedException();
                CalibrationMinZ = minZ;
               //  safeDistance = BedMapSettings.SafeDistance;
               // routineXYSpeed = BedMapSettings.RoutineXYSpeed;
               // routineZSpeed = BedMapSettings.RoutineZSpeed;
            }
            else
            {
                
            }

            // If not called from bed mapping, move away in Z
            if (!isBedMapping)
            {
                currentToolhead.Z.MoveRelative(Directions.POSITIVE, safeDistance,
                routineZSpeed);

                while (currentToolhead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                    {
                        return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }
            }
            else
            {
                // Setup information to hand to Thales
                BedMappingPoints.Edited = true;
                BedMappingPoints.Values.Clear();
                BedMappingResults.Values.Clear();

                for (int x = 0; x < numX; x++)
                {
                    for (var y = 0; y < numY; y++)
                    {
                        var xc = startX + incX * x;
                        var yc = startY + incY * y;

                        if (x % 2 != 0 && y < numY)
                        {
                            yc = startY + incY * (numY - y - 1);
                        }

                        BedMappingPoints.Values.Add(new GoToPoint()
                        {
                            X = (int)xc,
                            Y = (int)yc,
                            Z_Safe = (int)safeDistance,
                            Sample = false
                        });
                    }
                }
            }

            Logger.WriteDebug($"Starting At: {startX} {startY}");

            currentToolhead.X.MoveAbsolute(startX, routineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, routineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                }
            }

            Thread.Sleep(500);

            // point count
            var n = 0;

            _currentProbeSample = 0;
            _totalProbeSamples = numX * numY * nSamples;

            OnRaiseCalibrationProgressUpdate();

            // Do X points slow
            for (int x = 0; x < numX; x++)
            {
                // Do Y points fast
                for (int y = 0; y < numY; y++)
                {
                    currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                    while (currentToolhead.Z.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }

                    // calculated coordinates to avoid noise from servo system
                    var xc = startX + incX * x;
                    var yc = startY + incY * y;

                    if (x % 2 != 0 && y < numY)
                    {
                        yc = startY + incY * (numY - y - 1);
                    }

                    var cumsum = 0.0;
                    TriggerSourceType source = default;
                    // multi-sample point
                    for (var s = 0; s < nSamples; s++)
                    {
                        n += 1;

                        _currentProbeSample = n;

                        OnRaiseCalibrationProgressUpdate();

                        Logger.WriteDebug($"Sample {n} of {numX * numY * nSamples}");

                        StartCalibrationTouchRoutine();

                        Console.Write("Probing");

                        // Wait for routine
                        while (!IsCalibrationTouchActive)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        Console.WriteLine("Done");

                        var sample = GetCalibrationTouchSample();
                        source = GetCalibrationTouchSource();

                        Logger.WriteDebug($"Sample @ ({xc:F3} {yc:F3}): {sample:F3} type: {source}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add((xc, yc, sample, source));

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
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }
                    }

                    if (isBedMapping)
                    {
                        throw new NotImplementedException();
                        /*
                        BedMappingResults.Values.Add(new Point3D()
                        {
                            X = xc,
                            Y = yc,
                            Z = rawSamples.Last().Item3 + currentToolhead.TriggerDistance
                        });

                        BedMappingPoints.Values.First(p => p.X == xc && p.Y == yc).Sample = true;
                        */
                     }

                    avgSamples.Add((currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples, source));

                    // Don't shift on last point
                    if (y < numY - 1)
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE, incY, routineXYSpeed);
                    }

                    while (currentToolhead.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }
                }

                var skipLastXMove = numX - x <= 1;

                if (!skipLastXMove)
                {
                    // Move to next X row
                    currentToolhead.X.MoveRelative(Directions.POSITIVE, incX, routineXYSpeed);

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }
                }
            }

            BedMappingResults.Edited = true;

            var results = new StringWriter();

            results.WriteLine("Results:");

            foreach ((var px, var py, var pz, var s) in avgSamples)
            {
                results.WriteLine($"{px:F3},{py:F3},{pz:F3},{s}");
            }

            Logger.WriteDebug(results.ToString());

            if (dumpToCsv)
            {
                Directory.CreateDirectory($@"C:\Essentium\LoggingData\{_resultsDir}");
                var logPath = Path.Combine($@"C:\Essentium\LoggingData\{_resultsDir}", $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{filenamePrefix}_{numX}x{numY}.csv");

                using (StreamWriter outputFile = new StreamWriter(logPath, true))
                {
                    outputFile.WriteLine("x,y,z,s");

                    foreach ((var px, var py, var pz, var s) in avgSamples)
                    {
                        outputFile.WriteLine($"{px:F3},{py:F3},{pz:F3},{(int)s}");
                    }
                }
            }

            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = false };
        }

        private double LastPartHeight = 0;
        private double FinalPartHeight = 0;
        private AutoResetEvent WaitForMeasurement = new AutoResetEvent(false);
        /// <summary>
        /// AdjustZOffset - Measure part height and set offset from ideal height specified
        /// </summary>
        public void AdjustZOffset(double ToolOffset = double.MaxValue, bool ManualMeasurement = false)
        {
            if (!IsSynchronized)
            {
                var message = $"AdjustZOffset: Z axis not synchronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));
                return;
            }
            if (ToolOffset == double.MaxValue)
                ToolOffset = CurrentToolHead.Settings.ToolOffset;

            int tries = 0;
            while (CurrentToolHead.IsInMotion && tries < 20)
            {
                Thread.Sleep(100);
                tries++;
            }
            if (CurrentToolHead.IsInMotion)
                throw new Exception("Still in motion at beginning");


            var SaveX = CurrentToolHead.X.Position;
            var SaveY = CurrentToolHead.Y.Position;
            var SaveZ = CurrentToolHead.Z.Position;

            try
            {
                if (ManualMeasurement)
                {
                    double[] SamplePoint;
                    SamplePoint = new double[3];
                    SamplePoint[0] = SaveX - CurrentToolHead.Offsets[0];
                                                                    // Make sample point current position relative to origin
                    SamplePoint[1] = SaveY - CurrentToolHead.Offsets[1];

                    CalibrationMinZ = SaveZ - 20;                   // Permit larger movement when requested by hand
                    MeasureOneHeight(SamplePoint);
                    FinalPartHeight = PartHeight;
                }
                else
                {
                    CalibrationMinZ = SaveZ - 2;                    // Only permit small movement past where it was last printing to avoid collisions.
                    var SamplePoints = _gcodeSegmentStreamer.SamplingPoint();
                    if (SamplePoints.Count == 0)                    // No printing on that layer, so no need to adjust offset
                        return;

                    var SampleHeights = new List<double>();
                    foreach (var samplePoint in SamplePoints)
                    {
                        MeasureOneHeight(samplePoint);
                        SampleHeights.Add(PartHeight);
                    }

                    FinalPartHeight = SampleHeights.Average();
                    if (SampleHeights.Count > 2)
                    {
                        double SelectedValue = SampleHeights[0];
                        for (int i = 1; i < SampleHeights.Count; i++)
                        {
                            if (Math.Abs(SampleHeights[i] - FinalPartHeight) > Math.Abs(SelectedValue - FinalPartHeight))
                                SelectedValue = SampleHeights[i];
                        }
                        SampleHeights.Remove(SelectedValue);        // Remove largest outlier
                        FinalPartHeight = SampleHeights.Average();       // Average remaining samples
                    }
                }

                if (IsAborted)
                    return;

                Logger.WriteDebug($"Moving x,y {SaveX:F3}, {SaveY:F3}");
                CurrentToolHead.X.MoveAbsolute(SaveX, CalibrationSettings.RoutineXYSpeed);
                CurrentToolHead.Y.MoveAbsolute(SaveY, CalibrationSettings.RoutineXYSpeed);

                if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                    throw new Exception("Error moving back to original position");

                if (GetAxesFault() || FinalPartHeight > 500 || FinalPartHeight <= 0 || Double.IsNaN(FinalPartHeight) || IsAborted)
                    throw new Exception("Error measuring part surface");

                if (!ManualMeasurement && (Math.Abs(LastPartHeight - FinalPartHeight) > 2))
                {                                                   // If measurement fails, we might hit the head.  Don't proceed if we get something too off from last time
                    throw new Exception($"Current height, {FinalPartHeight}, is too different from last height, {LastPartHeight}");
                }

                LastPartHeight = FinalPartHeight;

                // Set new z offset for each toolhead
                foreach (var t in ToolHeads)
                {
                    t.Settings.ToolOffset = ToolOffset;
                    t.Offsets[2] = FinalPartHeight + t.Settings.ToolOffset;
                    Logger.WriteInfo($"Setting initial offset: {t.Offsets[2]:F3}, ToolOffset:{t.Settings.ToolOffset}, FinalPartHeight: {FinalPartHeight}");
                    CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.FinalPartHeight, new DoubleArgs() { D = FinalPartHeight }));

                    if (IsAborted)
                        return;

                    t.Z.MoveAbsolute(t.Offsets[2], CalibrationSettings.RoutineZSpeed);
                    if (MotionResult(eMotionAxis.Z))
                        throw new Exception("Error moving Z back to start");
                }
            }
            catch (Exception ex)
            {
                string s = $"Error measuring Z Offset: {ex.Message}";
                Logger.WriteError(s);
                var message = $"Touch Routine T{ActiveToolHeadId} {s}";
                IsAborted = true;
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
            }
            finally
            {
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
            }
        }
        private bool MeasureOneHeight(double[] SamplePoint)
        {
            if (IsAborted)
                return false;

            Logger.WriteDebug($"Moving x,y {SamplePoint[0] + CurrentToolHead.Offsets[0] - PartHeightSensorXOffset:F3}, {SamplePoint[1] + CurrentToolHead.Offsets[1] - PartHeightSensorYOffset:F3}");

            if (IsAborted)
                return false;

            CurrentToolHead.X.MoveAbsolute(SamplePoint[0] + CurrentToolHead.Offsets[0] - PartHeightSensorXOffset, CalibrationSettings.RoutineXYSpeed);
            CurrentToolHead.Y.MoveAbsolute(SamplePoint[1] + CurrentToolHead.Offsets[1] - PartHeightSensorYOffset, CalibrationSettings.RoutineXYSpeed);
            if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                throw new Exception("Error moving to touch Sensor");

            if (IsAborted)
                return false;

            WaitForMeasurement.Reset();
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartPrepare, new BaseArgs(),
                                          new TaskEvent<IntDoubleArgs>(this, AppEvents.MeasurePartHeight, new IntDoubleArgs() { I = 0, D = CurrentToolHead.Z.Position })));
            if (!WaitForMeasurement.WaitOne(10000))             // Use Timeout, critical error will toggle IsAborted, which will trigger this AutoResetEvent 
            {
                var Args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, "Measure part height did not complete on time");
                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
                return false;
            }

            Logger.WriteDebug("Done");

            if (GetAxesFault() || IsAborted)
                throw new Exception("Error measuring part surface");

            Logger.WriteInfo($"Sample @ ({SamplePoint[0]:F3}, {SamplePoint[1]:F3}): {PartHeight:F3}");

            return true;
        }
        public void SetOrigin()
        {
            ToolHeads[0].Offsets[0] = ToolHeads[0].X.Position;
            ToolHeads[0].Offsets[1] = ToolHeads[0].Y.Position;
        }

        private void TouchPartHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            bool valid = false;                                     // Assume sample not valid
            Logger.WriteDebug($"Starting Touch Routine");

            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Start Touch Routine: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
            }
            else if (!IsAborted)
            {
                Z0.Enable();

                if (Args.I != 0)
                { 
                    CalibrationMinZ = CurrentToolHead.Z.Position - Args.I;
                                                                    // Set allowable excursion if requested
                }

                Controller101.SetRegister<int>(Registers.Controller101.Z_SEARCH_SPEED, Z0.ConvertToCounts(Args.D));
                Controller101.SetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_T0, true);

                Thread.Sleep(50);
                int i = 0;
                while (Controller101.GetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_T0) && !IsAborted)
                {
                    Thread.Sleep(100);
                    Logger.WriteDebug($"Z: {Z0.Position}");
                    //CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartReset));
                    // The BLTouch sensor can get locked in a state.  This is a poor way to get around this
                    //if (i++ % 10 == 0)
                    //Logger.WriteDebug($"Sensor Value: {CurrentToolHead.TouchSensor.GetState()}");
                }
                //Logger.WriteDebug($"Sensor Value: {CurrentToolHead.TouchSensor.GetState()}");
                valid = Controller101.GetRegister<bool>(Registers.Controller101.VALID_SAMPLE);
            }

            double result;
            if (valid && !IsAborted)
            {
                result = Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.SAMPLE_T0));// + CurrentToolHead.TriggerDistance;
            }
            else
            {
                result = double.MinValue;
            }
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.TouchPartResult, new DoubleArgs() { D = result }));
        }

        private double PartHeight;
        private void PartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeight = Args.D;
            WaitForMeasurement.Set();
        }

        private double PartHeightSensorXOffset;
        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorXOffset = Args.D;
        }

        private double PartHeightSensorYOffset;
        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorYOffset = Args.D;
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Connect();
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Disconnect();
        }

        private void StartMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            double speed = Args.Speed;
            IAxis ThisAxis;
            switch (Args.AxisID)
            {
                case AxisID.X:
                    ThisAxis = X0;
                    if (speed == 0)
                        speed = CalibrationSettings.RoutineXYSpeed;
                    break;
                case AxisID.Y:
                    ThisAxis = Y0;
                    if (speed == 0)
                        speed = CalibrationSettings.RoutineXYSpeed;
                    break;
                case AxisID.Z:
                    if (!IsSynchronized)
                    {
                        string message = $"StartMove: Z axis not syncronized.";
                        ThisEvent.CancelEvent(this, Args);
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                        return;
                    }
                    ThisAxis = Z0;
                    if (speed == 0)
                        speed = CalibrationSettings.RoutineZSpeed;
                    break;
                default:
                    Logger.WriteDebug($"StartMoveHandler, unrecognized axis: {Args.AxisID}");
                    return;
            }
            if (ThisEvent == CommonEvents.StartMoveRelative)
                ThisAxis.MoveRelative(Args.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, Args.Position, speed);
            else
                ThisAxis.MoveAbsolute(Args.IsPartCoordinates ? Args.Position + CurrentToolHead.Offsets[(int)Args.AxisID] : Args.Position, speed);
        }

        private void WaitForMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            eMotionAxis ThisAxis;
            switch (Args.AxisID)
            {
                case AxisID.X:
                    ThisAxis = eMotionAxis.X;
                    break;
                case AxisID.Y:
                    ThisAxis = eMotionAxis.Y;
                    break;
                case AxisID.Z:
                    ThisAxis = eMotionAxis.Z;
                    break;
                default:
                    Logger.WriteDebug($"WaitForMoveHandler, unrecognized axis: {Args.AxisID}");
                    return;
            }
            if (MotionResult(ThisAxis))
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CRITICAL_ERRORS, ModelNames.ToolHead0, $"Error moving Axis {Args.AxisID}"));
            }
        }

        private void FindBedHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (IsConnected)
            {
                var z = CurrentToolHead.Z;
                var prevRevPosLimit = z.MinPositionLimit;
                (z as Axis).MinPositionLimit = -100;
                WaitForMeasurement.Reset();
                CommonEvents.Processor.DoTask(new TaskEvent<IntDoubleArgs>(this, AppEvents.MeasurePartHeight, new IntDoubleArgs() {I = 0, D = z.Position }));
                if (!WaitForMeasurement.WaitOne(10000))             // Use Timeout, critical error will toggle IsAborted, which will trigger this AutoResetEvent 
                {
                    var ErrorArgs = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, "Measure part height did not complete on time");
                    CommonEvents.Processor.AddTask(HseEventArgs.Task(this, ErrorArgs));
                    return;
                }

                var currentPosition = z.Position;
                double newPosition = currentPosition - PartHeight;
                z.Disable();
                ToolHeads[0].Z.SetPosition(newPosition);
                z.SetPositionLimits(prevRevPosLimit, z.MaxPositionLimit - currentPosition + newPosition);
                z.Enable();
                z.HomePosition += -currentPosition + newPosition;
                UpdateZSettings();
                SyncAxes_Reset();
            }
        }

        /// <summary>
        /// Move between head and BL Touch sensor
        /// </summary>
        /// <param name="MoveToBLTouch">True if to move to bltouch, false otherwise</param>
        public void BLTouchAndHeadMove(bool MoveToBLTouch)
        {
            var routineXYSpeed = CalibrationSettings.RoutineXYSpeed;

            try
            {
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));

                double xmove = PartHeightSensorXOffset;
                double ymove = PartHeightSensorYOffset;
                if (MoveToBLTouch)
                {
                    xmove *= -1;
                    ymove *= -1;
                }
                // in the lines below, note that the MoveRelative method takes the absolute value of the offsets
                CurrentToolHead.X.MoveRelative(xmove < 0 ? Directions.NEGATIVE : Directions.POSITIVE, PartHeightSensorXOffset, routineXYSpeed);
                CurrentToolHead.Y.MoveRelative(ymove < 0 ? Directions.NEGATIVE : Directions.POSITIVE, PartHeightSensorYOffset, routineXYSpeed);

                if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                    throw new Exception("Error moving to touch Sensor");
            }
            catch (Exception ex)
            {
                string s = $"Error moving to head: {ex.Message}";
                Logger.WriteError(s);
                var message = $"Touch Routine T{ActiveToolHeadId} {s}";
                IsAborted = true;
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
            }
        }

        [Flags]
        private enum eMotionAxis
        {
            X = 1,
            Y = 2,
            Z = 4
        }

        /// <summary>
        /// Wait for motion to end, return result
        /// </summary>
        /// <returns>True if error on Move, false if move successful</returns>
        private bool MotionResult(eMotionAxis axes)
        {
            InTargetStatType StatusX = CurrentToolHead.X.InTargetStat;
            InTargetStatType StatusY = CurrentToolHead.Y.InTargetStat;
            InTargetStatType StatusZ = CurrentToolHead.Z.InTargetStat;

            while (StatusX == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusX == InTargetStatType.IN_MOTION ||
                   StatusY == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusY == InTargetStatType.IN_MOTION ||
                   StatusZ == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusZ == InTargetStatType.IN_MOTION)
            {
                Thread.Sleep(100);

                StatusX = CurrentToolHead.X.InTargetStat;
                StatusY = CurrentToolHead.Y.InTargetStat;
                StatusZ = CurrentToolHead.Z.InTargetStat;
            }

            return (StatusX != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.X) != 0) || 
                   (StatusY != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.Y) != 0) ||
                   (StatusZ != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.Z) != 0) || 
                   GetAxesFault();
        }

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


        public bool StartTouchRoutine(double ToolOffset)
        {
            try
            {
                AdjustZOffset(ToolOffset, true);
                return true;
            }
            catch (Exception e)
            {
                Logger.WriteError($"Error touching part: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public virtual void StartABL()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Auto Bed Level: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));
                return;
            }

            IsABLActive = true;
            ActiveToolHeadId = 0;
            _mre.Set();
            X0.Enable();
            Y0.Enable();
            Z0.Enable();

            // Retract Extruder on ABL to avoid bending, later disable Extruder
            ToolHeads[0].Extruder.MoveRelative(Directions.NEGATIVE, SyncBedParameters.ExtruderRetractOnABL, UserSettings.ESpeed);
            ToolHeads[0].Extruder.Disable();

            // Make sure mapping isnt applied while sampling
            //TopoEnable = TopoState.Disabled;

            // Open up negative position limit on Z axis during ABL.
            Z0.MinPositionLimit = SyncBedParameters.MinZ;

            // Notify HMI to update view
            ABLIterations = new FileWatcherList<Iteration>() { Edited = true };
            ABLPoints.Edited = true;

            List<Vector3> points = new List<Vector3>();

            // remove Z from ABL points
            List<double[]> blPoints = BedLevelPoints.Points;
            foreach (double[] pos in blPoints)
            {
                if (pos.Length < 3)
                {
                    Logger.WriteDebug("Auto Bed Level Points must have 3 numbers per line.");
                    AbortCalibrationRoutine();
                    return;
                }
                try
                {
                    Vector3 tempPnt = new Vector3(Convert.ToInt32(pos[0]), Convert.ToInt32(pos[1]), Convert.ToInt32(SyncBedParameters.ZStartTouchPosition));
                    points.Add(tempPnt);
                }
                catch
                {
                    Logger.WriteDebug("Auto Bed Level Points parsing issue");
                    AbortCalibrationRoutine();
                }
            }

            // Construct ABLPoints
            ABLPoints.Values.Clear();
            foreach (Vector3 point in points)
            {
                ABLPoints.Values.Add(
                    new GoToPoint()
                    {
                        X = (int)point.X,
                        Y = (int)point.Y,
                        Z_Safe = (int)point.Z,
                        Measure = 0,
                        Sample = false,
                        Sampling = false
                    });
            }

            bool isZPhaseGTErrLimit = true;
            int iteration = 0;
            bool isIterLimitExceeded = false;

            _debugABLSession = $"ABL_{DateTime.Now:d_mm_ss}";
            while (_mre.WaitOne(100) && (!isIterLimitExceeded) && isZPhaseGTErrLimit)
            {
                WriteToABLDebugger($"Iteration {iteration}");

                if (_mre.WaitOne(100) == false)
                    return;

                List<Vector3> results = new List<Vector3>();


                foreach (Vector3 point in points)
                {
                    if (_mre.WaitOne(100) == false)
                        return;

                    Logger.WriteDebug($"Moving to Z:{point.Z}");
                    Z0.MoveAbsolute(position: point.Z, speed: SyncBedParameters.RoutineZSpeed);
                    while (Z0.IsInMotion)
                    {
                        if (_mre.WaitOne(100) == false)
                            return;
                    }
                    if (_mre.WaitOne(100) == false)
                        return;

                    Thread.Sleep(100); // Extra sleep for safety

                    Logger.WriteDebug($"Moving to X:{point.X}, Y{point.Y}");
                    CurrentToolHead.X.MoveAbsolute(position: point.X, speed: SyncBedParameters.RoutineXYSpeed);
                    CurrentToolHead.Y.MoveAbsolute(position: point.Y, speed: SyncBedParameters.RoutineXYSpeed);
                    while (CurrentToolHead.X.IsInMotion || CurrentToolHead.Y.IsInMotion)
                    {
                        if (_mre.WaitOne(100) == false)
                            return;
                    }
                    if (_mre.WaitOne(100) == false)
                        return;

                    WaitForMeasurement.Reset();
                    CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartPrepare, new BaseArgs(),
                                                  new TaskEvent<IntDoubleArgs>(this, AppEvents.MeasurePartHeight, new IntDoubleArgs() { I = 0, D = Z0.Position })));
                    if (!WaitForMeasurement.WaitOne(10000))             // Use Timeout, critical error will toggle IsAborted, which will trigger this AutoResetEvent 
                    {
                        var Args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, "Measure part height did not complete on time");
                        CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
                        return;
                    }

                    // Add the Touch sensor XY offsets here so the calculation knows where the actual point was taken. 

                    WriteToABLDebugger($"Raw Point [{ABLIndex}] = {point.X}, {point.Y}, {PartHeight}");

                    results.Add(new Vector3(point.X + (float)PartHeightSensorXOffset, point.Y + (float)PartHeightSensorYOffset, (float)PartHeight));

                    WriteToABLDebugger($"Compensated Points = {results.Last().X}, {results.Last().Y}, {results.Last().Z }");

                    ABLLastSample = PartHeight;
                    ABLPoints.Values[ABLIndex].Measure = PartHeight;
                    ABLPoints.Values[ABLIndex].Sample = true;

                    ABLIndex = (ABLIndex + 1) % ABLPoints.Values.Count;
                }


                Thread.Sleep(100); // Extra sleep for safety

                // Z1.MoveAbsolute(MachineParameters.BedLevelingZSafeDistance, MachineParameters.BedLevelingZSpeed); - Alexi
                Z0.MoveAbsolute(points[0].Z, SyncBedParameters.RoutineZSpeed); // Delete the 50 thats just for safety and debugging. 
                while (Z0.IsInMotion)
                {
                    if (_mre.WaitOne(100) == false)
                        return;
                }
                if (_mre.WaitOne(100) == false)
                    return;

                Logger.WriteDebug("RESULTS = ");

                BedLeveler bedLeveler = new BedLeveler();

                // Read in Z screw coordinates, used for Z offset calculation.
                List<Vector3> screwCrdnts = new List<Vector3>();
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z1ScrewCrdnts[0], SyncBedParameters.Z1ScrewCrdnts[1], SyncBedParameters.Z1ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z2ScrewCrdnts[0], SyncBedParameters.Z2ScrewCrdnts[1], SyncBedParameters.Z2ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z3ScrewCrdnts[0], SyncBedParameters.Z3ScrewCrdnts[1], SyncBedParameters.Z3ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.T0inScrewCrdnts[0] + (float)PartHeightSensorXOffset, 
                                            SyncBedParameters.T0inScrewCrdnts[1] + (float)PartHeightSensorYOffset, 
                                            SyncBedParameters.T0inScrewCrdnts[2]
                                            ));

                // Perform Z offset calculation and store results in array.
                double[] z_offsets = bedLeveler.NPointBedLevel(results, screwCrdnts);

                WriteToABLDebugger($"Calculated Compensations = {z_offsets[0]}, {z_offsets[1]}, {z_offsets[2]}");

                // Check that something did not go wrong and the offsets are within a reasonable threshold.
                if (Math.Abs(z_offsets[0]) > BedSettings.MaxOffsetCompensationLimit ||
                    Math.Abs(z_offsets[1]) > SyncBedParameters.MaxPhaseLimit ||
                    Math.Abs(z_offsets[2]) > SyncBedParameters.MaxPhaseLimit)
                {
                    AbortCalibrationRoutine();
                    string message = $"ABL Error: Offsets exceed limits: Z1:{z_offsets[0]:00.00}, Z2:{z_offsets[1]:00.00}, Z3:{z_offsets[2]:00.00}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.ABL_ITERATIONS, ModelNames.BedLevel, message));
                    return;
                }

                // Check if any of the calculated phase (or Z1) change is greater than error limit, if less, ABL has perfomed succesfully and will exit out.
                isZPhaseGTErrLimit = Math.Abs(z_offsets[0]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[1]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[2]) > SyncBedParameters.BedLevelingErrorLimit;

                //Helper function for reporting
                double cntsToMM(int x) => Z2.ConvertToUserUnits(x);

                Logger.WriteDebug($"VALUES BEFORE COMPENSATION:");
                this.ReportZOffsets();

                WriteToABLDebugger($"Original Values = {Z0.Position}," +
                    $" {cntsToMM(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z2))}," +
                    $" {cntsToMM(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z3))}");

                ApplyZOffsets(z_offsets);


                Logger.WriteDebug($"VALUES AFTER COMPENSATION:");
                this.ReportZOffsets();
                Logger.WriteDebug($"Z Home Changed to : {Z0.HomePosition}");

                WriteToABLDebugger($"Compensated Values = {Z0.Position}," +
                    $" {cntsToMM(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z2))}," +
                    $" {cntsToMM(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z3))}");

                // Reset position limits after successful ABl.
                SetDefaultLimits();

                ABLIterations.Values.Add(new Iteration()
                {
                    Num = iteration,
                    Points = results.Select(v => (double)v.Z).ToList()
                });

                iteration += 1;
                // If iteration limit is exceeded, log and exit.
                isIterLimitExceeded = iteration > SyncBedParameters.MaxBedLevelingIterations;
                if (isIterLimitExceeded)
                {
                    string message = "Auto Bed Leveling Iteration Limit Exceeded. If issue persists, contact Essentium";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.ABL_ITERATIONS, ModelNames.BedLevel, message));
                }
            }

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Write out Bed Level results to json object
            List<double[]> blResults = new List<double[]>();
            foreach (GoToPoint gtp in ABLPoints.Values)
            {
                double[] tempPnt = { gtp.X, gtp.Y, gtp.Measure };
                blResults.Add(tempPnt);
            }
            BedLevelPoints.Points = blResults;
            // serialize JSON directly to a file
            BedLevelPoints.Save();

            // Reset position limits after successful ABl.
            SetDefaultLimits();

            ABLPoints.Edited = false;
            ABLIterations.Edited = false;
            IsABLActive = false;
        }

        string _debugABLSession = "";

        private void WriteToABLDebugger(string text)
        {
# if DEBUG
            Directory.CreateDirectory($@"C:\Essentium\LoggingData\ABLDebug");
            var logPath = $@"C:\Essentium\LoggingData\ABLDebug\{_debugABLSession}.txt";

            using (StreamWriter outputFile = new StreamWriter(logPath, true))
            {
                outputFile.WriteLine(text);

            }

#endif
        }

        private void ReportZOffsets()
        {
            Logger.WriteDebug($"Z1 Position: {Z0.Position }");
            Logger.WriteDebug($"Z2 Offset: {Z2.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z2))}");
            Logger.WriteDebug($"Z3 Offset: {Z3.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z3))}");
        }

        /// <summary>
        /// Used for applying Z offsets to all 3 z motors.
        /// </summary>
        /// <param name="z_offsets"></param>
        public bool ApplyZOffsets(double[] z_offsets)
        {
            double currentZ2offset = Z2.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z2));
            double currentZ3offset = Z3.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.OFFSET_Z3));

            double newZ1Offset = Z0.Position + z_offsets[0];
            double newZ2Offset = currentZ2offset + z_offsets[1];
            double newZ3Offset = currentZ3offset + z_offsets[2];

            if (newZ2Offset > SyncBedParameters.MaxPhaseLimit || newZ3Offset > SyncBedParameters.MaxPhaseLimit)
                return false;

            //Update Bed and Sync Bed Parameters to variables 
            Z0.HomePosition += Math.Round(z_offsets[0], 3);
            SyncBedParameters.PhaseZ2 += Math.Round(z_offsets[1], 3);
            SyncBedParameters.PhaseZ3 += Math.Round(z_offsets[2], 3);
            Z0.MaxPositionLimit = Math.Round(Z0.HomePosition + BedSettings.MaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.


            SyncBedParameters.Save();

            // Update config variables and save them. 
            UpdateZSettings();

            // Update limits
            SetDefaultLimits();

            SyncAxes_Disable(); // without this I get an ECam Master Changed too much. Why? We dont need this on the 280. 

            Z0.Disable();
            Thread.Sleep(5);
            Z0.SetPosition(newZ1Offset);
            Thread.Sleep(5);
            Z0.Enable();

            SyncAxes_Reset();  // without this I get an ECam Master Changed too much. Why? We dont need this on the 280. 

            SyncAxes_SetOffsets(newZ2Offset, newZ3Offset);

            return true;
        }

        public void UpdateZSettings()
        {
            Z1 z0Settings = Z1.Load($"{_axisFilePath}{FileNames.Z}");
            z0Settings.HomePosition = Z0.HomePosition;
            z0Settings.MaxPositionLimit = Z0.MaxPositionLimit;
            z0Settings.Save();
        }

        public override bool DownloadConfigurations()
        {
            try
            {
                Logger.WriteDebug("Downloading Parameters..");

                IsChecking = true;
                MainAxes.ForEach(a => a.Disable());
                MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
                Extruders.ForEach(a => a.DownloadParameters(a.InitialConfiguration)); Extruders.ForEach(a => a.Jerk = JerkType.No_Jerk); // Need this line because E axis can not operate with Jerk.
                Extruders.ForEach(a => a.MaxPositionLimit = a.ConvertToUserUnits(Int32.MaxValue - 1)); // Set Extruders to max pos limits, the number 1 is to avoid rounding issues
                Extruders.ForEach(a => a.MinPositionLimit = a.ConvertToUserUnits(Int32.MinValue + 1)); // Set Extruders to min pos limits, the number 1 is to avoid rounding issues


                DisableEvents |= HseEvents.SYNC_AXES_ERROR;
                SyncAxes_Abort();
                
                //Wait For SyncAxes Desync
                if (SyncAxes_WaitDeSync())
                {
                    return false;
                }

                SynchronizedAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));

                SyncAxes_Disable();

                SetDefaultLimits();

                // Close all relays
                Logger.WriteDebug("Recovering Standby Machine Status...");
                Recover();

                return true;
            }
            finally
            {
                IsChecking = false;
            }
        }

        public override bool EnableHighVoltage()
        {
            try
            {
                IsChecking = true;

                return true;
            }
            finally
            {
                IsChecking = false;
            }
        }

        public override bool CommutateMainAxes()
        {
            try
            {
                IsChecking = true;

                return true;
            }
            finally
            {
                IsChecking = false;
            }
        }

        public void EnableErrorMaps(bool enable)
        {
            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (enable && axis.ErrorMap.storedMapType != MapType.NoMapping)
                {
                    axis.ErrorMap.Enable();
                }
                else
                {
                    axis.ErrorMap.Disable();
                }
            }
        }
        public override bool HomeAll()
        {
            int i = 0;

            // Disable error maps on because home routine on agito controller does a set position in home sequence.
            EnableErrorMaps(false);

            // Let error maps settle
            Thread.Sleep(500);

            if (!IsSynchronized)
            {
                string message = $"Homing: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return false;
            }

            _mre.Set();

            bool syncedHomeFlag = false;
            if (!SyncBedParameters.SkipSyncedHome)
            {

                Z0.SetPositionLimits(0, 10000);
                if (_mre.WaitOne(100) == false)
                {
                    Logger.WriteError("Error in Homing: Set Z Pos Limits");
                    return false;
                }

                //Synced motion down to first home flag.

                bool z1HomeFlagStatus = Z0.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    syncedHomeFlag = true;
                else
                    Z0.JogVelocity(Directions.POSITIVE, UserSettings.ZSpeed);

                while (Z0.IsInMotion)
                {
                    if (_mre.WaitOne(1) == false)
                    {
                        Logger.WriteError("Error in Homing: Z Jogging");
                        return false;
                    }

                    z1HomeFlagStatus = Z0.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);

                    if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    {
                        Logger.WriteDebug("Hit flag, Stopped");
                        syncedHomeFlag = true;
                        Z0.Stop();
                        while (Z0.IsInMotion)
                        {
                            i = (i + 1) % 20;
                            if (i == 0)
                            {
                                Logger.WriteDebug("Waiting for Z to stop");
                            }

                            if (_mre.WaitOne(100) == false)
                            {
                                Logger.WriteError("Error in Homing: Z Stop");
                                return false;
                            }
                        }
                        if (_mre.WaitOne(100) == false)
                        {
                            return false;
                        }
                    }
                }

                if (_mre.WaitOne(100) == false)
                {
                    return false;
                }
            }

            // Skip de-synced homing if synced homing was never succesful and we ran synced homing.
            if (syncedHomeFlag == false && !SyncBedParameters.SkipSyncedHome)
            {
                string message = "Error on Synced Homing. Home did not complete Homing.";
                Logger.WriteError(message);
                return false;
            }

            Logger.WriteDebug("Starting De-synced homing sequence.");
            // De-Synced homing routine.
            DisableEvents |= HseEvents.SYNC_AXES_ERROR;
            SyncAxes_Disable();

            // Set Jerk to 0 as a workaround for Agito Bug on Homing Buffer
            SynchronizedAxes.ForEach(a => a.Jerk = JerkType.No_Jerk);
            MainAxes.ForEach(a => a.Jerk = JerkType.No_Jerk);
            SyncAxes_Home();
            Z0.Home();

            // If we skip the synced home, wait so that the Z axis can move down before starting to home other axes.
            if (SyncBedParameters.SkipSyncedHome)
                Thread.Sleep(BedSettings.HomeWait);

            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (axis == Z0)
                {
                    continue;
                }
                axis.Home();
            }

            while (ToolHeads[0].IsInMotion || Z2.IsInMotion || Z3.IsInMotion)
            {
                i = (i + 1) % 20;
                if (i == 0)
                {
                    Logger.WriteDebug("Waiting for axes to stop");
                }
                if (_mre.WaitOne(100) == false)
                {
                    DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;
                    Logger.WriteError("Error in Homing: XY Homing");
                    return false;
                }
            }

            if (_mre.WaitOne(100) == false)
            {
                DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;
                Logger.WriteError("Error in Homing: After XY Home");
                return false;
            }

            // Return jerk to original value due to a workaround for Agito Bug on Homing Buffer
            SynchronizedAxes.ForEach(a => a.Jerk = (JerkType)a.InitialConfiguration.MaxJerk);
            MainAxes.ForEach(a => a.Jerk = (JerkType)a.InitialConfiguration.MaxJerk);

            Thread.Sleep(10);

            // If home is not succesful, make sure to reset sync the Z axes to avoid tilt.
            SyncAxes_Reset();
            DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;

            // This sets the max limit to the home position + offset, no matter the max limit was before. 
            // - Protects against not being able to complete a home sequence if someone messed up the z max limit value. 
            
            ToolHeads[0].Z.SetPositionLimits(BedSettings.MinPositionOnNonPrint, Math.Round(ToolHeads[0].Z.HomePosition + BedSettings.MaxLimOffset, 0)); // Set Z max limit to ZHome + 5mm.
            
            // Update Bed Json parameters.
            //(BedSettings as BedSettings).Save();

            SetDefaultLimits();

            // Let axes settle
            Thread.Sleep(250);

            // If home is successful and we get to the end of the routine, return true.
            if (!IsHomeSuccessful)
            {
                string message = "Home All Sequence: One or more Axes have error during homing";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.HOME_ERROR, ModelNames.ToolHead0, message));
            }
            return IsHomeSuccessful;
        }
        public override void SetHomePositions()
        {
            //Set Limits
            ToolHeads[0].Z.SetPositionLimits(BedSettings.MinPositionOnNonPrint, Math.Ceiling(ToolHeads[0].Z.HomePosition + BedSettings.MaxLimOffset)); // Set Z max limit to ZHome + 5mm.
            
            SetDefaultLimits();

            foreach (AgitoDedToolhead th in ToolHeads)
            {
                th.X.Disable();
                th.Y.Disable();
                th.X.SetPosition(th.X.HomePosition);
                th.Y.SetPosition(th.Y.HomePosition);
                th.X.Enable();
                th.Y.Enable();
            }
            // Disable motors so SetPosition behaves well
            Z0.Disable();

            // Set home positions
            Z0.SetPosition(ToolHeads[0].Z.HomePosition);

            // Re-enable everything for sync
            Z0.Enable();
            SetSyncAxesPosition(ToolHeads[0].Z.HomePosition);

            SyncAxes_SetOffsets(SyncBedParameters.PhaseZ2, SyncBedParameters.PhaseZ3);
        }

        /// <summary>
        /// Sets Sync axes to <paramref name="position"/>, without moving, this will override phases 
        /// </summary>
        /// <param name="position"> mm </param>
        public void SetSyncAxesPosition(double position)
        {
            DisableEvents |= HseEvents.SYNC_AXES_ERROR;
            SyncAxes_Disable();

            // Disable motors so SetPosition behaves well
            Z2.Disable();
            Z3.Disable();

            var syncLimits = new double[]
            {
               //Z0.MinPositionLimit - SyncBedParameters.MaxPhaseLimit,
               //Z0.MaxPositionLimit + SyncBedParameters.MaxPhaseLimit
               -10000,10000
            };

            Z2.SetPositionLimits(syncLimits[0], syncLimits[1]);
            Z3.SetPositionLimits(syncLimits[0], syncLimits[1]);

            // Set  positions
            Z2.SetPosition(position);
            Z3.SetPosition(position);

            // Re-enable everything for sync
            Z2.Enable();
            Z3.Enable();

            SyncAxes_Reset();
            DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;
        }
        #region Synchronize Axes Methods



        public void SyncAxes_Enable()
        {
            Controller101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Disable()
        {
            Controller101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
            Logger.WriteDebug($"Disabling Sync Axes...");
            SyncAxes_WaitDeSync();
        }

        /// <summary>
        ///
        /// </summary>
        public void SyncAxes_Home()
        {
            Controller101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_HOME_Z}", ON_OFF.ON);
        }

        public override void Recover()
        {
            IsChecking = true;
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            SyncAxes_Reset();
            IsAborted = false;
            DisableEvents &= ~HseEvents.SYNC_AXES_ERROR;
            IsChecking = false;
        }
        /// <summary>
        /// Commands a reset to the Synchronized axes, after reset axis will be in sync mode.
        /// </summary>
        public void SyncAxes_Reset()
        {
            Logger.WriteDebug($"SyncAxes_Reset, Positions: {Z0.Position}, {Z2.Position}, {Z3.Position}, Aborted: {IsAborted}");
            if (IsAborted)
                return;

            Controller101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_RESET_Z}", ON_OFF.ON);
            //TODO: Remove while loop
            Logger.WriteDebug($"Resetting Sync Axes...");
            Task task = Task.Run(() =>
            {
                while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir) | Controller101.GetRegister<bool>($"{Registers.Controller101.AXES_RESET_Z}"))
                {
                    if (IsAborted)
                    {
                        AbortAll();
                        return;
                    }
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((SyncBedParameters.TimeOut_ResetAxis))))
                return;
            else
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, "Timeout: SyncAxes Reset"));
                return;
            }
        }

        /// <summary>
        /// Commands the offsets to the Synchronized Z Axis
        /// </summary>
        /// <param name="z2Offset"> In User Units (mm) </param>
        /// <param name="z3Offset"> In User Units (mm) </param>
        public void SyncAxes_SetOffsets(double z2Offset, double z3Offset)
        {
            //TODO: Replace for configuration files
            Controller101.SetRegister<int>(Registers.Controller101.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(z2Offset));
            Controller101.SetRegister<int>(Registers.Controller101.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(z3Offset));
            Logger.WriteDebug($"Applying Sync Axes Offsets...");
            while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir))
            {
                Thread.Sleep(500);
            }
         
            Logger.WriteDebug($"Done Applying Sync Axes");
        }

        public void SyncAxes_Abort()
        {
            if (Controller101.GetRegister<bool>(Registers.Controller101.AXES_HOME_Z))
                SynchronizedAxes.ForEach(a => a.Abort());
            Controller101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_ABORT_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Returns true if Timeout error
        /// </summary>
        internal bool SyncAxes_WaitDeSync()
        {
            Task task = Task.Run(() =>
            {
                while (IsSynchronized)
                {
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((SyncBedParameters.TimeOut_Desync))))
                return false;
            else
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, "Timeout: SyncAxes Wait_Desync"));
                return true;
            }
        }

        public override Dictionary<string, Version> GetVersions()
        {
            throw new NotImplementedException();
        }


        #endregion Synchronize Axes Methods

        public override bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length)
        {
            throw new NotImplementedException();
        }

        public override bool LoadToolhead(int toolheadId, double tempRef, double speed, double length)
        {
            throw new NotImplementedException();
        }

        public override bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef)
        {
            throw new NotImplementedException();
        }

        public override bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef)
        {
            throw new NotImplementedException();
        }

    }
}

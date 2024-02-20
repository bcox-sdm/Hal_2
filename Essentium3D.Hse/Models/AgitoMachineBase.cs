using Common.Events;
using Common.GatedEvents;
using CommonNet6.Interfaces;
using CommonNet6.Models.Monitoring;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// This is a generic machine based on agito control system
    /// </summary>
    public abstract class AgitoMachineBase : ProductBase, IMachine, IAgitoProduct, IDescribe
    {

        #region Members

        private HseEventArgs _latchNonCriticalError; //TODO: Check if still used
        private HseEventArgs _latchCriticalError;    //TODO: Check if still used

        protected List<Messenger> _messengers;

        //Error Snapshot Variables
        protected List<IStatusItem<int>> _agitoSnapshotItems = new List<IStatusItem<int>>();
        internal List<List<IStatusItem<int>>> _messengersSnapshotList = new List<List<IStatusItem<int>>>();
        internal List<string> _snapshotBulkMessage = new List<string>();
        #endregion

        #region Public
        public UserSettingsCommon UserSettings { get; set; }
        public InitEventProcessor MachineMaker;
        #endregion

        #region Protected

        /// <summary>
        /// Set key to all possible errors for this model
        /// Set value to the summation of all printer states that should lead to a critical error
        /// </summary>
        protected Dictionary<HseEvents, MainState> CriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY | MainState.MAINTENANCE | MainState.PAUSED) },
            {HseEvents.AXES_NON_CRITICAL_ERROR, MainState.UNKNOWN},
            {HseEvents.USER_PROGRAM_ERROR, PrinterStates.AllStates & ~(MainState.DISCONNECTED)},
            {HseEvents.COMMUNICATION, PrinterStates.AllStates & ~(MainState.PAUSED)},
            {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
            {HseEvents.SOFTWARE_ERROR, MainState.UNKNOWN },
            {HseEvents.TOUCHSENSOR_ERROR, MainState.UNKNOWN},
            {HseEvents.FILAMENT_RUNOUT, MainState.UNKNOWN},
            {HseEvents.THERMAL_RUNAWAY, PrinterStates.AllStates & ~(MainState.MAINTENANCE) },
            {HseEvents.FILAMENT_LOAD_TIMEOUT, MainState.UNKNOWN},
            {HseEvents.AXES_CALIBRATION_ERROR, MainState.UNKNOWN},
        };

        protected EventSettingsCommon _eventSettingsCommon;

        protected StatusSettings _statusSettings;

        protected AgitoMonitor _statusMonitor;
        protected AgitoMonitor _alarmsMonitor;
        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        protected List<Controller> Controllers { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        protected List<Axis> Controller101Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        protected Messenger Messenger101 { get; set; }

        /// <summary>
        /// Agito Controller #0
        /// </summary>
        protected Controller Controller101 { get; set; }

        /// <summary>
        /// Main Axes
        /// </summary>
        protected List<AgitoMainAxis> MainAxes { get; set; }
        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        protected void ValidateVersions()
        {
            for (int i = 0; i < ControllerAlarmList.Count; i++)
            {
                Logger.WriteInfo($"Checking Controller with IP: {ControllerAlarmList[i].ID} ");
                if (ControllerAlarmList[i].CheckFirmwareVersion() < 0)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.VERSION_ERROR,
                                                ControllerAlarmList[i].ModelName,
                                                $"Firmware needs to be upgraded to {MinFirmwareVersion}"));
                    Logger.WriteError("Firmware Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckFirmwareVersion() == 0)
                    {
                        Logger.WriteInfo("Firmware Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckFirmwareVersion() > 0)
                    {
                        Logger.WriteInfo("Firmware Version: Newer than expected");
                    }
                }
                if (ControllerAlarmList[i].CheckUserProgramVersion() < 0)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.VERSION_ERROR,
                                                ControllerAlarmList[i].ModelName,
                                                $"UP version needs to be upgraded to {MinUserProgramVersion}"));
                    Logger.WriteError("User Program Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckUserProgramVersion() == 0)
                    {
                        Logger.WriteInfo("User Program Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckUserProgramVersion() > 0)
                    {
                        Logger.WriteInfo("User Program Version: Newer than expected");
                    }
                }
            }
        }

        /// <summary>
        /// Essentium Firmware version is hardcoded on three registers, this function is in charge of the Extrusion synchronization
        /// </summary>
        /// <returns></returns>
        protected Version GetEssentiumFirmwareVersion()
        {
            var major = Messenger101.GetRegister<int>(RegistersHseCommon.MAJOR);
            var minor = Messenger101.GetRegister<int>(RegistersHseCommon.MINOR);
            var patch = Messenger101.GetRegister<int>(RegistersHseCommon.PATCH);
            return new Version(major, minor, patch);
        }

        protected void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        #endregion

        #region IMachine.Properties  
        public abstract HardwareCollection HardwareDevices { get; }
        public bool IsConnected
        {
            get
            {
                var connected = true;
                Controllers.ForEach(c => connected &= c.IsConnected);
                return connected;
            }
        }
        private bool _IsAborted;
        public bool IsAborted
        {
            get { return _IsAborted; }
            set
            {
                if (_IsAborted != value)
                {
                    _IsAborted = value;
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = value }));
                }
            }
        }
        public abstract bool IsMoving { get; }
        public abstract bool IsHoming { get; }
        public double XYDistance { get => UserSettings.XYDistance; set => UserSettings.XYDistance = value; }
        public double ZDistance { get => UserSettings.ZDistance; set => UserSettings.ZDistance = value; }
        public double EDistance { get => UserSettings.EDistance; set => UserSettings.EDistance = value; }
        public double XYSpeed { get => UserSettings.XYSpeed; set => UserSettings.XYSpeed = value; }
        public double ZSpeed { get => UserSettings.ZSpeed; set => UserSettings.ZSpeed = value; }
        public double ESpeed { get => UserSettings.ESpeed; set => UserSettings.ESpeed = value; }
        public bool IsChecking { get; protected set; }
        public abstract bool IsHomeSuccessful { get; }
        #endregion

        #region IMachine.MachineStatus
        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public virtual void StopStatusMonitor()
        {
            _statusMonitor?.Stop();
            _alarmsMonitor?.Stop();
        }

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public virtual void StartStatusMonitor()
        {
            _statusMonitor.Start();
            _alarmsMonitor.Start();
        }
        #endregion

        #region IMachine.EventHandler
        public string Location { get; set; }
        public string EventMessage { get; set; }
        public EventSettingsCommon EventSettings { get; set; }
        public static HseEvents DisableEvents { get; set; }
        public virtual void RaiseHseEvent(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
        }
        public virtual void ResetLatchedErrors()
        {
            IsAborted = false;
            _latchNonCriticalError = null;
            _latchCriticalError = null;
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch));
        }

        #endregion

        #region IMachine.Methods
        public virtual bool GetAxesFault()
        {
            return Controllers.Any(c => c.AxesList.Any(a => !a.NoFault));
        }

        public abstract string ReportVendorSpecificError();
        public abstract void GroupMoveRelative(MoveRelativeCommand distances);
        public abstract bool DownloadConfigurations();
        public abstract bool EnableHighVoltage();
        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public void CheckSystem()
        {
            IsChecking = true;
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.IsCommutated)
                {
                    axis.StartCommutation();
                    Thread.Sleep(1000);
                }
                if (!axis.IsCommutated)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)AxisErrorCodes.COMMUTATION_ERROR, ModelNameConversions.CNC(axis.CNCName), "Missing Commutation"));
                }
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                {
                    var errorCode = AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt);
                    var modelName = ModelNameConversions.CNC(axis.CNCName);
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)errorCode, ModelNameConversions.CNC(axis.CNCName), $"Axis Error{errorCode}"));
                }
            }
            IsChecking = false;
        }
        /// <summary>
        /// Connect to control system
        /// </summary>
        public virtual void Connect()
        {
            bool successful = true;
            for (int i = 0; i < Controllers.Count; i++)
            {
                successful = successful ? Controllers[i].Connect() : false;
                if (!successful)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION,
                                                Common.Events.ModelNameConversions.Controller(i),
                                                "Not possible to Connect, Check connection and configuration"));
                }
            }
            if (successful)
            {
                if (EventSettings.EnableVersionCheck)
                {
                    Logger.WriteInfo("\n***** Checking Versions ****");
                    ValidateVersions();
                }
                StartStatusMonitor();
            }
            else
            {
                Disconnect();
                throw new Exception("Not possible to Connect, Check connection and configuration");
            }
        }
        /// <summary>
        /// Disconnect machine
        /// </summary>
        public virtual void Disconnect()
        {
            StopStatusMonitor();
            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.Disconnect();
            }
        }

        public abstract bool HomeAll();
        public virtual void DisableAll()
        {
            Controllers.ForEach(c => c.AxesList.ForEach(a => a.Disable()));
        }
        /// <summary>
        /// Download Configurations, Enable High Voltage, then Commutates Axes
        /// </summary>
        public void PrepareMachine()
        {
            var downloaded = DownloadConfigurations();
            var enabled = EnableHighVoltage();

            if (enabled)
            {
                var commutated = CommutateMainAxes();
            }
        }

        public virtual void EnableAll()
        {
            Controllers.ForEach(c => c.AxesList.ForEach(a => a.Enable()));
        }
        /// <summary>
        /// Reset all axes
        /// </summary>
        public virtual void ResetAxes()
        {
            Controllers.ForEach(c => c.AxesList.ForEach(a =>
            {
                if(a.IsEnabled)
                    a.Reset();
             }));
        }
        
        public virtual void AbortAll()
        {
            Controllers.ForEach(c => c.AxesList.ForEach(a =>
            {
                a.Abort();
                a.Disable();
            }));
        }

        public virtual void StopAll()
        {
            MainAxes.ForEach(a => a.Stop());
        }

        public abstract void SetHomePositions();

        public abstract void MoveToPoint(double x, double y, double z, bool safeZFirst = false);
        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controllers.Any(c => c.AxesError);

        public abstract void Recover();


        /// <summary>
        /// Assuming Z is the vertical axis this allows to change the limits depending if is printing or on standby operation
        /// Printing allows to go closer while standby protects the tool from user 
        /// Calibrations routines should handle limits to allow probing
        /// </summary>
        /// <param name="inCnc"></param>
        public abstract void SetZLimits(bool inCnc = false);


        /// <summary>
        /// Returns control system error items
        /// </summary>
        /// <returns></returns>
        public virtual List<ReportItem> GetSnapshot()
        {
            // Send Bulk Message
            string[] statuses = new string[_snapshotBulkMessage.Count];
            Parallel.For(0, _messengers.Count, i =>
            {
                string response = _messengers[i].SendBulkMessage(_snapshotBulkMessage[i]);
                string[] results = response.Split('>');
                List<IStatusItem<int>> items = _messengersSnapshotList[i];
                for (int j = 0; j < results.Length; j++)
                {
                    items[j].Update(int.Parse(results[j]));
                }
            }
            );

            var allErrorItems = new List<ReportItem>();
            // Get Peripherals Errors
            foreach (var item in _agitoSnapshotItems)
            {
                allErrorItems.Add(new ReportItem()
                {
                    Name = item.Name is null ? (item as AgitoStatusItem<int>).Messenger.IpAddress.Split('.')[3] + "_" + (item as AgitoStatusItem<int>).Message : item.Name,
                    Value = item.Value
                });
            }


            return allErrorItems;
        }


        public void LogSnapshot(List<ReportItem> errorSnapshot)
        {
            try
            {
                var fileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm-ss")}_ErrorSignature";
                string errorLog = $"{Common.FilePathCommon.ESSENTIUM_FOLDER}{Common.FilePathCommon.LOG_DATA_FOLDER}{fileName}.json";
                File.WriteAllText(errorLog, JsonConvert.SerializeObject(errorSnapshot, Formatting.Indented));
                List<string> headers = new List<string>();
                List<int> values = new List<int>();
                foreach (var error in errorSnapshot)
                {
                    headers.Add($"{error.Name}");
                    values.Add(error.Value);
                }
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(String.Join(",", headers.ToArray()));
                sb.AppendLine(String.Join(",", values.ToArray()));
                string errorLogCsv = $"{Common.FilePathCommon.ESSENTIUM_FOLDER}{Common.FilePathCommon.LOG_DATA_FOLDER}{fileName}.csv";
                File.WriteAllText(errorLogCsv, sb.ToString());

            }
            catch (Exception ex)
            {
                Logger.WriteError($"Error On Error Signature Serialization:\n{ex}");
            }
        }

        #endregion

        #region AgitoProduct
        public abstract bool DataLoggerState { get; }
        /// <summary>
        /// AgitoParameters
        /// </summary>
        public AgitoSettings AgitoSettings { get; set; }
        public Version MinFirmwareVersion { get; set; }
        public Version MinUserProgramVersion { get; set; }
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public virtual string ReportExtruderRegisters(AgitoExtruder extruder)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"UserMode: {extruder.UserMode} | ");
            sb.Append($"IsInMotion: {extruder.IsInMotion} | ");
            sb.Append($"MotionMode: {extruder.MotionMode} | ");
            sb.Append($"Sync_Enabled: {Messenger101.GetRegister<int>(extruder.CncSynchronizationEnabled.ToString())} | ");
            sb.Append($"Ratio: {Messenger101.GetRegister<int>(extruder.CncRatio.ToString())} | ");
            sb.Append($"kValue: {Messenger101.GetRegister<int>(extruder.CncKValue.ToString())} | ");
            sb.Append($"Speed: {extruder.Velocity} |");
            return sb.ToString();
        }
        public virtual bool ResetControllerPrograms()
        {
            foreach (Controller cntr in Controllers)
            {
                cntr.UPManager.HaltAll();
                cntr.UPManager.ResetAll();
                cntr.UPManager.RunMainTask();
            }
            Task task = Task.Run(() =>
            {
                while (Controllers.Any(c => c.UPManager.ProgStat[1] == Essentium3D.Agito.Domain.ThreadState.Halted))
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds(EventSettings.TimeOut_ResetPrograms)))
            {
                return true;
            }
            else
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.USER_PROGRAM_ERROR, ModelNames.Controller0, "Reset Programs Timeout"));
                return false;
            }
        }
        public virtual void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            Controllers.ForEach(c => axes.AddRange(c.AxesList));
            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }
        public abstract bool CommutateMainAxes();
        public abstract bool CommutateMainAxes(ComtMode comtMode);

        #endregion

        #region AgitoProduct.DataLogger 
        public abstract void StartDataLogging();

        public virtual void StopDataLogging()
        {
            Controller101.DataLogger.StopUploadTimer();
        }

        public virtual void OpenLatestDataLog()
        {
            Process.Start(UserSettings.DefaultTextEditor, $"{Controller101.DataLogger.LogFilePath}{Controller101.DataLogger.LogFileName}");
        }

        #endregion


    }
}

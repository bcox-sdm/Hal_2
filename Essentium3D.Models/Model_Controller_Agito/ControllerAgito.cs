using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Model_Controller_Agito.Settings;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Agito.Core.Features;

namespace Model_Controller_Agito
{
    public enum ErrorCodes
    {
        PlaceHolder = 1000,
        MonitorNameNotFound = 1001,
    }

    public class ControllerAgito : ModelBase
    {
        public static Version MinFirmwareVersion = new Version("1.5.0.915");
        public static Version MinUserProgramVersion = new Version("1.6.9.0");

        private string ConfigFile;
        private ControllerAgitoSettings ModelSettings;
        private List<ControllerComplete> Controllers;

        public ControllerAgito(String Name, String ConfigFile) : base(Name)
        {
            this.ConfigFile = ConfigFile;
            ModelSettings = ControllerAgitoSettings.Load(ConfigFile).Save();

            CreateControllers();
            ModelSettings.Save(); // bdc
            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
        }

        public void CreateControllers()
        {
            Controllers = new List<ControllerComplete>();
            List<IController> IControllerList = new List<IController>();
            foreach (var thisControllerSettings in ModelSettings.controllerListSettings)
            {
                var ThisController = ControllerComplete.Create(thisControllerSettings);
                IControllerList.Add(ThisController);                // Add to list to send to other models
                Controllers.Add(ThisController);                    // Add to list with all properties for this model
            }

            CommonEvents.Processor.AddTask(new TaskEvent<ControllerInfoArgs>(this, CommonEvents.ControllerInfo, new ControllerInfoArgs(IControllerList)));
                                                                    // Send controller info to other models which need it
        }

        public void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        //public void CreateStatus()
        //{
        //    // Load Configuration 
        //    // Instiate
        //    ToolHeadStatusList = new List<IToolStatus>();

        //    // create a monitor
        //    _statusMonitor = new AgitoMonitor(_messengers, _statusSettings.StatusRefreshPeriod);
        //    _statusMonitor.OnCycleEnded -= StatusMonitor_OnCycleEnded;
        //    _statusMonitor.OnCycleEnded += StatusMonitor_OnCycleEnded;

        //    _alarmsMonitor = new AgitoMonitor(_messengers, _eventSettingsCommon.EventRefreshPeriod);
        //    _alarmsMonitor.OnCycleEnded -= CheckAlarms;
        //    _alarmsMonitor.OnCycleEnded += CheckAlarms;

        //    var controllerWareVersions = new Dictionary<ControllerWareVersions, Version>
        //    {
        //        {ControllerWareVersions.Firmware, MinFirmwareVersion },
        //        {ControllerWareVersions.UserProgram, MinUserProgramVersion }
        //    };

        //    // Controller Alarms
        //    for (int i = 0; i < Controllers.Count; i++)
        //    {
        //        var controllerAlarm = new AgitoControllerAlarms(Common.Events.ModelNameConversions.Controller(i), Controllers[i], controllerWareVersions);

        //        ControllerAlarmList.Add(controllerAlarm);

        //        _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
        //    }

        //    _statusMonitor.UpdateBulkMessage();
        //    _alarmsMonitor.UpdateBulkMessage();
        //}

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ConnectHandler(Sender, ThisEvent, Args);                // Now that the machine is set up, connect
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            bool successful = true;
            foreach (var controller in Controllers)
            {
                if (!controller.Connect())
                {
                    successful = false;
                    var msg = $"Not possible to connect {controller.Name}, Check connection and configuration";
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION,
                                                     ModelNames.Controller0, msg));
                }
                else if (controller.Settings.EnableVersionCheck)
                {
                    Logger.WriteInfo("\n***** Checking Versions ****");
                    ValidateVersions(controller);
                }
            }
            if (successful)
            {
                StartStatusMonitor();
            }
        }

        public int CheckFirmwareVersion(Controller controller)
        {
            var version = controller.GetMaskedAgitoVersion();
            Logger.WriteDebug($"Firmware version: {version}");
            return version.CompareTo(MinFirmwareVersion);
        }

        public int CheckUserProgramVersion(Controller controller)
        {
            var version = controller.UPManager.GetVersion();
            Logger.WriteDebug($"User Program version: {version}");
            return version.CompareTo(MinUserProgramVersion);
        }

        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        protected void ValidateVersions(ControllerComplete controller)
        {
            Logger.WriteInfo($"Checking Controller with IP: {controller.Settings.messengerSettings.IpAddress} ");

            var FirmwareVersionComparison = CheckFirmwareVersion(controller);
            if (FirmwareVersionComparison < 0)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                 ModelNames.Controller0,
                                                 $"{controller.Name} controller firmware needs to be upgraded to {MinFirmwareVersion}"));
                Logger.WriteError("Firmware Version: Older than expected or error parsing version");
            }
            else if (FirmwareVersionComparison == 0)
            {
                Logger.WriteInfo("Firmware Version: OK");
            }
            else if (FirmwareVersionComparison > 0)
            {
                Logger.WriteInfo("Firmware Version: Newer than expected");
            }

            var UPVersionComparison = CheckUserProgramVersion(controller);
            if (UPVersionComparison < 0)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                 ModelNames.Controller0,
                                                 $"{controller.Name} user program version needs to be upgraded to {MinUserProgramVersion}"));
                Logger.WriteError("User Program Version: Older than expected or error parsing version");
            }
            else if (UPVersionComparison == 0)
            {
                Logger.WriteInfo("User Program Version: OK");
            }
            else if (UPVersionComparison > 0)
            {
                Logger.WriteInfo("User Program Version: Newer than expected");
            }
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
            if (task.Wait(TimeSpan.FromMilliseconds(ModelSettings.TimeOut_ResetPrograms)))
            {
                return true;
            }
            else
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.USER_PROGRAM_ERROR, ModelNames.Controller0, "Reset Programs Timeout"));
                return false;
            }
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            StopStatusMonitor();
            StopDataLogging();

            Logger.WriteDebug($"{Describe()} Disconnect");
        }

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public void StartStatusMonitor()
        {
            foreach(var ThisController in Controllers)
                ThisController.StartMonitors();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopStatusMonitor()
        {
            foreach (var ThisController in Controllers)
                ThisController.StopMonitors();
        }

        public virtual void StartDataLogging()
        {

        }

        public virtual void StopDataLogging()
        {
            foreach(var controller in Controllers)
                controller.DataLogger.StopUploadTimer();
        }

        protected MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        #region IDescribe

        public string Describe(string Preface = "")
        {
            return GetType().ToString();
        }

        #endregion IDescribe

        protected override void Dispose(bool Disposing)
        {
            base.Dispose();
        }
    }
}

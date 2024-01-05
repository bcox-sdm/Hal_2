using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Model_Controller_Agito.Settings;
using Essentium3D.Internal.Domain.Enums;

namespace Model_Controller_Agito
{
    public class ControllerAgito : ModelBase
    {
        public static Version MinFirmwareVersion = new Version("1.5.0.915");
        public static Version MinUserProgramVersion = new Version("1.6.9.0");

        private string ConfigFile;
        private ControllerAgitoSettings ModelSettings;
        private List<ControllerComplete> Controllers;
        private List<MessengerComplete> Messengers;

        public ControllerAgito(String Name, String ConfigFile) : base(Name)
        {
            this.ConfigFile = ConfigFile;
            ModelSettings = ControllerAgitoSettings.Load(ConfigFile).Save();

            CreateControllers();
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
        }

        public void CreateControllers()
        {
            var ConfigFilePath = Path.GetDirectoryName(ConfigFile);
            Messengers = new List<MessengerComplete>();
            foreach (var controller in ModelSettings.controllerListSettings)
            {
                var ThisMessenger = MessengerComplete.Create(controller.Name, controller.messengerSettings);
                Messengers.Add(ThisMessenger);
                ThisMessenger.MessageErrorEvent -= Messenger101_MessageErrorEvent;
                ThisMessenger.MessageErrorEvent += Messenger101_MessageErrorEvent;

                var ThisController = ControllerComplete.Create(controller, ThisMessenger);
                Controllers.Add(ThisController);
            }
            //bdc Messenger is not a global, common structure common to all, so it can't go in Common (what if we used a non-agito controller?)
            //One way around this would be to make a copy of ControllerAgito for each machine.  This would also allow different
            // version numbers for each machine instead of the one version number above.  Another way would be to pass as MessengerInfoArgs as BaseArgs and unbox at the receiving end, 
            //CommonEvents.Processor.AddTask(new TaskEvent<MessengerArgs>(this, AppEvents.MessengerInfo, new MessengerInfoArgs(Messengers)));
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

        public int CheckFirmwareVersion(Controller controller) => controller.GetMaskedAgitoVersion().CompareTo(MinFirmwareVersion);

        public int CheckUserProgramVersion(Controller controller) => controller.UPManager.GetVersion().CompareTo(MinUserProgramVersion);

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
            //_statusMonitor.Start();
            //_alarmsMonitor.Start();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopStatusMonitor()
        {
            //_statusMonitor.Stop();
            //_alarmsMonitor.Stop();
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

        public void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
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

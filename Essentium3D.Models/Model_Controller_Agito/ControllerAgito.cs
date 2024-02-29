using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Device_Controller_Agito.Events;
using Model_Controller_Agito.Settings;
using Essentium3D.Internal.Domain.Enums;

namespace Model_Controller_Agito
{
    public enum ErrorCodes
    {
        PlaceHolder = 1000,
        MonitorNameNotFound = 1001,
        PrintLoopException = 1002,
        ImproperPrintInfo = 1003,
        UserProgramError = 1004,
        ControllerFirmwareVersion = 1005,
        UserProgramVersion = 1006,
        EssentiumFirmwareVersion = 1007,
        UserProgramsNotRunning = 1008,
        ResetUserProgramTimeout = 1009,
        SegmentDownloadError = 1010,
    }

    public class ControllerAgito : ModelBase
    {
        private string ConfigFile;
        private ControllerAgitoSettings ModelSettings;
        private List<ControllerComplete> Controllers;

        public ControllerAgito(String Name, String ConfigFile) : base(Name)
        {
            this.ConfigFile = ConfigFile;
            ModelSettings = ControllerAgitoSettings.Load(ConfigFile).Save();

            CreateControllers();
            ModelSettings.Save(); // bdc
            GatedEventBase.Subscribe(CommonEvents.FileBeingPrinted, FileToPrintHandler);
            GatedEventBase.Subscribe(CommonEvents.DataLoggingHeaderText, DataLoggingHeaderTextHandler);
            GatedEventBase.Subscribe(CommonEvents.EnableDataLogging, EnableDataLoggingHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
        }

        public void CreateControllers()
        {
            Controllers = new List<ControllerComplete>();
            var MessengerInfoList = new List<Messenger>();
            foreach (var thisControllerSettings in ModelSettings.controllerListSettings)
            {
                var ThisController = ControllerComplete.Create(thisControllerSettings);
                Controllers.Add(ThisController);                    // Add to list with all properties for this model
                MessengerInfoList.Add(ThisController.Messenger);
            }

            CommonEvents.Processor.AddTask(new TaskEvent<MessengerInfoArgs>(this, AgitoEvents.MessengerInfo, new MessengerInfoArgs(Controllers[0].Name, MessengerInfoList, Controllers[0].Settings.CncSettings)));
                                                                    // Send Messenger info to other models which need it
        }

        private string FileName = "";
        private void FileToPrintHandler(IDescribe Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            FileName = Args.S;
        }

        private void DataLoggingHeaderTextHandler(IDescribe Sender, GatedEventBase ThisEvent, IntStringArgs Args)
        {
            if (Args.i >= 0 && Args.i < Controllers.Count)
                Controllers[Args.i].DataLoggingHeaderText = Args.s;
        }

        private bool DataIsLogging = false;
        private void EnableDataLoggingHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (DataIsLogging)
            {
                StopDataLogging();
            }
            if (Args.B)
            {
                foreach (var controller in Controllers)
                    controller.StartDataLogging(FileName);
            }
            DataIsLogging = Args.B;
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

        public virtual void StopDataLogging()
        {
            foreach(var controller in Controllers)
                if (controller.IsConnected)
                    controller.DataLogger.StopUploadTimer();
        }

        private bool IsPaused = false;
        public void IsPausedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            foreach (var ThisController in Controllers)             // Always set in case controller is paused at startup
            {
                ThisController.IsPaused = Args.B;
            }
            if (Args.B != IsPaused)
            {
                IsPaused = Args.B;
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsPaused, Args));
            }
        }

        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B)
            {
                foreach (var ThisController in Controllers)
                {
                    ThisController.Abort();
                }
                Logger.WriteInfo("Aborted");
            }
        }

        protected MainState PrinterState = MainState.INITIALIZING;
        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        protected override void Dispose(bool Disposing)
        {
            base.Dispose();
        }
    }
}

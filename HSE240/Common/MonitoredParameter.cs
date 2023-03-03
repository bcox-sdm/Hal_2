using System;
using System.Threading;

using Common.Events;
using Common.GatedEvents;

namespace Common
{
    public enum eControlState { On, Off, Window }

    [Flags]
    public enum eAlarmLevel
    {
        None = 0,
        Warning = 1,                        // Can return to normal without issue
        Shutdown = 2,                       // Generates a fault that will abort build
        NotTestedYet = 4,                   // Initialize to this value, First report will be current value
    }

    public class MonitoredParameter : IDisposable
    {
        private enum ErrorCodes
        {
            PlaceHolder = 18000,
            ParamWarning = 18001,
            ParamShutdown = 18002,
            CurrentValue = 18003,
            Threshold = 18004,
        }

        IDescribe Parent;
        public GatedEventWithArgs<MonitoredParamArgs> AlarmEvent;
        public GatedEventWithArgs<DoubleArgs> InputEvent;
        public string MonitorName;
        private bool LowerIsBetter;                     // True if param should stay below warning/shutdown levels, false if param should stay above levels
        private eAlarmLevel AlarmLevel;                 // Current AlarmLevel
        private bool ReceivedFirstValue;

        private Timer ShutdownTimer = null;

        public bool Preparing { get; set; }             // Shutdown errors will not be generated as long as Preparing is true

        public double HighLimit { get; set; }
        public double LowLimit { get; set; }
        public double Warning { get; set; }
        public double Shutdown { get; set; }
        public int ShutdownTime { get; set; }

        protected readonly log4net.ILog log;

        private double _CurrentValue;
        public double CurrentValue
        {
            get
            {
                lock (this)
                {
                    return _CurrentValue;
                }
            }
           set
            {
                lock(this)
                {
                    _CurrentValue = value;
                }
            }
        }

        public eControlState NeedControl
        {
            get
            {
                double value = CurrentValue;
                if (LowerIsBetter)
                {
                    if (value > HighLimit)
                        return eControlState.On;
                    else if (value < LowLimit)
                        return eControlState.Off;
                }
                else
                {
                    if (value < LowLimit)
                        return eControlState.On;
                    else if (value > HighLimit)
                        return eControlState.Off;
                }
                return eControlState.Window;
            }
        }

        /// <summary>
        /// MonitoredParameter Constructor
        /// </summary>
        /// <param name="Parent">Module to cite for issue reporting</param>
        /// <param name="AlarmChangeHandler">Handler for alarm state changes</param>
        /// <param name="InputEvent">Event to monitor that produces values.  Note that if this event is not an IOPointEvent, you must make sure that the event is generated at least once after this constructor is called</param>
        /// <param name="HighLimit">High limit for control band if controlled, otherwise ignored</param>
        /// <param name="LowLimit">Low limit for control band if controlled, otherwise ignored</param>
        /// <param name="Warning">Value for warning.  Message generated, no other action</param>
        /// <param name="Shutdown">Value for shutdown.  If value exceeds this value (depending on LowerIsBetter param) for ShutdownTime, Machine will fault</param>
        /// <param name="ShutdownTime">Time period after value exceeds Shutdown before machine will fault. -1 if machine should never fault</param>
        /// <param name="LowerIsBetter">true if parameter should be below warning, shutdown levels, false if above</param>
        public MonitoredParameter(IDescribe Parent, GatedEventWithArgs<MonitoredParamArgs> AlarmEvent, GatedEventWithArgs<DoubleArgs> InputEvent, 
                                  double HighLimit, double LowLimit, double Warning, double Shutdown, int ShutdownTime = 0, bool LowerIsBetter = true)
        {
            this.Parent = Parent;
            this.InputEvent = InputEvent;
            this.HighLimit = HighLimit;
            this.LowLimit = LowLimit;
            this.Warning = Warning;
            this.ShutdownTime = ShutdownTime;
            this.Shutdown = Shutdown;
            this.LowerIsBetter = LowerIsBetter;
            AlarmLevel = eAlarmLevel.NotTestedYet;
            Preparing = true;
            ReceivedFirstValue = false;

            this.AlarmEvent = AlarmEvent;
            InputEvent.Event += ProcessMonitor;

            MonitorName = InputEvent.Name + " " + (LowerIsBetter ? "High" : "Low");
            log = log4net.LogManager.GetLogger(MonitorName);

            if (InputEvent is IOPointEventWithArgs<DoubleArgs>)
            {
                IOPointEventWithArgs<DoubleArgs> IOPointEvent = InputEvent as IOPointEventWithArgs<DoubleArgs>;
                CommonEvents.Processor.AddTask(new TaskEvent(Parent, CommonEvents.RequestValue, new IOEventArgs(IOPointEvent)));
            }
        }

        public void ProcessMonitor(object sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            TaskEvent EraseMsgTask = null;                          // Assume we don't have to erase an old task
            ReceivedFirstValue = true;
            CurrentValue = Args.d;
            eAlarmLevel NewAlarmLevel = GetAlarmLevel();
            if (NewAlarmLevel == eAlarmLevel.None)                  // Normal case: skip param update since no error display if not alarmed
            {
                if (NewAlarmLevel == AlarmLevel)                    // but only skip if notified its normal already
                    return;
            }

            lock (this)
            {
                log.Debug("ProcessMonitor "+ThisEvent.Name+": Value: "+CurrentValue+", NewAlarm=" + NewAlarmLevel + ", Alarm=" + AlarmLevel+", Control="+NeedControl);
                ErrorEventArgs NewErrorArgs;
                switch (NewAlarmLevel)
                {
                    case eAlarmLevel.None:
                        if (ShutdownTimer != null)
                        {
                            ShutdownTimer.Dispose();
                            ShutdownTimer = null;
                        }
                        NewErrorArgs = new ErrorEventArgs(MachineStates.Normal, "", MonitorName, 0, "");
                        break;
                    case eAlarmLevel.Warning:
                        if (ShutdownTimer != null)
                        {
                            ShutdownTimer.Dispose();
                            ShutdownTimer = null;
                        }
                        if (AlarmLevel == eAlarmLevel.Shutdown) // Must erase old message
                            EraseMsgTask = new TaskEvent(Parent, AlarmEvent, 
                                                            new MonitoredParamArgs(this, AlarmLevel, new ErrorEventArgs(MachineStates.Normal, "", MonitorName, 0, "")));
                        NewErrorArgs = new ErrorEventArgs(MachineStates.Warning, "", MonitorName, (uint) ErrorCodes.ParamWarning, 
                                                        Resource.ResourceManager.GetString(ErrorCodes.ParamWarning.ToString()) + MonitorName +
                                                        Resource.ResourceManager.GetString(ErrorCodes.CurrentValue.ToString()) + CurrentValue +
                                                        Resource.ResourceManager.GetString(ErrorCodes.Threshold.ToString()) + Warning);
                        break;
                    case eAlarmLevel.Shutdown:
                        if (AlarmLevel == eAlarmLevel.Warning) // Must erase old message
                            EraseMsgTask = new TaskEvent(Parent, AlarmEvent, 
                                                            new MonitoredParamArgs(this, AlarmLevel, new ErrorEventArgs(MachineStates.Normal, "", MonitorName, 0, "")));
                        NewErrorArgs = new ErrorEventArgs(MachineStates.Shutdown, "", MonitorName, (uint) ErrorCodes.ParamShutdown,
                                                        Resource.ResourceManager.GetString(ErrorCodes.ParamShutdown.ToString()) + MonitorName +
                                                        Resource.ResourceManager.GetString(ErrorCodes.CurrentValue.ToString()) + CurrentValue +
                                                        Resource.ResourceManager.GetString(ErrorCodes.Threshold.ToString()) + Shutdown);
                        if (Preparing || (ShutdownTime > 0))    // if Preparing, shutdown is not a fatal error, mark it as a warning
                        {                                    
                            NewErrorArgs.State = MachineStates.Warning;
                            if (!Preparing && (AlarmLevel != eAlarmLevel.Shutdown))
                            {                                   // Not preparing and a ShutdownTime applies and we aren't already , start timer for real shutdown if not already done
                                ShutdownTimer = new Timer(ShutdownTimerHandler, null, ShutdownTime, Timeout.Infinite);
                            }
                        }
                        break;
                    default:
                        throw new NotImplementedException();
                }

                if (AlarmLevel == NewAlarmLevel)                    // No change in alarm level, so no need to call alarm event, but update error display
                {
                    NewErrorArgs.Model = Parent.Describe();
                    CommonEvents.Processor.AddTask(new TaskEvent(Parent, CommonEvents.Error, NewErrorArgs));
                }
                else
                {
                    AlarmLevel = NewAlarmLevel;
                    TaskEvent NewMsgTask = new TaskEvent(Parent, AlarmEvent, new MonitoredParamArgs(this, AlarmLevel, NewErrorArgs));
                    if (EraseMsgTask != null)                       // Must guarantee that the erase message task will process first
                    {
                        EraseMsgTask.TaskToRunWhenDone = NewMsgTask;
                        NewMsgTask = EraseMsgTask;
                    }
                    CommonEvents.Processor.AddTask(NewMsgTask);
                }
            }
        }

        public eAlarmLevel GetAlarmLevel()
        {
            if (!ReceivedFirstValue)
                return eAlarmLevel.NotTestedYet;
            else
            {
                double Value = CurrentValue;
                if (LowerIsBetter)
                {
                    if (Value >= Warning)
                    {
                        if (Value >= Shutdown)
                            return eAlarmLevel.Shutdown;
                        else
                            return eAlarmLevel.Warning;
                    }
                    else
                        return eAlarmLevel.None;
                }
                else
                {
                    if (Value <= Warning)
                    {
                        if (Value <= Shutdown)
                            return eAlarmLevel.Shutdown;
                        else
                            return eAlarmLevel.Warning;
                    }
                    else
                        return eAlarmLevel.None;
                }
            }
        }

        private void ShutdownTimerHandler(object obj)
        {
            lock (this)
            {
                AlarmLevel = eAlarmLevel.Shutdown;
                ErrorEventArgs NewErrorArgs = new ErrorEventArgs(MachineStates.Shutdown, "", MonitorName, (uint) ErrorCodes.ParamShutdown,
                                                                 Resource.ResourceManager.GetString(ErrorCodes.ParamShutdown.ToString()) + MonitorName +
                                                                 Resource.ResourceManager.GetString(ErrorCodes.CurrentValue.ToString()) + CurrentValue +
                                                                 Resource.ResourceManager.GetString(ErrorCodes.Threshold.ToString()) + Shutdown);
                CommonEvents.Processor.AddTask(new TaskEvent(Parent, AlarmEvent, new MonitoredParamArgs(this, AlarmLevel, NewErrorArgs)));
            }
        }

        public void Dispose()
        {
            try
            {
                if (ShutdownTimer != null)
                    ShutdownTimer.Dispose();
                InputEvent.Event -= ProcessMonitor;
                ErrorEventArgs NewErrorArgs = new ErrorEventArgs(MachineStates.Normal, "", MonitorName, 0, "");
            }
            catch
            {
            }
        }
    }
}

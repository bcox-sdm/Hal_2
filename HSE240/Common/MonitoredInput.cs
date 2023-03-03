using System;
using System.Threading;

using Common.Events;
using Common.GatedEvents;

namespace Common
{
    public class MonitoredInput : IDisposable
    {
        IDescribe Parent;
        public GatedEventWithArgs<MonitoredInputArgs> AlarmEvent;
        public GatedEventWithArgs<BoolArgs> InputEvent;
        private eAlarmLevel AlarmLevel;                             // Current AlarmLevel
        private bool ReceivedFirstValue;
        private Timer ShutdownTimer = null;

        public bool Preparing { get; set; }                         // Shutdown errors will not be generated as long as Preparing is true
        private bool ErrorValue;
        private int ShutdownTime;

        protected readonly log4net.ILog log;

        private bool _CurrentValue;
        public bool CurrentValue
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

        /// <summary>
        /// MonitoredInput Constructor
        /// </summary>
        /// <param name="Parent">Module to cite for issue reporting</param>
        /// <param name="AlarmChangeHandler">Handler for alarm state changes</param>
        /// <param name="InputEvent">Event to monitor that produces values.  Note that if this event is not an IOPointEvent, you must make sure that the event is generated at least once after this constructor is called</param>
        /// <param name="ErrorValue">Value when input reports and error.</param>
        /// <param name="ShutdownTime">Time period after value exceeds Shutdown before machine will fault. -1 if machine should never fault</param>
        public MonitoredInput(IDescribe Parent, GatedEventWithArgs<MonitoredInputArgs> AlarmEvent, GatedEventWithArgs<BoolArgs> InputEvent, bool ErrorValue, int ShutdownTime = -1)
        {
            log = log4net.LogManager.GetLogger(InputEvent.Name);
            this.Parent = Parent;
            this.AlarmEvent = AlarmEvent;
            this.InputEvent = InputEvent;
            this.ErrorValue = ErrorValue;
            this.ShutdownTime = ShutdownTime;

            AlarmLevel = eAlarmLevel.NotTestedYet;
            Preparing = true;
            ReceivedFirstValue = false;

            InputEvent.Event += ProcessMonitor;

            if (InputEvent is IOPointEventWithArgs<BoolArgs>)
            {
                IOPointEventWithArgs<BoolArgs> IOPointEvent = InputEvent as IOPointEventWithArgs<BoolArgs>;
                CommonEvents.Processor.AddTask(new TaskEvent(Parent, CommonEvents.RequestValue, new IOEventArgs(IOPointEvent)));
            }
        }

        public void ProcessMonitor(object sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            lock (this)
            {
                ReceivedFirstValue = true;
                CurrentValue = Args.b;
                eAlarmLevel NewAlarmLevel = GetAlarmLevel();
                log.Debug("MonitoredInput " + ThisEvent.Name + ": Value: " + CurrentValue + ", NewAlarm=" + NewAlarmLevel + ", Alarm=" + AlarmLevel);
                if ((NewAlarmLevel != AlarmLevel) && (AlarmLevel != eAlarmLevel.Shutdown))
                {
                    AlarmLevel = NewAlarmLevel;
                    CommonEvents.Processor.AddTask(new TaskEvent(Parent, AlarmEvent, new MonitoredInputArgs(this, NewAlarmLevel)));
                }
            }
        }

        public eAlarmLevel GetAlarmLevel()
        {
            if (!ReceivedFirstValue)
                return eAlarmLevel.NotTestedYet;
            else
            {
                if (CurrentValue == ErrorValue)
                {
                    if ((Preparing && (ShutdownTime == -1)) || (ShutdownTime > 0))
                    {
                        if (!Preparing)
                        {
                            ShutdownTimer = new Timer(ShutdownTimeHandler, null, ShutdownTime, Timeout.Infinite);
                        }
                        return eAlarmLevel.Warning;
                    }
                    else
                        return eAlarmLevel.Shutdown;
                }
                else
                {
                    if (ShutdownTimer != null)
                        ShutdownTimer.Dispose();
                    return eAlarmLevel.None;
                }
            }
        }

        private void ShutdownTimeHandler(object obj)
        {
            lock (this)
            {
                AlarmLevel = eAlarmLevel.Shutdown;
                CommonEvents.Processor.AddTask(new TaskEvent(Parent, AlarmEvent, new MonitoredInputArgs(this, AlarmLevel)));
            }
        }

        public void Dispose()
        {
            try
            {
                if (ShutdownTimer != null)
                    ShutdownTimer.Dispose();
                InputEvent.Event -= ProcessMonitor;
            }
            catch
            {
            }
        }
    }
}

using System;

using Common.Events;
using Common.GatedEvents;

namespace Common
{
    public class ControlledParameter : IDisposable
    {
        IDescribe Parent;
        private MonitoredParameter InputParam;
        private MonitoredParameter SecondInputParam;
        private GatedEventWithArgs<DigitalOutArgs> Output;
        private eControlState ControlState;

        protected readonly log4net.ILog log;

        public ControlledParameter(IDescribe Parent, MonitoredParameter InputParam, GatedEventWithArgs<DigitalOutArgs> Output)
        {
            this.Parent = Parent;
            this.InputParam = InputParam;
            this.Output = Output;
            log = log4net.LogManager.GetLogger(InputParam.MonitorName);

            SecondInputParam = null;
            ControlState = eControlState.Window;
            InputParam.InputEvent.Event += InputParamChangedHandler;
        }

        public void SetSecondMonitoredParam(MonitoredParameter Param)
        {
            SecondInputParam = Param;
            SecondInputParam.InputEvent.Event += InputParamChangedHandler;
        }

        private void InputParamChangedHandler(object sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            lock (this)
            {
                eControlState NewControlState = InputParam.NeedControl;
                log.Debug("InputParamChangedHandler, state=" + ControlState + ", New=" + NewControlState);

                // For two inputs.  If either input signifies a control is required, this takes priority
                //  Otherwise, both inputs need to signify an off so that we don't have control chatter
                if ((SecondInputParam != null) && (NewControlState != eControlState.On))
                {                                                       // if output is not already on, check second input param (if one)
                    eControlState NewControlState2 = SecondInputParam.NeedControl;
                    if (NewControlState2 == eControlState.On)
                        NewControlState = eControlState.On;
                    else if ((NewControlState == eControlState.Off) && (NewControlState2 == eControlState.Off))
                        NewControlState = eControlState.Off;
                    else
                        NewControlState = eControlState.Window;
                }

                if (NewControlState != ControlState)
                {
                    if (Output != null)
                    {
                        if (NewControlState == eControlState.On)
                            CommonEvents.Processor.AddTask(new TaskEvent(Parent, Output, new DigitalOutArgs() { On = true }));
                        else if (NewControlState == eControlState.Off)
                            CommonEvents.Processor.AddTask(new TaskEvent(Parent, Output, new DigitalOutArgs() {  On = false}));
                    }
                    ControlState = NewControlState;
                }
                log.Debug(", Final=" + ControlState);
            }
        }

        public void Dispose()
        {
            try
            {
                InputParam.InputEvent.Event -= InputParamChangedHandler;

                if (SecondInputParam != null)
                {
                    SecondInputParam.InputEvent.Event -= InputParamChangedHandler;
                }

                Output = null;
            }
            catch { }
        }
    }
}

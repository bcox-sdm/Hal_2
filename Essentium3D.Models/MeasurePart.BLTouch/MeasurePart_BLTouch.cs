using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using MeasurePart.BLTouch.Settings;

namespace MeasurePart.BLTouch
{
    public enum ErrorCodes
    {
        PlaceHolder = 12000,
        ErrorMeasuringPart = 12001,
    }

    public class MeasurePart_BLTouch : ModelBase
    {
        private TouchSensor Sensor;

        private bool IsValidSample = false;
        private double LastSampledHeight = 0;

        public override bool Faulted { get { return false; } }

        private BLTouchSettings Settings;

        public bool Valid { get; private set; }
        public double PartHeight { get; private set; }

        public MeasurePart_BLTouch(BLTouchSettings settings) : base("BLTouch")
        {
            Settings = settings;

            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartPrepare, MeasurePartPrepareHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartReset, MeasurePartResetHandler);
            GatedEventBase.Subscribe(AppEvents.BLTouchDepressed, BLTouchDepressedHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartHeight, MeasurePartHeightHandler);
            GatedEventBase.Subscribe(AppEvents.TouchPartResult, TouchPartResultHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartDone, MeasurePartDoneHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorZOffset, PartHeightSensorZOffsetHandler);
        }

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            DisconnectHandler(Sender, ThisEvent, Args);

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.PartHeightSensorXOffset, new DoubleArgs() { D = Settings.PartHeightSensorXOffset },
                                           new TaskEvent(this, AppEvents.PartHeightSensorYOffset, new DoubleArgs() { D = Settings.PartHeightSensorYOffset },
                                           new TaskEvent(this, AppEvents.PartHeightSensorZOffset, new DoubleArgs() { D = Settings.PartHeightSensorZOffset }))));
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Sensor != null)
            {
                Sensor.Disconnect();
            }

            Sensor = new TouchSensor(HandleError, Settings);
            Sensor.Connect();
            Sensor.StowPin();
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Sensor != null)
            {
                Sensor.Disconnect();
            }
        }

        private bool IsAborted;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
            WaitForSample.Set();                                    // Reset in case waiting for sample
        }

        private void MeasurePartPrepareHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            var args = new MovementArgs(AxisID.Z, 10, 0, true); // Get some clearance, don't know if close or far from part
            CommonEvents.Processor.DoTask(new TaskEvent(this, CommonEvents.StartMove, args,
                                          new TaskEvent(this, CommonEvents.WaitForMove, args)));

            Sensor.DeployTouch();
        }

        private void MeasurePartResetHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Sensor.AlarmRelease();
        }

        private bool IsBLTouchExtended;
        private void BLTouchDepressedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsBLTouchExtended = !Args.B;
        }

        private AutoResetEvent WaitForSample = new AutoResetEvent(false);
        private void MeasurePartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            bool isBLTouchReady = IsBLTouchReady();

            if (!isBLTouchReady)
            {
                Logger.WriteError("BLTouch sensor not deploying");
            }
            else if (!IsAborted)
            {
                Logger.WriteDebug("Touching part surface fast");
                ZSearch(Settings.TouchFastSpeed);
                if (!IsAborted)
                {
                    var args = new MovementArgs(AxisID.Z, 2, 0, true); 
                                                                    // Move just off the sensor
                    CommonEvents.Processor.DoTask(new TaskEvent(this, CommonEvents.StartMove, args,
                                                  new TaskEvent(this, CommonEvents.WaitForMove, args)));
                                      
                    if (!IsAborted)
                    {
                        Logger.WriteDebug("Touching part surface slow");
                        ZSearch(Settings.TouchSlowSpeed);
                        Sensor.StowPin();
                        if (!IsAborted && IsValidSample)
                        {
                            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.PartHeight, new DoubleArgs() { D = LastSampledHeight + Settings.PartHeightSensorZOffset }));
                            return;                                 // **** Success Exit ****
                        }
                    }
                }
            }
            IsValidSample = false;
            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.HseEvent,
                                                         new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR,
                                                                          ModelNames.BlTouch, "Error Measuring Part Height")));
        }

        private void TouchPartResultHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            LastSampledHeight = Args.D;
            WaitForSample.Set();
        }

        private void MeasurePartDoneHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Sensor.StowPin();                                      // Stow pin before movement in case deployed
        }

        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.PartHeightSensorXOffset = Args.D;
            Settings.Save();
        }

        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.PartHeightSensorYOffset = Args.D;
            Settings.Save();
        }

        private void PartHeightSensorZOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.PartHeightSensorZOffset = Args.D;
            Settings.Save();
        }

        private bool IsBLTouchReady()
        {
            Sensor.AlarmRelease();
            Thread.Sleep(10);
            Sensor.DeployTouch();
            int trys = 5;
            while (!IsBLTouchExtended && trys-- > 0)
                Thread.Sleep(40);

            return IsBLTouchExtended;
        }

        private void ZSearch(double zSearchSpeed, int toolHead = -1)
        {
            WaitForSample.Reset();
            CommonEvents.Processor.DoTask(new TaskEvent(this, AppEvents.TouchPart, new DoubleArgs() { D = zSearchSpeed }));
            if (WaitForSample.WaitOne(5000))        // Max time for sample to be returned
            {
                IsValidSample = LastSampledHeight > double.MinValue;
            }
        }

        protected void HandleError(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.HseEvent, Args));
        }

        protected override void Dispose(bool Disposing)
        {
            Sensor.Disconnect();
        }
    }
}

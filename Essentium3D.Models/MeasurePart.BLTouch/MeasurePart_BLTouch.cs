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
        TouchSensorNotDeploying = 12001,
    }

    public class MeasurePart_BLTouch : ModelBase
    {
        private TouchSensor Sensor;

        private bool IsValidPartHeight = false;
        private double PartHeight = 0;

        private BLTouchSettings Settings;

        public MeasurePart_BLTouch(string Name, string ConfigFile) : base(Name)
        {
            Settings = BLTouchSettings.Load(ConfigFile);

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

            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorXOffset, new DoubleArgs() { D = Settings.PartHeightSensorXOffset },
                                           new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorYOffset, new DoubleArgs() { D = Settings.PartHeightSensorYOffset },
                                           new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorZOffset, new DoubleArgs() { D = Settings.PartHeightSensorZOffset }))));
            ConnectHandler(Sender, ThisEvent, Args);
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

        private bool AlreadyMoved = false;                          // User can deploy/retract sensor as many times as they want, but it should only move Z down once.
                                                                    //  If we don't restrict this, Z rachets down each time.
        private void MeasurePartPrepareHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (!AlreadyMoved)
            {
                AlreadyMoved = true;
                var args = new MovementArgs(AxisID.Z, 5);           // Get some clearance, don't know if close or far from part
                CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, args,
                                              new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, args)));
            }

            Sensor.AlarmRelease();
            Sensor.DeployTouch();
            Sensor.AlarmRelease();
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
        private void MeasurePartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            AlreadyMoved = false;                                   // Reset latch so it will move Z down to clear sensor if it is deployed again
            bool isBLTouchReady = IsBLTouchReady();

            if (!isBLTouchReady)
            {
                var msg = "BLTouch sensor not deploying";
                Logger.WriteError(msg);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.TouchSensorNotDeploying, ModelNames.BlTouch, msg));
            }
            else if (!IsAborted)
            {
                Logger.WriteDebug("Touching part surface fast");
                ZSearch(Args.I, Settings.TouchFastSpeed);
                if (!IsAborted)
                {
                    var args = new MovementArgs(AxisID.Z, 2);       // Move just off the sensor
                    CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, args,
                                                  new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, args)));

                    if (!IsAborted)
                    {
                        Logger.WriteDebug("Touching part surface slow");
                        isBLTouchReady = IsBLTouchReady();

                        if (!isBLTouchReady)
                        {
                            Logger.WriteError("BLTouch sensor not deploying");
                        }
                        ZSearch(Args.I, Settings.TouchSlowSpeed);
                        Sensor.StowPin();
                        Sensor.AlarmReleaseStowPin();
                        if (!IsAborted && IsValidPartHeight)
                        {
                            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeight, new DoubleArgs() { D = PartHeight + Settings.PartHeightSensorZOffset }));
                            return;                                 // **** Success Exit ****
                        }
                    }
                }
            }
            IsValidPartHeight = false;
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeight, new DoubleArgs() { D = 0 }));
                                                                    // Notify unsuccessful part height measurement
        }

        private void TouchPartResultHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeight = Args.D;
            WaitForSample.Set();
        }

        private void MeasurePartDoneHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Sensor.AlarmRelease();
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
            Sensor.DeployTouch();
            Thread.Sleep(10);
            Sensor.AlarmRelease();
            Thread.Sleep(10);
            int trys = 5;
            while (!IsBLTouchExtended && trys-- > 0)
            {
                Logger.WriteDebug($"IsBLTouchReady, trys: {trys}");
                Sensor.DeployTouch();
                Thread.Sleep(10);
                Sensor.AlarmRelease();
                Thread.Sleep(40);
            }

            return IsBLTouchExtended;
        }

        private void ZSearch(int maxMovement, double zSearchSpeed, int toolHead = -1)
        {
            WaitForSample.Reset();
            CommonEvents.Processor.DoTask(new TaskEvent<IntDoubleArgs>(this, AppEvents.TouchPart, new IntDoubleArgs() { I = maxMovement, D = zSearchSpeed }));
            if (WaitForSample.WaitOne(5000))        // Max time for sample to be returned
            {
                IsValidPartHeight = PartHeight > double.MinValue;
            }
        }

        protected void HandleError(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
        }

        protected override void Dispose(bool Disposing)
        {
            Sensor.Disconnect();
        }
    }
}

using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using MeasurePart.BaumerOm20.Settings;

namespace MeasurePart.BaumerOM20
{
    public enum ErrorCodes
    {
        PlaceHolder = 10000,
        BadSlaveAddress = 10001,
        BadMedianFilter = 10002,
        BadAverageFilter = 10003,
    }

    public class MeasurePart_Baumer : ModelBase
    {
        private BaumerOM20Sensor Sensor;

        private bool IsValidSample = false;
        private double LastSampledHeight = 0;

        public override bool Faulted { get { return false; } }

        private BaumerOM20Settings Settings;

        public bool Valid { get; private set; }
        public double PartHeight { get; private set; }

        public MeasurePart_Baumer(BaumerOM20Settings settings) : base("BaumerOM20")
        {
            Settings = settings;

            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartPrepare, MeasurePartPrepareHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartReset, MeasurePartResetHandler);
            GatedEventBase.Subscribe(AppEvents.MeasurePartHeight, MeasurePartHeightHandler);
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

            Sensor = new BaumerOM20Sensor(HandleError, Settings);
            Sensor.Connect();

            //Sensor.SetToFactoryDefaults();
            Sensor.TurnOnLaser();
            Logger.WriteInfo($"Connected {Sensor.GetVendorName()} {Sensor.GetProductName()}, firmware: {Sensor.GetFirmwareRevision()}, Hardware: {Sensor.GetHardwareRevision()}");
            Logger.WriteInfo($"Distance: {Sensor.GetDistance()}");
            Sensor.TurnOffLaser();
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
        }

        private void MeasurePartPrepareHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Sensor.TurnOnLaser();
        }

        private void MeasurePartResetHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
        }

        private void MeasurePartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Sensor.TurnOnLaser();
            Thread.Sleep(100);                                      // Allow laser to turn on
            LastSampledHeight = Sensor.GetDistance();
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.PartHeight, new DoubleArgs() { D = Args.D - LastSampledHeight + Settings.PartHeightSensorZOffset }));
        }

        private void MeasurePartDoneHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Sensor.TurnOffLaser();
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

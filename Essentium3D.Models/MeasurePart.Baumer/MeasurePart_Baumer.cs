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

        private double PartHeight = 0;

        private BaumerOM20Settings Settings;

        public MeasurePart_Baumer(string Name, string ConfigFile) : base(Name)
        {
            Settings = BaumerOM20Settings.Load(ConfigFile);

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
            if (!Sensor.IsLaserOn())
            {
                Sensor.TurnOnLaser();
                Thread.Sleep(400);                                      // Allow laser to turn on, allow to gantry to settle
            }
        }

        private void MeasurePartResetHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
        }

        private const int Points = 40;
        private const double R = 0.75;                              // radius of measurment circle
        private void MeasurePartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            var Measurements = new List<double>();
            var LastX = 0.0;
            var LastY = 0.0;
            var XArgs = new MovementArgs(AxisID.X, 0);              // Initialize arguments to use below
            var YArgs =  new MovementArgs(AxisID.Y, 0);
            for (int i = 0; i <= Points; i++)
            {
                if (!IsAborted)
                {
                    var tmp = Sensor.GetDistance();
                    Measurements.Add(Args.D - tmp + Settings.PartHeightSensorZOffset);
                    var NewAngle = 2 * 3.14159 / ((double)Points) * i;
                    var X = R * Math.Cos(NewAngle);                 // Relative movements from last point around the measurement circle
                    var Y = R * Math.Sin(NewAngle);
                    XArgs.Position = X - LastX;
                    YArgs.Position = Y - LastY;
                    LastX = X;
                    LastY = Y;
                    if (i == Points)                                // On last move, move back to center of circle (original point)
                    {
                        XArgs.Position -= R;
                    }
                    CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, XArgs,
                                                  new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, YArgs,
                                                  new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, XArgs,
                                                  new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, YArgs)))));
                }
            }
            PartHeight = Measurements.Max();
            string s = "";
            foreach(var d in Measurements)
            {
                s += $"{d:F3}, ";
            }
            Logger.WriteDebug($"PartHeight Distances. Max: {PartHeight}, Sequence: {s.Substring(0, s.Length - 2)}");
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeight, new DoubleArgs() { D = PartHeight }));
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
            CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
        }

        protected override void Dispose(bool Disposing)
        {
            Sensor.Disconnect();
        }
    }
}

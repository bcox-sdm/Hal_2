using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.XirisCameraLaserControl
{
    /// <summary>
    /// LaserControl
    /// 
    /// Use information from recognized Blob to control laser through the Agito Controller registers
    /// 
    /// </summary>
    public class LaserControl : ModelBase, IDescribe
    {
        private DoubleMethod AdjustLaserPower;

        private string MessengerSettings;

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        protected Messenger Messenger101;

        /// <summary>
        /// In percentage * 10, default = 1000, max = 2000, min = 10.  No effect at 1000
        /// </summary>
        public uint MeltPoolCorrectionFactor
        {
            get => (Messenger101 != null && Messenger101.IsConnected) ? Messenger101.GetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR) : 0;
            set
            {
                var factor = Math.Min(2000, value);
                factor = Math.Max(10, factor);
                if (Messenger101 != null && Messenger101.IsConnected)
                    Messenger101.SetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR, factor);
            }
        }

        public LaserControl(string MessengerSettings) : base("LaserControl")
        {
            this.MessengerSettings = MessengerSettings;
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(AppEvents.DesiredDiameter, DesiredDiameterHandler);
            GatedEventBase.Subscribe(AppEvents.CorrectionFactor, CorrectionFactorHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFoundLeft, BlobFoundHandler);
            GatedEventBase.Subscribe(AppEvents.RecordVideo, RecordVideoHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);

            CommonEvents.Processor.AddTask(new TaskEvent<DoubleMethodArgs>(this, AppEvents.LaserPowerControlMethod, new DoubleMethodArgs(AdjustMeltPoolFactor)));
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            var configuration = JsonConvert.DeserializeObject<MessagingConfiguration>(File.ReadAllText(MessengerSettings));

            Messenger101 = new Messenger(configuration);
            Messenger101.MessageMode = Agito.Domain.SyncMode.SYNC;
            Messenger101.Connect();

            Messenger101.SetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON, false);
                                                                    // Reset to recording off at startup in case on
        }

        private double DesiredArea;
        public void DesiredDiameterHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            DesiredArea = 3.1416 * Args.D * Args.D;
        }

        private double CorrectionFactor;                            // units: V/pixels2^2

        /// <summary>
        /// Handle incoming CorrectionFactor in units of V/mm^2
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="ThisEvent"></param>
        /// <param name="Args"></param>
        private void CorrectionFactorHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {   
            CorrectionFactor = Args.D;
        }

        private void BlobFoundHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            if (Args.HasBlob)
            {
                var msg = $"{Registers.Controller101.MELT_POOL_AREA}={Args.Area};" +
                          $"{Registers.Controller101.MELT_POOL_FORMFACTOR}={Args.FormFactor * 1000:F0};" +
                          $"{Registers.Controller101.MELT_POOL_ECCENTRICITY}={Args.Eccentricity * 1000:F0};" +
                          $"{Registers.Controller101.MELT_POOL_DIAMETER0}={Args.FeritDiameter0:F0};" +
                          $"{Registers.Controller101.MELT_POOL_DIAMETER90}={Args.FeritDiameter90:F0};" +
                          $"{Registers.Controller101.MELT_POOL_CENTROID_X}={Args.CentroidX:F0};" +
                          $"{Registers.Controller101.MELT_POOL_CENTROID_Y}={Args.CentroidY:F0};";
                // bdc Logger.WriteDebug($"BlobFound: {msg}");
                Messenger101.SendBulkMessage(msg);
            }
        }

        private void RecordVideoHandler(IDescribe Sender, GatedEventBase ThisEvent, RecordVideoArgs Args)
        {
            if (Args.Automatic)
            {
                if (!Monitoring)
                {
                    Monitoring = true;
                    Task.Run(MonitorRecordButton);
                }
            }
            else
            {
                Monitoring = false;
            }
        }

        private bool RecordingOn = false;
        private bool Monitoring = false;
        private void MonitorRecordButton()
        {
            while (Monitoring)
            {
                try
                {
                    bool NewRecordingOn = Messenger101.GetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON);
                    if (NewRecordingOn != RecordingOn)
                    {
                        CommonEvents.Processor.AddTask(new TaskEvent<RecordVideoArgs>(this, AppEvents.RecordVideo, new RecordVideoArgs(true, NewRecordingOn)));
                        RecordingOn = NewRecordingOn;
                    }
                }
                catch (Exception e)
                {
                    Logger.WriteError($"Monitor exception: {e}");
                }

                Thread.Sleep(500);
            }
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Disconnect();
        }

        /// <summary>
        /// Adjust laser power based on melt pool Area
        /// </summary>
        /// <param name="Area">Area of melt pool, specified in mm2</param>
        private void AdjustMeltPoolFactor(double Area)
        {
            MeltPoolCorrectionFactor = (uint)Math.Round(CorrectionFactor * (DesiredArea - Area) + 1000);
        }

        /// <summary>
        /// A function to handle cleanup when the form closes.
        /// </summary>
        /// <param name="sender">The form which is being closed.</param>
        /// <param name="e">Arguments describing the form closing event.</param>
        public void Disconnect()
        {
            Messenger101.Disconnect();
        }

        protected override void Dispose(bool Disposing)
        {
            Disconnect();
        }
    }
}

using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using DeviceArduino;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using XirisWeldSDK;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView
{
    public enum ErrorCodes
    {
        Placeholder = 5000,
        UnrecognizedCamera = 5001,
    }

    /// <summary>
    /// Coordinate one or two Xiris camera objects which each observe the welding process and output melt pool information
    /// 
    /// </summary>
    public class WeldView4 : ModelBase, IDescribe
    {
        // Trigger mode constants
        private const int DEFAULT_FREQUENCY = 30; // Replace with your default frequency in Hz

        /// <summary>
        /// The cameras which is later set by CameraDetector.
        /// </summary>
        private XirisCamera LeftCamera, RightCamera;

        private DoubleMethod AdjustLaserPower;

        private ArduinoController arduinoController;
        private CameraSettings Settings;

        public WeldView4(CameraSettings settings) : base("WeldView")
        {
            Settings = settings;

            GatedEventBase.Subscribe(AppEvents.LaserPowerControlMethod, LaserPowerControlMethodHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerFPS, TriggerFPSHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerStart, TriggerStartHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerSingle, TriggerSingleHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFoundLeft, BlobFoundLeftHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFoundRight, BlobFoundRightHandler);
            GatedEventBase.Subscribe(AppEvents.SendCameraImages, SendCameraImagesHandler);
            GatedEventBase.Subscribe(AppEvents.LeftCameraEnable, LeftCameraEnableHandler);
            GatedEventBase.Subscribe(AppEvents.RightCameraEnable, RightCameraEnableHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);

            GatedEventBase.Subscribe(AppEvents.ShutterMode, ShutterModeHandler);
            GatedEventBase.Subscribe(AppEvents.ExposureTime, ExposureTimeHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimitEnable, FrameRateLimitEnableHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimit, FrameRateLimitHandler);
            GatedEventBase.Subscribe(AppEvents.PixelDepth, BitDepthHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerType, TriggerTypeHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerMode, TriggerModeHandler);
            GatedEventBase.Subscribe(AppEvents.LeftAOI, LeftAOIHandler);
            GatedEventBase.Subscribe(AppEvents.RightAOI, RightAOIHandler);
            GatedEventBase.Subscribe(AppEvents.BlobImageType, BlobImageTypeHandler);
            GatedEventBase.Subscribe(AppEvents.LowerThreshold, LowerThresholdSliderHandler);
            GatedEventBase.Subscribe(AppEvents.HigherThreshold, HigherThresholdSliderHandler);
            GatedEventBase.Subscribe(AppEvents.DesiredDiameter, DesiredDiameterHandler);
            GatedEventBase.Subscribe(AppEvents.CorrectionFactor, CorrectionFactorHandler);

            GatedEventBase.Subscribe(AppEvents.SaveCameraSettings, SaveCameraSettingsHandler);
            GatedEventBase.Subscribe(AppEvents.RecordVideo, RecordVideoHandler);

            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            //Disconnect();
            Console.WriteLine("ConnectHandler");
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LeftCameraEnable, new BoolArgs() { B = Settings.LeftCameraEnable },
                                           new TaskEvent<BoolArgs>(this, AppEvents.RightCameraEnable, new BoolArgs() { B = Settings.RightCameraEnable },
                                           new TaskEvent<BoolArgs>(this, AppEvents.TriggerType, new BoolArgs() { B = Settings.TriggerType },
                                           new TaskEvent<IntArgs>(this, AppEvents.TriggerFPS, new IntArgs() { I = Settings.TriggerFPS })))));

            AdjustCameraEnables();
        }

        public void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, ShutterModeArgs Args)
        {
            Settings.ShutterMode = Args.ShutterMode;
            LeftCamera?.ShutterMode();
            RightCamera?.ShutterMode();
        }

        private void ExposureTimeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.ExposureTimeGlobal = (float)Args.D;
            LeftCamera?.ExposureTimeGlobal();
            RightCamera?.ExposureTimeGlobal();
        }

        private void FrameRateLimitEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            Settings.GSFrameRateLimitEnabled = Args.B;
            LeftCamera?.GSFrameRateLimitEnabled();
            RightCamera?.GSFrameRateLimitEnabled();
        }

        private void FrameRateLimitHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            Settings.GSFrameRateLimit = Args.I;
            LeftCamera?.GSFrameRateLimit();
            RightCamera?.GSFrameRateLimit();
        }

        private void BitDepthHandler(IDescribe Sender, GatedEventBase ThisEvent, PixelDepthArgs Args)
        {
            Settings.PixelDepth = Args.PixelDepth;
            LeftCamera?.PixelDepth();
            RightCamera?.PixelDepth();
        }

        private void TriggerTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            Settings.TriggerType = Args.B;

            if (Settings.TriggerType)                               // Hardware trigger
            {
                InitializeArduinoController();

                if (!arduinoController.IsConnected)                 // Change back to software trigger
                {
                    Console.WriteLine("TriggerType Setting to false");
                    Args.B = false;
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerType, Args));
                }
                else
                {
                    SetArduinoDefaultValues();
                }
            }
            else if (arduinoController != null)
            {
                arduinoController.Disconnect();
            }
            SetupTrigger();
        }

        private void TriggerModeHandler(IDescribe Sender, GatedEventBase ThisEvent, TriggerModeArgs Args)
        {
            Settings.TriggerMode = Args.TriggerMode;
            SetupTrigger();
        }

        private void LeftAOIHandler(IDescribe Sender, GatedEventBase ThisEvent, AOIArgs Args)
        {
            Settings.LeftAOI = Args;
            LeftCamera?.ApplyAOI(Args);
        }

        private void RightAOIHandler(IDescribe Sender, GatedEventBase ThisEvent, AOIArgs Args)
        {
            Settings.RightAOI = Args;
            RightCamera?.ApplyAOI(Args);
        }

        private void BlobImageTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobImageTypeArgs Args)
        {
            Settings.BlobImageType = Args.ImageType;
            LeftCamera?.ImageToProcess();
            RightCamera?.ImageToProcess();
        }

        private void LowerThresholdSliderHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.LowerThreshold = Args.D;
            LeftCamera?.LowerThreshold();
            RightCamera?.LowerThreshold();
        }

        private void HigherThresholdSliderHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.HigherThreshold = Args.D;
            LeftCamera?.HigherThreshold();
            RightCamera?.HigherThreshold();
        }

        public void DesiredDiameterHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.DesiredDiameter = Args.D;
        }

        private void CorrectionFactorHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            Settings.CorrectionFactor = Args.D;
        }

        private void SaveCameraSettingsHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Settings.Save();
        }

        private void RecordVideoHandler(IDescribe Sender, GatedEventBase ThisEvent, RecordVideoArgs Args)
        {
            if (Args.RecordingOn && !Triggering)                    // If not already triggering, do it now
                CommonEvents.Processor.DoTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerStart, new BoolArgs() { B = true }));
            string videoFile;
            if (LeftCamera != null)
            {
                videoFile = LeftCamera.VideoRecording(Args);
                if (videoFile != "")
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolStringArgs>(this, AppEvents.VideoFile, new BoolStringArgs(true, videoFile)));
                }
            }

            if (RightCamera != null)
            {
                videoFile = RightCamera.VideoRecording(Args);
                if (videoFile != "")
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolStringArgs>(this, AppEvents.VideoFile, new BoolStringArgs(false, videoFile)));
                }
            }
            Logger.WriteDebug($"RecordVideoHandler, recording: {Args.RecordingOn}");
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Disconnect();
        }

        // Async initialize and connect
        private void InitializeArduinoController()
        {
            try
            {
                // This software will auto-search for the correct port
                arduinoController = new ArduinoController();
                arduinoController.Connect();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect: {ex.Message}");
            }
        }

        // Sets the default values defined at the top of this file.
        private async void SetArduinoDefaultValues()
        {
            try
            {
                // Set the default values on Arduino
                await arduinoController.SetFrequency(DEFAULT_FREQUENCY);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to set default values: {ex.Message}");
            }
        }

        /// <summary>
        /// The handler for when CameraDetector detects a new camera.
        /// </summary>
        /// <param name="sender">The singleton CameraDetector instance.</param>
        /// <param name="e">Arguments describing the detected camera.</param>
        private void Instance_CameraDetected(object sender, CameraDetector.CameraEventArgs e)
        {
            if (e.CanConnect)
            {
                var AddressFound = e.CameraMACAddress.ToUpper();
                if (AddressFound == Settings.LeftCameraMacID.ToUpper())
                {
                    LeftCamera = new XirisCamera(ProcessLeftBlob, e, Settings);
                    var AOI = Settings.LeftAOI;
                    LeftCamera.ApplyAOI(AOI);                       // Remaking the AOI does checking if it is brand new
                    Settings.LeftAOI = new AOIArgs(AOI.Top, AOI.Right, AOI.Bottom, AOI.Left);
                    SendSettings();
                }
                else if (AddressFound == Settings.RightCameraMacID.ToUpper())
                {
                    RightCamera = new XirisCamera(ProcessRightBlob, e, Settings);
                    var AOI = Settings.RightAOI;
                    RightCamera.ApplyAOI(AOI);                      // Remaking the AOI does checking if it is brand new
                    Settings.RightAOI = new AOIArgs(AOI.Top, AOI.Right, AOI.Bottom, AOI.Left);
                    SendSettings();
                }
                else
                {
                    var msg = "Unrecognized camera: " + e.CameraMACAddress;
                    Logger.WriteError(msg);
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.UnrecognizedCamera, ModelNames.WeldView, msg));
                }
            }
        }

        private void AdjustCameraEnables()
        {
            Console.WriteLine("AdjustCameraEnables");
            if (Settings.LeftCameraEnable || Settings.RightCameraEnable)
            {
                Task.Run(() => ProcessBlobs());
                CameraDetector.Instance.CameraDetected -= Instance_CameraDetected;
                                                                    // Remove in case it was already set so we don't get two copies
                CameraDetector.Instance.CameraDetected += Instance_CameraDetected;
                                                                    // Add a callback function to the Xiris CameraDetected event
            }
        }

        /// <summary>
        /// Send settings to GUI and device
        /// </summary>
        private void SendSettings()
        {
            CommonEvents.Processor.DoTask(new TaskEvent<ShutterModeArgs>(this, AppEvents.ShutterMode, new ShutterModeArgs(Settings.ShutterMode),
                                          new TaskEvent<DoubleArgs>(this, AppEvents.ExposureTime, new DoubleArgs() { D = Settings.ExposureTimeGlobal },
                                          new TaskEvent<BoolArgs>(this, AppEvents.FrameRateLimitEnable, new BoolArgs() { B = Settings.GSFrameRateLimitEnabled },
                                          new TaskEvent<IntArgs>(this, AppEvents.FrameRateLimit, new IntArgs() { I = Settings.GSFrameRateLimit },
                                          new TaskEvent<PixelDepthArgs>(this, AppEvents.PixelDepth, new PixelDepthArgs(Settings.PixelDepth),
                                          new TaskEvent<TriggerModeArgs>(this, AppEvents.TriggerMode, new TriggerModeArgs(Settings.TriggerMode),
                                          new TaskEvent<AOIArgs>(this, AppEvents.LeftAOI, Settings.LeftAOI,
                                          new TaskEvent<AOIArgs>(this, AppEvents.RightAOI, Settings.RightAOI,
                                          new TaskEvent<BlobImageTypeArgs>(this, AppEvents.BlobImageType, new BlobImageTypeArgs(Settings.BlobImageType),
                                          new TaskEvent<DoubleArgs>(this, AppEvents.LowerThreshold, new DoubleArgs() { D = Settings.LowerThreshold },
                                          new TaskEvent<DoubleArgs>(this, AppEvents.HigherThreshold, new DoubleArgs() { D = Settings.HigherThreshold },
                                          new TaskEvent<DoubleArgs>(this, AppEvents.DesiredDiameter, new DoubleArgs() { D = Settings.DesiredDiameter },
                                          new TaskEvent<DoubleArgs>(this, AppEvents.CorrectionFactor, new DoubleArgs() { D = Settings.CorrectionFactor },
                                          new TaskEvent<RecordVideoArgs>(this, AppEvents.RecordVideo, new RecordVideoArgs(true, false)
                                          )))))))))))))));
        }

        private bool Processing = true;
        private AutoResetEvent LeftBlobWait = new AutoResetEvent(false);
        private AutoResetEvent RightBlobWait = new AutoResetEvent(false);
        private int LeftArea = 0;
        private int RightArea = 0;
        private void ProcessBlobs()
        {
            bool LeftResult = false;
            bool RightResult = false;

            Processing = true;
            while (Processing)
            {
                if (Settings.LeftCameraEnable)
                    LeftResult = LeftBlobWait.WaitOne(200);

                if (Settings.RightCameraEnable)
                    RightResult = RightBlobWait.WaitOne(200);

                Double result;
                if (LeftResult)
                {
                    if (RightResult)
                    {
                        result = (LeftArea + RightArea) / 2.0;
                    }
                    else
                        result = LeftArea;
                }
                else if (RightResult)
                {
                    result = RightArea;
                }
                else
                {
                    result = 0;
                }

                if (AdjustLaserPower != null)
                    AdjustLaserPower(result / Settings.PixelsPermm / Settings.PixelsPermm);
                                                                    // Convert to mm^2 from pixels^2
            }
        }

        private int LeftCounter = 0;
        private bool SendCameraImages = false;
        private void ProcessLeftBlob(MBlob blobFound, Bitmap bitmap)
        {
            LeftArea = blobFound != null ? blobFound.Area : 0;
            LeftBlobWait.Set();
            if (SendCameraImages && LeftCounter <= 1)
            {
                LeftCounter++;
                CommonEvents.Processor.AddTask(new TaskEvent<BlobArgs>(this, AppEvents.BlobFoundLeft, new BlobArgs(blobFound, bitmap), null, false, false));
            }
        }

        private int RightCounter = 0;
        private void ProcessRightBlob(MBlob blobFound, Bitmap bitmap)
        {
            RightArea = blobFound != null ? blobFound.Area : 0;
            RightBlobWait.Set();
            if (SendCameraImages && RightCounter <= 1)
            {
                RightCounter++;
                CommonEvents.Processor.AddTask(new TaskEvent<BlobArgs>(this, AppEvents.BlobFoundRight, new BlobArgs(blobFound, bitmap), null, false, false));
            }
        }

        private void BlobFoundLeftHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            LeftCounter--;
        }

        private void BlobFoundRightHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            RightCounter--;
        }

        private void SendCameraImagesHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            SendCameraImages = Args.B;
        }

        private void LeftCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B != Settings.LeftCameraEnable)
            {
                Settings.LeftCameraEnable = Args.B;
                AdjustCameraEnables();
            }
        }

        private void RightCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B != Settings.RightCameraEnable)
            {
                Settings.RightCameraEnable = Args.B;
                AdjustCameraEnables();
            }
        }

        private async void TriggerFPSHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            Settings.TriggerFPS = Args.I;
            SetupTrigger();
        }

        private Timer SoftwareTriggerTimer;
        private bool Triggering = false;
        private void TriggerStartHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            Triggering = Args.B;
            SetupTrigger();
        }

        private async void SetupTrigger()
        {
            SoftwareTriggerTimer?.Dispose();

            if (Settings.TriggerMode == Camera.TriggerModes.FreeRunning)
            {
                if (Triggering)                                     // if currently triggering, turn on free running
                {
                    LeftCamera?.TriggerMode(Camera.TriggerModes.FreeRunning);
                    RightCamera?.TriggerMode(Camera.TriggerModes.FreeRunning);
                }
                else                                                // Stop == fixed exposure without a hardware or software trigger
                {
                    LeftCamera?.TriggerMode(Camera.TriggerModes.FixedExposure);
                    RightCamera?.TriggerMode(Camera.TriggerModes.FixedExposure);
                }
            }
            else
            {
                LeftCamera?.TriggerMode(Camera.TriggerModes.FixedExposure);
                RightCamera?.TriggerMode(Camera.TriggerModes.FixedExposure);

                if (Settings.TriggerType)                           // Hardware trigger
                {
                    try
                    {
                        await arduinoController.SetFrequency(Settings.TriggerFPS);

                        if (Triggering)                             // Starting
                            await arduinoController.StartTrigger();
                        else
                            await arduinoController.StopTrigger();
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError($"Failed to set frequency: {ex.Message}");
                        return;
                    }
                }
                else                                                // Software trigger
                {
                    if (Triggering)                                 // Currently triggering
                    {
                        if (Settings.TriggerFPS > 0)
                        {
                            int TriggerPeriod = (int)Math.Round(1000.0 / Settings.TriggerFPS);
                            if (TriggerPeriod > 0)
                                SoftwareTriggerTimer = new Timer(TriggerTime, null, TriggerPeriod, TriggerPeriod);
                        }
                    }
                }
            }
        }

        private void TriggerTime(object obj)
        {
            if (Settings.LeftCameraEnable)
                LeftCamera?.TriggerNow();
            if (Settings.RightCameraEnable)
                RightCamera?.TriggerNow();
        }

        private async void TriggerSingleHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Settings.TriggerType)
            {
                await arduinoController.SingleTrigger();
            }
            else
            {
                if (Settings.LeftCameraEnable)
                    LeftCamera?.TriggerNow();
                if (Settings.RightCameraEnable)
                    RightCamera?.TriggerNow();
            }
        }

        /// <summary>
        /// A function to handle cleanup when the form closes.
        /// </summary>
        /// <param name="sender">The form which is being closed.</param>
        /// <param name="e">Arguments describing the form closing event.</param>
        public void Disconnect()
        {
            CameraDetector.Instance.CameraDetected -= Instance_CameraDetected;
                                                                    // Remove handler if in already in place.
            if (arduinoController != null)
            {
                arduinoController.Disconnect();
            }

            if (LeftCamera != null)
            {
                if (LeftCamera.IsConnected)
                {
                    LeftCamera.Disconnect();
                }
            }

            if (RightCamera != null)
            {
                if (RightCamera.IsConnected)
                {
                    RightCamera.Disconnect();
                }
            }

            Thread.Sleep(200);                                      // Allow last reports to return
            Processing = false;                                     // Exit blob processing thread
        }

        private void LaserPowerControlMethodHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleMethodArgs Args)
        {
            AdjustLaserPower = Args.ThisDoubleMethod;
        }

        protected override void Dispose(bool Disposing)
        {
            Disconnect();
        }
    }
}

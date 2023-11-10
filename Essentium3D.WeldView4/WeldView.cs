using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using DeviceArduino;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using XirisWeldSDK;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView
{
    public class WeldView4 : ModelBase, IDescribe
    {
        // MAC addresses of the networked cameras so we can distinguish between them
        private const string expectedMAC_Left = "00:11:1C:05:23:67";
        private const string expectedMAC_Right = "00:11:1C:05:23:75";

        // Trigger mode constants
        private const int DEFAULT_FREQUENCY = 30; // Replace with your default frequency in Hz

        /// <summary>
        /// The cameras which is later set by CameraDetector.
        /// </summary>
        private XirisCamera leftCamera, rightCamera;

        private DoubleMethod AdjustLaserPower;

        private ArduinoController arduinoController;
        private CameraSettings Settings;

        public WeldView4(CameraSettings settings)
        {
            Settings = settings;
            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(AppEvents.LaserPowerControlMethod, LaserPowerControlMethodHandler);
            GatedEventBase.Subscribe(AppEvents.HardwareTriggerFPS, HardwareTriggerFPSHandler);
            GatedEventBase.Subscribe(AppEvents.HardwareTriggerStart, HardwareTriggerStartHandler);
            GatedEventBase.Subscribe(AppEvents.HardwareTriggerSingle, HardwareTriggerSingleHandler);
            GatedEventBase.Subscribe(AppEvents.SendCameraImages, SendCameraImagesHandler);
            GatedEventBase.Subscribe(AppEvents.LeftCameraEnable, LeftCameraEnableHandler);
            GatedEventBase.Subscribe(AppEvents.RightCameraEnable, RightCameraEnableHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);

            GatedEventBase.Subscribe(AppEvents.LeftCameraSelected, LeftCameraSelectedHandler);
            GatedEventBase.Subscribe(AppEvents.ShutterMode, ShutterModeHandler);
            GatedEventBase.Subscribe(AppEvents.ExposureTime, ExposureTimeHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimitEnable, FrameRateLimitEnableHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimit, FrameRateLimitHandler);
            GatedEventBase.Subscribe(AppEvents.BitDepth, BitDepthHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerMode, TriggerModeHandler);
            GatedEventBase.Subscribe(AppEvents.BlobProcessAsType, BlobProcessAsTypeHandler);
            GatedEventBase.Subscribe(AppEvents.LowerThreshold, LowerThresholdSliderHandler);
            GatedEventBase.Subscribe(AppEvents.HigherThreshold, HigherThresholdSliderHandler);

            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
        }

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ConnectHandler(Sender, ThisEvent, Args);
        }

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Disconnect();

            if (!Settings.LeftCamera && !Settings.RightCamera)
                return;

            InitializeArduinoController();

            SetArduinoDefaultValues();

            Task.Run(() => ProcessBlobs());

            // Add a callback function to the Xiris CameraDetected event
            CameraDetector.Instance.CameraDetected += Instance_CameraDetected;
        }

        private bool LeftCameraSelected = true;
        public void LeftCameraSelectedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LeftCameraSelected = Args.B;
        }

        public void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            var value = (Args.B ? Camera.ShutterModes.Rolling : Camera.ShutterModes.Global);
            if (LeftCameraSelected)
                leftCamera.ShutterMode = value;
            else
                rightCamera.ShutterMode = value;
        }

        private void ExposureTimeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (LeftCameraSelected)
                leftCamera.Exposure.TimeGlobal = (float)Args.D;
            else
                rightCamera.ShutterMode = (float)Args.D;
        }

        private void FrameRateLimitEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.GSFrameRateLimitEnabled = Args.B;
            }
        }

        private void FrameRateLimitHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.GSFrameRateLimit = Args.I;
            }
        }

        private void BitDepthHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.PixelDepth = Args.B ? Camera.PixelDepths.Bpp8 : Camera.PixelDepths.Bpp12;
            }
        }

        private void TriggerModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.TriggerMode = Args.B ? Camera.TriggerModes.FreeRunning : Camera.TriggerModes.FixedExposure;
            }
        }

        public void ApplyAOI(int top, int right, int bottom, int left)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.Stop(); // Stop the camera before changing AOI per API recommendations

                left = (int)Math.Ceiling(left / 2.0) * 2;

                Cam.AOI = new System.Drawing.Rectangle(left, top, right - left, bottom - top);

                Cam.Start(); // Start the camera again
            }
        }

        private void BlobProcessAsTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.ImageToProcess = Args.B ? MVImageType.Unpacked : MVImageType.ToneMapped;
            }
        }

        private void LowerThresholdSliderHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.LowerThreshold = Args.D;
            }
        }

        private void HigherThresholdSliderHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.HigherThreshold = Args.D;
            }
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
                if (e.CameraMACAddress.ToUpper() == expectedMAC_Left.ToUpper())
                {
                    leftCamera = new XirisCamera(ProcessLeftBlob, e);
                }
                else if (e.CameraMACAddress.ToUpper() == expectedMAC_Right.ToUpper())
                {
                    rightCamera = new XirisCamera(ProcessRightBlob, e);
                }
                else
                {
                    Trace.WriteLine("Unexpected camera: " + e.CameraMACAddress);
                    Console.WriteLine("Unexpected camera: {0}", e.CameraMACAddress);
                }
            }
        }

        private bool Processing = true;
        private AutoResetEvent LeftBlobWait = new AutoResetEvent(false);
        private AutoResetEvent RightBlobWait = new AutoResetEvent(false);
        private int LeftArea = 0;
        private int RightArea = 0;
        private void ProcessBlobs()
        {
            Processing = true;
            while (Processing)
            {
                LeftBlobWait.WaitOne(200);
                RightBlobWait.WaitOne(200);

                Double result;
                if (LeftArea > 0 && Settings.LeftCamera)
                {
                    if (RightArea > 0 && Settings.RightCamera)
                    {
                        result = (LeftArea + RightArea) / 2.0;
                    }
                    else
                        result = LeftArea;
                }
                else if (RightArea > 0 && Settings.RightCamera)
                {
                    result = RightArea;
                }
                else
                {
                    result = 0;
                }

                if (AdjustLaserPower != null)
                    AdjustLaserPower(result);
            }
        }

        private bool SendCameraImages = false;
        private void ProcessLeftBlob(MBlob blobFound, Bitmap bitmap)
        {
            LeftArea = blobFound != null ? blobFound.Area : 0;
            LeftBlobWait.Set();
            if (SendCameraImages)
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BlobArgs>(this, AppEvents.BlobFound, new BlobArgs(true, blobFound, bitmap)));
            }
        }

        private void ProcessRightBlob(MBlob blobFound, Bitmap bitmap)
        {
            RightArea = blobFound != null ? blobFound.Area : 0;
            RightBlobWait.Set();
            if (SendCameraImages)
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BlobArgs>(this, AppEvents.BlobFound, new BlobArgs(false, blobFound, bitmap)));
            }
        }

        private void SendCameraImagesHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            SendCameraImages = Args.B;
        }

        private void LeftCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B != Settings.LeftCamera)
            {
                Settings.LeftCamera = Args.B;
                SoftInitHandler(this, null, null);
            }
        }

        private void RightCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B != Settings.RightCamera)
            {
                Settings.RightCamera = Args.B;
                SoftInitHandler(this, null, null);
            }
        }

        private async void HardwareTriggerFPSHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            try
            {
                await arduinoController.SetFrequency(Args.I);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to set frequency: {ex.Message}");
            }
        }
    
        private async void HardwareTriggerStartHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B)
                await arduinoController.StartTrigger();
            else
                await arduinoController.StopTrigger();
        }

        private async void HardwareTriggerSingleHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            await arduinoController.SingleTrigger();
        }

        /// <summary>
        /// A function to handle cleanup when the form closes.
        /// </summary>
        /// <param name="sender">The form which is being closed.</param>
        /// <param name="e">Arguments describing the form closing event.</param>
        public void Disconnect()
        {
            CameraDetector.Instance.CameraDetected -= Instance_CameraDetected;
                                                                    // Remove handler if in already in place.  Only one instance should be called.
            if (arduinoController != null)
            {
                arduinoController.Disconnect();
            }

            if (leftCamera != null)
            {
                if (leftCamera.IsConnected)
                {
                    leftCamera.Disconnect();
                }
            }

            if (rightCamera != null)
            {
                if (rightCamera.IsConnected)
                {
                    rightCamera.Disconnect();
                }
            }

            Thread.Sleep(200);                                      // Allow last reports to return
            Processing = false;                                     // Exit blob processing thread
        }

        private void LaserPowerControlMethodHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleMethodArgs Args)
        {
            AdjustLaserPower = Args.ThisDoubleMethod;
        }

        #region IDescribe

        public string Describe(string Preface = "") { return "WeldView"; }

        #endregion

        protected override void Dispose(bool Disposing)
        {
            Disconnect();
        }
    }
}

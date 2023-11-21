using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using XirisWeldSDK;
using XirisWeldSDK.MV;
using System.Web.UI.WebControls;

namespace Essentium3D.WeldView
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    internal class XirisCamera
    {
        private MachineVisionSet CameraMVSet;
        private BlobDetectorParameters CameraBlobParameters;

        private Camera Cam;
        private CameraSettings Settings;

        public bool IsConnected => Cam.IsConnected;

       /// <summary>
        /// Return Blob found
        /// </summary>
        /// <param name="blob">blob found or null if no blob found</param>
        public delegate void BlobFoundMethod(MBlob blob, Bitmap bitmap);

        event BlobFoundMethod BlobFound;

        public XirisCamera(BlobFoundMethod BlobFound, CameraDetector.CameraEventArgs e, CameraSettings Settings)
        {
            this.Settings = Settings;

            try
            {
                this.BlobFound = BlobFound;

                Cam = new Camera();

                Cam.CameraReady += Camera_CameraReady;           // Assign function to the Xiris event handler

                if (Cam.Connect(e.CameraIPAddress, e.CameraType))
                {
                    Cam.BufferReady += Camera_BufferReady;       // Assign function to the Xiris event handler
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Initialization error: {0}", ex.Message);
            }
        }

        /// <summary>
        /// The handler for when a detected camera becomes ready.
        /// </summary>
        /// <param name="sender">The camera which has been detected.</param>
        /// <param name="e">Arguments describing the camera's ready event</param>
        private void Camera_CameraReady(object sender, CameraReadyEventArgs e)
        {
            if (e.IsReady)
            {
                Cam = sender as Camera;
                InitCamera();
            }
        }

        private void InitCamera()
        {
            Console.WriteLine("Initializing camera {0}", Cam.MACAddress);

            Cam.TriggerPolarity = Camera.TriggerPolarities.Positive;
            //Cam.AutoGainMode = AutoControlModes.Off;
            //Cam.AutoExposureMode = AutoControlModes.Off;
            //Cam.ToneMapAveragingLength = 1;
            //Cam.RollingFrameRate = 27.5;
            Cam.Flip = Camera.FlipModes.FlipBoth;
            
            ShutterMode();
            ExposureTimeGlobal();
            GSFrameRateLimitEnabled(); 
            GSFrameRateLimit();
            PixelDepth();
            TriggerMode();
            ImageToProcess();

            // Config Blob Detection
            CameraMVSet = Cam.MachineVision as MachineVisionSet;

            int CameraBlobHandle = CameraMVSet.Add(MVTypes.BlobAnalysis);
            if (CameraBlobHandle <= 0)
                return;

            CameraBlobParameters = CameraMVSet.GetParameters(CameraBlobHandle) as BlobDetectorParameters;
            if (CameraBlobParameters == null)
                return;

            CameraBlobParameters.ThresholdMode = ThresholdMethod.FixedAboveLower;
            CameraBlobParameters.BlobFillArea = false;
            CameraBlobParameters.IncludeBorderBlobs = true;
            //CameraBlobParameters.DrawAll = true;

            LowerThreshold();
            HigherThreshold();
            Console.WriteLine("Done initializing");
        }

        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void Camera_BufferReady(object sender, CameraBufferReadyEventArgs e)
        {
            // Retrieve and display machine vision blob data
            List<IMVResults> results = e.Result as List<IMVResults>;

            MBlob BlobSelected = null;
            if (results != null)
            {
                foreach (IMVResults result in results)
                {
                    if (result is BlobDetectorResults)
                    {
                        BlobDetectorResults blobResults = result as BlobDetectorResults;

                        if (blobResults != null)
                        {
                            for (int i = 0; i < blobResults.NumBlobs; i++)
                            {
                                //todo need to select a blob.  Maybe use largest one closest to tip coordinates?
                                BlobSelected = blobResults.GetBlob(i);
                            }
                        }
                    }
                }
            }
            BlobFound(BlobSelected, e.Image);
        }

        public void TriggerNow()
        {
            Cam.SoftTriggerNow();
        }

        public void ShutterMode()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.ShutterMode = Settings.ShutterMode;
            }
        }

        public void ExposureTimeGlobal()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.ExposureTimeGlobal = Settings.ExposureTimeGlobal;
            }
        }

        public void GSFrameRateLimitEnabled()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.GSFrameRateLimitEnabled = Settings.GSFrameRateLimitEnabled;
            }
        }

        public void GSFrameRateLimit()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.GSFrameRateLimit = Settings.GSFrameRateLimit;
            }
        }

        public void PixelDepth()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.PixelDepth = Settings.PixelDepth;
            }
        }

        public void TriggerMode()
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.TriggerMode = Settings.TriggerMode;
            }
        }

        public void ApplyAOI(AOIArgs AOI)
        {
            if (AOI.Bottom <= 0)                                    // Default to operate over the full image if not set
            {
                AOI.Bottom = Cam.AOI.Height;
                AOI.Right = Cam.AOI.Width;
            }

            if (Cam != null && Cam.IsConnected)
            {
                Cam.Stop();                                         // Stop the camera before changing AOI per API recommendations

                Cam.AOI = new System.Drawing.Rectangle(AOI.Left, AOI.Top, AOI.Right - AOI.Left, AOI.Bottom - AOI.Top);

                Cam.Start();                                        // Start the camera again
            }
        }

        public void ImageToProcess()
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.ImageToProcess = Settings.BlobImageType;
            }
        }

        public void LowerThreshold()
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.LowerThreshold = Settings.LowerThreshold;
            }
        }

        public void HigherThreshold()
        {
            if (CameraBlobParameters != null)
            {
                CameraBlobParameters.HigherThreshold = Settings.HigherThreshold;
            }
        }

        /// <summary>
        /// Close out camera and clean-up
        /// </summary>
        public void Disconnect()
        {
            if (Cam != null)
            {
                // Disconnect from incoming BufferReady events which may want to
                // access the elements on this Form
                Cam.BufferReady -= Camera_BufferReady;

                // This works OK here because there is minimal processing in 
                // _camera_BufferReady.  In a more involved application, you 
                // will probably want to use camera.BeginStop, see the 
                // MetadataSample project.
                Cam.Stop();
                Cam.Disconnect();
                Cam = null;
            }
        }
    }
}

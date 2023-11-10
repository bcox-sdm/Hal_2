using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using System;
using System.Collections.Generic;
using System.Drawing;
using XirisWeldSDK;
using XirisWeldSDK.MV;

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

        public bool IsConnected => Cam.IsConnected;

        /// <summary>
        /// Return Blob found
        /// </summary>
        /// <param name="blob">blob found or null if no blob found</param>
        public delegate void BlobFoundMethod(MBlob blob, Bitmap bitmap);

        event BlobFoundMethod BlobFound;

        public XirisCamera(BlobFoundMethod BlobFound, CameraDetector.CameraEventArgs e)
        {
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
                Cam.Start();
            }
        }

        private void InitCamera()
        {
            Console.WriteLine("Initializing camera {0}", Cam.MACAddress);
            Cam.ShutterMode = Camera.ShutterModes.Global;
            Cam.ExposureTimeGlobal = 5000;
            Cam.TriggerMode = Camera.TriggerModes.FixedExposure;
            Cam.TriggerPolarity = Camera.TriggerPolarities.Positive;
            Cam.PixelDepth = Camera.PixelDepths.Bpp8;

            // Config Blob Detection
            CameraMVSet = Cam.MachineVision as MachineVisionSet;

            int CameraBlobHandle = CameraMVSet.Add(MVTypes.BlobAnalysis);
            if (CameraBlobHandle <= 0)
                return;

            CameraBlobParameters = CameraMVSet.GetParameters(CameraBlobHandle) as BlobDetectorParameters;
            if (CameraBlobParameters == null)
                return;

            // Operate over the full image
            CameraBlobParameters.AOI = new System.Drawing.Rectangle(0, 0, Cam.AOI.Width, Cam.AOI.Height);

            // Look for a bright object from 25% of full-scale to 100% of full scale
            CameraBlobParameters.LowerThreshold = 0.25;
            CameraBlobParameters.HigherThreshold = 1.0;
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

        private Camera.ShutterModes _ShutterMode = Camera.ShutterModes.Global;
        public Camera.ShutterModes ShutterMode
        {
            get { return _ShutterMode; }
            set
            {
                _ShutterMode = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.ShutterMode = value;
                }
            }
        }

        private float _ExposureTimeGlobal = 0;
        public float ExposureTimeGlobal
        {
            get { return _ExposureTimeGlobal; }
            set
            {
                _ExposureTimeGlobal = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.ExposureTimeGlobal = value;
                }
            }
        }

        private bool _GSFrameRateLimitEnabled = false;
        public bool GSFrameRateLimitEnabled
        {
            get { return _GSFrameRateLimitEnabled; }
            set
            {
                _GSFrameRateLimitEnabled = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.GSFrameRateLimitEnabled = value;
                }
            }
        }

        private int _GSFrameRateLimit = 0;
        public int GSFrameRateLimit
        {
            get { return _GSFrameRateLimit; }
            set
            {
                _GSFrameRateLimit = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.GSFrameRateLimit = value;
                }
            }
        }

        private Camera.PixelDepths _PixelDepth = Camera.PixelDepths.Bpp8;
        public Camera.PixelDepths PixelDepth
        {
            get { return _PixelDepth; }
            set
            {
                _PixelDepth = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.PixelDepth = value;
                }
            }
        }

        private Camera.TriggerModes _TriggerMode = Camera.TriggerModes.FreeRunning;
        public Camera.TriggerModes TriggerMode
        {
            get { return _TriggerMode; }
            set
            {
                _TriggerMode = value;
                if (Cam != null && Cam.IsConnected)
                {
                    Cam.TriggerMode = value;
                }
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
            }
        }
    }
}

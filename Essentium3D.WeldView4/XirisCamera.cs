using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using System;
using System.Collections.Generic;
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
        private MBlob CameraBlob;

        private Camera Cam;

        public bool IsConnected => Cam.IsConnected;

        /// <summary>
        /// Return Blob found
        /// </summary>
        /// <param name="blob">blob found or null if no blob found</param>
        public delegate void BlobFoundMethod(MBlob blob);

        event BlobFoundMethod BlobFound;

        public XirisCamera(BlobFoundMethod BlobFound, CameraDetector.CameraEventArgs e)
        {
            try
            {
                this.BlobFound = BlobFound;

                Cam.CameraReady += Camera_CameraReady;           // Assign function to the Xiris event handler

                if (Cam.Connect(e.CameraIPAddress, e.CameraType))
                {
                    Cam.BufferReady += Camera_BufferReady;       // Assign function to the Xiris event handler
                }

                AppEvents.ShutterMode.Event += ShutterModeHandler;
                AppEvents.ExposureTime.Event += ExposureTimeHandler;
                AppEvents.FrameRateLimitEnable.Event += FrameRateLimitEnableHandler;
                AppEvents.FrameRateLimit.Event += FrameRateLimitHandler;
                AppEvents.BitDepth.Event += BitDepthHandler;
                AppEvents.TriggerMode.Event += TriggerModeHandler;
                AppEvents.BlobProcessAsType.Event += BlobProcessAsTypeHandler;
                AppEvents.LowerThreshold.Event += LowerThresholdSliderHandler;
                AppEvents.HigherThreshold.Event += HigherThresholdSliderHandler;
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
            //Console.WriteLine("Camera buffer ready.");
            //Cam = sender as Camera;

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
                            System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Red, 2);
                            System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(e.Image);

                            for (int i = 0; i < blobResults.NumBlobs; i++)
                            {
                                CameraBlob = blobResults.GetBlob(i);

                                //LeftBlobArea.Text = leftCameraBlob.Area.ToString();
                                //LeftBlobCompactness.Text = leftCameraBlob.Area.ToString();
                                //LeftBlobCenter.Text = leftCameraBlob.Cx.ToString() + ", " + leftCameraBlob.Cy.ToString();
                                //LeftBlobEccentricity.Text = leftCameraBlob.Eccentricity.ToString();
                                //LeftBlobEulerNumber.Text = leftCameraBlob.EulerNumber.ToString();
                                //LeftBlobEulerNumber.Text = leftCameraBlob.EulerNumber.ToString();
                                //LeftBlobFeretDiameter0.Text = leftCameraBlob.FeretDiameter0.ToString();
                                //LeftBlobFeretDiameter90.Text = leftCameraBlob.FeretDiameter90.ToString();
                                //LeftBlobFormFactor.Text = leftCameraBlob.FormFactor.ToString();
                                //LeftBlobGrayMean.Text = leftCameraBlob.GrayMean.ToString();
                                //LeftBlobHoleCount.Text = leftCameraBlob.HoleCount.ToString();
                                //LeftBlobPerimeter.Text = leftCameraBlob.Perimeter.ToString();

                                System.Drawing.Rectangle rect = (System.Drawing.Rectangle)CameraBlob.BoundingBox;

                                //WPFImageLeftBlob.Source = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)leftCameraBlob.Contour);

                                //todo need to select a blob.  Maybe use largest one closest to tip coordinates?
                                BlobSelected = blobResults.GetBlob(i);

                                g.DrawRectangle(pen, rect);
                            }

                            g.Dispose();
                        }
                    }
                }

                // Convert the image to be compatible with a WPF Image control
                //var bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)e.Image);

                //WPFImageLeft.Source = bitmapSource;
            }
            BlobFound(BlobSelected);
        }

        private void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                if (Args.B)
                {
                    Cam.ShutterMode = Camera.ShutterModes.Rolling;
                }
                else
                {
                    Cam.ShutterMode = Camera.ShutterModes.Global;
                }
            }
        }

        private void ExposureTimeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.ExposureTimeGlobal = (float)Args.D;
            }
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

using Common;
using CommonApp;
using CommonApp.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using XirisWeldSDK;
using XirisWeldSDK.MV;
using XVideoRecorder;
using Common.GatedEvents;
using System.Threading;

namespace Essentium3D.WeldView
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    internal class XirisCamera : IDescribe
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

                Cam.Connect(e.CameraIPAddress, e.CameraType);
            }
            catch (Exception ex)
            {
                Logger.WriteError($"Initialization error: {ex.Message}");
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
            Logger.WriteDebug($"Initializing camera {Cam.MACAddress}");

            Cam.TriggerPolarity = Camera.TriggerPolarities.Positive;
            Cam.Flip = Camera.FlipModes.FlipBoth;
            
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

            Cam.BufferReady += Camera_BufferReady;       // Assign function to the Xiris event handler

            Logger.WriteDebug("Done initializing");
        }

        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void Camera_BufferReady(object sender, CameraBufferReadyEventArgs e)
        {
            if (RecordingInProgress)
            {
                Recorder.AddToVideo(e.Image, null);
            }

            // Retrieve and display machine vision blob data
            List<IMVResults> results = e.Result as List<IMVResults>;

            MBlob BlobSelected = null;
            //if (results != null)
            //{
            //    foreach (IMVResults result in results)
            //    {
            //        if (result is BlobDetectorResults)
            //        {
            //            BlobDetectorResults blobResults = result as BlobDetectorResults;

            //            if (blobResults != null && blobResults.NumBlobs > 0)
            //            {
            //                BlobSelected = blobResults.GetBlob(blobResults.NumBlobs - 1);
            //                //for (int i = 0; i < blobResults.NumBlobs; i++)
            //                //{
            //                //    //todo need to select a blob.  Maybe use largest one closest to tip coordinates?
            //                //    BlobSelected = blobResults.GetBlob(i);
            //                //}
            //            }
            //        }
            //    }
            //}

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

        public void TriggerMode(Camera.TriggerModes TriggerMode)
        {
            if (Cam != null && Cam.IsConnected)
            {
                Cam.TriggerMode = TriggerMode;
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

        private VideoRecorder Recorder;
        private bool RecordingInProgress = false;
        public string VideoRecording(RecordVideoArgs Args)
        {
            Logger.WriteDebug($"Video Recording: In progress: {RecordingInProgress}, New on: {Args.RecordingOn}, automatic: {Args.Automatic}");
            string videoFile = "";
            if (RecordingInProgress != Args.RecordingOn)
            {
                if (Args.RecordingOn)
                {
                    if (Args.Automatic)
                    {
                        // must get file name from control app so it will be in the right folder
                        string VideoInformationFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER, "VideoRecordingInfo.json");
                        var Settings = LayerVideoSettings.Load(VideoInformationFile);
                        videoFile = Settings.FileName;
                    }
                    else
                    {
                        videoFile = Path.Combine(FilePaths.MISC_VIDEO_FOLDER, $"XirisMiscVideo_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}.avi");
                    }

                    Recorder = new VideoRecorder();
                    Recorder.CreateVideo(videoFile, 1280, 1024, 55, (int) Math.Round(1280 * 1024 * 3 * 8 * 55 * 0.015));
                                                                    // BitRate = 1280 (pixels wide) * 1024 (pixels high) * 3 bytes/pixel * 8 bits/byte * 55 frames/sec * factor
                                                                    // factor for WeldStudio modes: "Space Saver" = 0.005, "Balanced" = 0.015, "High Quality" = 0.05
                    RecordingInProgress = true;
                }
                else if (RecordingInProgress)
                {
                    RecordingInProgress = false;                    // Must stop sending frames before we stop recording
                    if (Recorder != null)
                    {
                        Recorder.StopRecording();
                        System.Threading.Tasks.Task.Factory.StartNew(() =>
                        {
                            Thread.Sleep(2000);                     // Allow time for camera to stop sending data
                            Recorder.Dispose();
                            Recorder = null;
                        });
                    }
                }
            }
            return videoFile;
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

                if (Recorder != null)
                {
                    RecordingInProgress = false;
                    Recorder.StopRecording();
                    Recorder.Dispose();
                    Recorder = null;
                }

                // This works OK here because there is minimal processing in 
                // _camera_BufferReady.  In a more involved application, you 
                // will probably want to use camera.BeginStop, see the 
                // MetadataSample project.
                Cam.Stop();
                Cam.Disconnect();
                Cam = null;
            }
        }
        public string Describe()					// Describes this model for use in a log file
        {
            return nameof(XirisCamera);
        }

    }
}

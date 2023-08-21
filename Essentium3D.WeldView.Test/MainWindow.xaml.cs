using Common.GatedEvents;
using Common.Events;
using CommonApp;
using DeviceArduino;
using Essentium3D.WeldView;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using XirisWeldSDK;
using XirisWeldSDK.MV;
using System.Drawing.Imaging;
using System.Diagnostics;
using SharpGL.SceneGraph.Assets;
using SharpGL.SceneGraph;
using System.IO.Ports;


namespace Essentium3D.WeldView.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                _viewModel = new MainViewModel();
                this.DataContext = _viewModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Initialization error: {0}", ex.Message);
            }
        }

        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void BlobFoundHandler(IDescribe Sender, GatedEventBase ThisEvent, object sender, BlobArgs Args)
        {
            if (Args.Blob != null)
            {
                // Convert the image to be compatible with a WPF Image control

                // Update UI using Dispatcher.Invoke()
                Dispatcher.Invoke(() =>
                {
                    System.Drawing.Pen pen = new System.Drawing.Pen(Args.IsLeftCamera ? System.Drawing.Color.Red : System.Drawing.Color.Blue, 2);
                    System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(Args.bitmap);

                    System.Drawing.Rectangle rect = (System.Drawing.Rectangle)Args.Blob.BoundingBox;
                    var bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                    var blobSource = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)(Args.Blob.Contour));

                    if (Args.IsLeftCamera)
                    {
                        LeftBlobArea.Text = Args.Blob.Area.ToString();
                        LeftBlobCompactness.Text = Args.Blob.Area.ToString();
                        LeftBlobCenter.Text = Args.Blob.Cx.ToString() + ", " + Args.Blob.Cy.ToString();
                        LeftBlobEccentricity.Text = Args.Blob.Eccentricity.ToString();
                        LeftBlobEulerNumber.Text = Args.Blob.EulerNumber.ToString();
                        LeftBlobEulerNumber.Text = Args.Blob.EulerNumber.ToString();
                        LeftBlobFeretDiameter0.Text = Args.Blob.FeretDiameter0.ToString();
                        LeftBlobFeretDiameter90.Text = Args.Blob.FeretDiameter90.ToString();
                        LeftBlobFormFactor.Text = Args.Blob.FormFactor.ToString();
                        LeftBlobGrayMean.Text = Args.Blob.GrayMean.ToString();
                        LeftBlobHoleCount.Text = Args.Blob.HoleCount.ToString();
                        LeftBlobPerimeter.Text = Args.Blob.Perimeter.ToString();

                        WPFImageLeft.Source = bitmapSource;
                        WPFImageLeftBlob.Source = blobSource;
                    }
                    else
                    {
                        RightBlobArea.Text = Args.Blob.Area.ToString();
                        RightBlobCompactness.Text = Args.Blob.Area.ToString();
                        RightBlobCenter.Text = Args.Blob.Cx.ToString() + ", " + Args.Blob.Cy.ToString();
                        RightBlobEccentricity.Text = Args.Blob.Eccentricity.ToString();
                        RightBlobEulerNumber.Text = Args.Blob.EulerNumber.ToString();
                        RightBlobEulerNumber.Text = Args.Blob.EulerNumber.ToString();
                        RightBlobFeretDiameter0.Text = Args.Blob.FeretDiameter0.ToString();
                        RightBlobFeretDiameter90.Text = Args.Blob.FeretDiameter90.ToString();
                        RightBlobFormFactor.Text = Args.Blob.FormFactor.ToString();
                        RightBlobGrayMean.Text = Args.Blob.GrayMean.ToString();
                        RightBlobHoleCount.Text = Args.Blob.HoleCount.ToString();
                        RightBlobPerimeter.Text = Args.Blob.Perimeter.ToString();

                        WPFImageRight.Source = bitmapSource;
                        WPFImageRightBlob.Source = blobSource;
                    }

                    g.DrawRectangle(pen, rect);

                    g.Dispose();
                });
            }
        }

        private void ExposureTime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.ExposureTimeGlobal = float.Parse(ExposureTime.Text);
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.ExposureTimeGlobal = float.Parse(ExposureTime.Text);
                }
            }
        }

        private void FrameRateLimitEnable_Checked(object sender, RoutedEventArgs e)
        {
            if (leftCamera != null && leftCamera.IsConnected)
            {
                leftCamera.GSFrameRateLimitEnabled = FrameRateLimitEnable.IsChecked.Value;
            }
            if (rightCamera != null && rightCamera.IsConnected)
            {
                rightCamera.GSFrameRateLimitEnabled = FrameRateLimitEnable.IsChecked.Value;
            }
        }

        private void FrameRateLimit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.GSFrameRateLimit = Convert.ToInt32(FrameRateLimit.Text);
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.GSFrameRateLimit = Convert.ToInt32(FrameRateLimit.Text);
                }
            }
        }

        private void BitDepth_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            if (radioButton == Bpp8)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.PixelDepth = Camera.PixelDepths.Bpp8;
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.PixelDepth = Camera.PixelDepths.Bpp8;
                }
            }
            else if (radioButton == Bpp12)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.PixelDepth = Camera.PixelDepths.Bpp12;
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.PixelDepth = Camera.PixelDepths.Bpp12;
                }
            }
        }

        private void TriggerMode_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            if (radioButton == FixedExposure)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.TriggerMode = Camera.TriggerModes.FixedExposure;
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.TriggerMode = Camera.TriggerModes.FixedExposure;
                }
            }
            else if (radioButton == FreeRunning)
            {
                if (leftCamera != null && leftCamera.IsConnected)
                {
                    leftCamera.TriggerMode = Camera.TriggerModes.FreeRunning;
                }
                if (rightCamera != null && rightCamera.IsConnected)
                {
                    rightCamera.TriggerMode = Camera.TriggerModes.FreeRunning;
                }
            }
        }

        private async void HardwareTriggerFPS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (int.TryParse(HardwareTriggerFPS.Text, out int frequency))
                {
                    HardwareTriggerFPS.BorderBrush = System.Windows.Media.Brushes.Gray;
                    try
                    {
                        await arduinoController.SetFrequency(frequency);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Failed to set frequency: {ex.Message}");
                    }
                }
                else
                {
                    HardwareTriggerFPS.BorderBrush = System.Windows.Media.Brushes.Red;
                }
            }
        }

        private void HardwareTriggerStart_Click(object sender, RoutedEventArgs e)
        {
            arduinoController.StartTrigger();
        }

        private void HardwareTriggerStop_Click(object sender, RoutedEventArgs e)
        {
            arduinoController.StopTrigger();
        }

        private void HardwareTriggerSingle_Click(object sender, RoutedEventArgs e)
        {
            arduinoController.SingleTrigger();
        }

        private void ApplyAOI_Click(object sender, RoutedEventArgs e)
        {
            if (leftCamera != null && leftCamera.IsConnected)
            {
                leftCamera.Stop(); // Stop the camera before changing AOI per API recommendations

                int top = int.Parse(LeftCamAOITop.Text);
                int right = int.Parse(LeftCamAOIRight.Text);
                int bottom = int.Parse(LeftCamAOIBottom.Text);
                int left = int.Parse(LeftCamAOILeft.Text);
                // Rounding up to the nearest multiple of 2 due to SDK requirements when handling 12-bit depths
                left = (int)Math.Ceiling(left / 2.0) * 2;

                leftCamera.AOI = new System.Drawing.Rectangle(left, top, right - left, bottom - top);

                leftCamera.Start(); // Start the camera again
            }
            if (rightCamera != null && rightCamera.IsConnected)
            {
                rightCamera.Stop(); // Stop the camera before changing AOI per API recommendations

                int top = int.Parse(RightCamAOITop.Text);
                int right = int.Parse(RightCamAOIRight.Text);
                int bottom = int.Parse(RightCamAOIBottom.Text);
                int left = int.Parse(RightCamAOILeft.Text);
                // Rounding up to the nearest multiple of 2 due to SDK requirements when handling 12-bit depths
                left = (int)Math.Ceiling(left / 2.0) * 2;

                rightCamera.AOI = new System.Drawing.Rectangle(left, top, right - left, bottom - top);

                rightCamera.Start(); // Start the camera again
            }
        }

        private void BlobProcessAsType_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            if (radioButton == BlobProcessAsRAW)
            {
                if (leftCameraBlobParameters != null)
                {
                    leftCameraBlobParameters.ImageToProcess = MVImageType.Unpacked;
                }
                if (rightCameraBlobParameters != null)
                {
                    rightCameraBlobParameters.ImageToProcess = MVImageType.Unpacked;
                }
            }
            else if (radioButton == BlobProcessAsToneMapped)
            {
                if (leftCameraBlobParameters != null)
                {
                    leftCameraBlobParameters.ImageToProcess = MVImageType.ToneMapped;
                }
                if (rightCameraBlobParameters != null)
                {
                    rightCameraBlobParameters.ImageToProcess = MVImageType.ToneMapped;
                }
            }
        }

        private void LowerThresholdSlider_ValueChanged(object sender, RoutedEventArgs e)
        {
            Slider slider = (Slider)sender;

            if (leftCameraBlobParameters != null)
            {
                leftCameraBlobParameters.LowerThreshold = slider.Value;
            }
            if (rightCameraBlobParameters != null)
            {
                rightCameraBlobParameters.LowerThreshold = slider.Value;
            }
        }

        private void HigherThresholdSlider_ValueChanged(object sender, RoutedEventArgs e)
        {
            Slider slider = (Slider)sender;

            if (leftCameraBlobParameters != null)
            {
                leftCameraBlobParameters.HigherThreshold = slider.Value;
            }
            if (rightCameraBlobParameters != null)
            {
                rightCameraBlobParameters.HigherThreshold = slider.Value;
            }
        }

        /// <summary>
        /// A function to handle cleanup when the form closes.
        /// </summary>
        /// <param name="sender">The form which is being closed.</param>
        /// <param name="e">Arguments describing the form closing event.</param>
        void MainWindow_Closed(object sender, EventArgs e)
        {
            arduinoController.Disconnect();

            //Put your close code here
            if (leftCamera != null)
            {
                // Disconnect from incoming BufferReady events which may want to
                // access the elements on this Form
                leftCamera.BufferReady -= Camera_BufferReady;

                // This works OK here because there is minimal processing in 
                // _camera_BufferReady.  In a more involved application, you 
                // will probably want to use camera.BeginStop, see the 
                // MetadataSample project.
                leftCamera.Stop();
                leftCamera.Disconnect();
            }

            if (rightCamera != null)
            {
                // Disconnect from incoming BufferReady events which may want to
                // access the elements on this Form
                rightCamera.BufferReady -= Camera_BufferReady;

                // This works OK here because there is minimal processing in 
                // _camera_BufferReady.  In a more involved application, you 
                // will probably want to use camera.BeginStop, see the 
                // MetadataSample project.
                rightCamera.Stop();
                rightCamera.Disconnect();
            }
        }
    }
}

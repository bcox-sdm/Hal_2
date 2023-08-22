using Common.GatedEvents;
using Common.Events;
using CommonApp;
using CommonApp.Events;
using System;
using System.Windows;
using System.Drawing;
using System.Collections.Generic;

namespace Essentium3D.WeldView.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDescribe
    {
        private InitEventProcessor MachineMaker;

        private MainViewModel _viewModel;

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
                MachineMaker = new InitEventProcessor("Main Window", EventContainers);

                _viewModel = new MainViewModel();
                this.DataContext = _viewModel;

                MachineMaker.DoSoftInit();
                Application.Current.Exit += OnApplicationExit;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Initialization error: {0}", ex.Message);
            }
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            MachineMaker.Shutdown(true);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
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

        private void HardwareTriggerStart_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HardwareTriggerStart, new BoolArgs() { B = true}));
        }

        private void HardwareTriggerStop_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HardwareTriggerStart, new BoolArgs() { B = false}));
        }

        private void HardwareTriggerSingle_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HardwareTriggerSingle, new BoolArgs() { B = false}));
        }

        private void ApplyAOI_Click(object sender, RoutedEventArgs e)
        {
            int top = int.Parse(LeftCamAOITop.Text);
            int right = int.Parse(LeftCamAOIRight.Text);
            int bottom = int.Parse(LeftCamAOIBottom.Text);
            int left = int.Parse(LeftCamAOILeft.Text);
            // Rounding up to the nearest multiple of 2 due to SDK requirements when handling 12-bit depths
            left = (int)Math.Ceiling(left / 2.0) * 2;
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.LeftAOI, new AOIArgs(top, right, bottom, left)));

            top = int.Parse(RightCamAOITop.Text);
            right = int.Parse(RightCamAOIRight.Text);
            bottom = int.Parse(RightCamAOIBottom.Text);
            left = int.Parse(RightCamAOILeft.Text);
            // Rounding up to the nearest multiple of 2 due to SDK requirements when handling 12-bit depths
            left = (int)Math.Ceiling(left / 2.0) * 2;
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.RightAOI, new AOIArgs(top, right, bottom, left)));
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return "WeldViewTest"; }

        #endregion
    }
}

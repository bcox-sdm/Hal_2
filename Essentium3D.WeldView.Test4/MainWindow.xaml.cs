using Common.GatedEvents;
using Common.Events;
using CommonApp;
using CommonApp.Events;
using System;
using System.Windows;
using System.Drawing;
using System.Collections.Generic;
using XirisWeldSDK;
using XirisWeldSDK.MV;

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

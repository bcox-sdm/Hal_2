using Common;
using Common.GatedEvents;
using Common.Events;
using CommonApp;
using CommonApp.Events;
using Essentium3D.XirisCameraLaserControl;
using System;
using System.Windows;
using System.Collections.Generic;


namespace Essentium3D.WeldView.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDescribe
    {
        public readonly string _configFilePath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";

        private InitEventProcessor MachineMaker;

        private MainViewModel _viewModel;
        private WeldView4 WView;
        private LaserControl LaserControl;

        public MainWindow()
        {
            try
            {
                Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

                InitializeComponent();

                var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
                MachineMaker = new InitEventProcessor("Main Window", EventContainers);

                _viewModel = new MainViewModel();

                var CameraConfig = CameraSettings.Load($"{_featuresPath}{FileNames.CAMERA_CONFIG}");
                WView = new WeldView4(CameraConfig);

                LaserControl = new LaserControl($"{_configFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.MESSENGER_101}");

                DataContext = _viewModel;
                
                MachineMaker.DoSoftInit();

                CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.Connect));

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

        private void TriggerStart_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerStart, new BoolArgs() { B = true}));
        }

        private void TriggerStop_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerStart, new BoolArgs() { B = false}));
        }

        private void TriggerSingle_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerSingle, new BoolArgs() { B = false}));
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.SaveCameraSettings));
        }

        #region IDescribe

        public string Describe(string Preface = "") { return "WeldViewTest"; }

        #endregion
    }
}

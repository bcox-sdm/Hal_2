using Common;
using Common.GatedEvents;
using Common.Events;
using CommonApp;
using CommonApp.Events;
using MeasurePart.BaumerOM20;
using MeasurePart.BLTouch;
using Model_Controller_Agito;
using Model_gRPC_Event_Bridge;
using Model_Oxygen_NtronSTX01;
using System;
using System.Collections.Generic;
using System.Windows;
using System.IO;
using System.Threading;
using DeD.Model_Toolhead;
using DeD.Model_BuildControl;
using DeD.Model_Laser_Nuburo;
using Device_Controller_Agito.Events;

namespace Essentium3D.DeD.API
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDescribe
    {
        public readonly string _configFilePath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER_NEW}";
        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER_NEW}{FilePathCommon.FEATURES_FOLDER}";
        
        private InitEventProcessor MachineMaker;
        public static gRPCEventBridge Bridge;
        private MeasurePart_BLTouch BLTouch;
        private MeasurePart_Baumer Baumer;
        private ControllerAgito Controller;
        private Toolhead Toolhead;
        private BuildControl BuildControl;
        private AgitoNuburoLaser Laser;
        private OxygenNtronSTX01 LowLevelO2Sensor;

        public MainWindow()
        {
            try
            {
                Common.Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

                InitializeComponent();

                var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents), typeof(AgitoEvents) };
                MachineMaker = new InitEventProcessor("DeD API", EventContainers);

                // Load models here (hard code for now, Convert to config file later)

                var ConfigFile = Path.Combine(_configFilePath, "EventBridge-DedAPI.json");

                Bridge = new gRPCEventBridge("DedAPI", EventContainers, typeof(EventIDs), ConfigFile);

                ProductSettings ProductDef = ProductSettings.Load($"{_configFilePath}{FileNames.PRODUCT_SETTINGS}").Save();

                CommonEvents.IsDebugLogging = ProductDef.IsDebugLogging;

                switch (ProductDef.PartHeightSensor)
                {
                    case ProductSettings.PartHeightSensors.BaumerOM20:
                        Baumer = new MeasurePart_Baumer("Baumer", $"{_featuresPath}{FileNames.BAUMER}");
                        break;
                    case ProductSettings.PartHeightSensors.BLTouch:
                        BLTouch = new MeasurePart_BLTouch("BLTouch", $"{_featuresPath}{FileNames.BLTOUCH}");
                        break;
                    default:
                        throw new NotImplementedException("Product height sensor specified not recognized");
                }
                Controller = new ControllerAgito("Controller101", $"{_configFilePath}Controller101.json");
                Toolhead = new Toolhead("Toolhead", $"{_configFilePath}Toolhead.json");
                BuildControl = new BuildControl("BuildControl", $"{_configFilePath}BuildControl.json");
                Laser = new AgitoNuburoLaser("Laser", $"{_configFilePath}AgitoNuburoLaser.json");
                if (ProductDef.LowLevelO2SensorPresent)
                    LowLevelO2Sensor = new OxygenNtronSTX01(ModelNames.OxygenStx01, $"{_configFilePath}OxygenStx01");

                GatedEventBase.Subscribe(CommonEvents.TerminateMachine, TerminateMachineHandler);

                MachineMaker.DoSoftInit();

                Application.Current.Exit += OnApplicationExit;
                this.Hide();
            }
            catch (Exception ex)
            {
                Logger.WriteError($"Initialization error: {ex.Message}");
                Console.WriteLine("Initialization error: {0}", ex.Message);
            }
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            MachineMaker.Shutdown(false);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
        }

        protected void TerminateMachineHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"TerminateMachineHandler, Sender: {Sender.Describe()}");
            Thread thread = new Thread(() =>                        // Must start shutdown sequence on new thread so gui can continue to shut down
            {
                MachineMaker.Shutdown(false);
                Dispatcher.Invoke(() =>
                {
                    Application.Current.Exit -= OnApplicationExit;  // Remove handler to exit when asked to.  We are already shut down
                    Application.Current.Shutdown();
                });
            });
            thread.Name = "Terminating";
            thread.Start();                                         // Wait for event queue to empty and processor threads to complete
        }

        public string Describe()					// Describes this model for use in a log file
        {
            return "DeDAPI";
        }
    }
}

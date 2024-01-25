using Common;
using Common.GatedEvents;
using Common.Events;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.Models;
using MeasurePart.BaumerOM20;
using MeasurePart.BaumerOm20.Settings;
using MeasurePart.BLTouch;
using MeasurePart.BLTouch.Settings;
using Model_Controller_Agito;
using Model_gRPC_Event_Bridge;
using System;
using System.Collections.Generic;
using System.Windows;
using System.IO;
using System.Threading;
using DeD.Model_Toolhead;
using DeD.Model_BuildControl;
using Device_Controller_Agito.Events;

namespace Essentium3D.DeD.API
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDescribe
    {
        public readonly string _configFilePath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";
        
        private InitEventProcessor MachineMaker;
        public static gRPCEventBridge Bridge;
        private readonly DeDProduct _product;
        private MeasurePart_BLTouch BLTouch;
        private MeasurePart_Baumer Baumer;
        private ControllerAgito Controller;
        private Toolhead Toolhead;
        private BuildControl BuildControl;

        public MainWindow()
        {
            try
            {
                Common.Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

                InitializeComponent();

                var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents), typeof(AgitoEvents) };
                MachineMaker = new InitEventProcessor("Main Window", EventContainers);

                // Load models here (hard code for now, Convert to config file later)

                //_product = new DeDProduct();                        // Note that this currently initializes the event processor.
                                                                    // Since this is really a model, it should not do this; it should be done here.
                                                                    // However, we need to change the base classes of 240 and 280 to change this, so wait for now.
                var ConfigFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER, "EventBridge-DedAPI.json");
               
                Bridge = new gRPCEventBridge("DedAPI", EventContainers, typeof(EventIDs), ConfigFile);               

                ProductSettings ProductDef = ProductSettings.Load($"{_configFilePath}{FileNames.PRODUCT_SETTINGS}").Backup().Save();

                CommonEvents.IsDebugLogging = ProductDef.IsDebugLogging;

                switch (ProductDef.PartHeightSensor)
                {
                    case ProductSettings.PartHeightSensors.BaumerOM20:
                        BaumerOM20Settings baumerSettings = BaumerOM20Settings.Load($"{_featuresPath}{FileNames.BAUMER}").Backup().Save();
                        Baumer = new MeasurePart_Baumer(baumerSettings);
                        break;
                    case ProductSettings.PartHeightSensors.BLTouch:
                        BLTouchSettings bLTouchSettings = BLTouchSettings.Load($"{_featuresPath}{FileNames.BLTOUCH}").Backup().Save();
                        BLTouch = new MeasurePart_BLTouch(bLTouchSettings);
                        break;
                    default:
                        throw new NotImplementedException("Product height sensor specified not recognized");
                }
                Controller = new ControllerAgito("Controller101", $"{_configFilePath}Controller101.json");
                Toolhead = new Toolhead("Toolead", $"{_configFilePath}Toolhead.json");
                BuildControl = new BuildControl("BuildControl", $"{_configFilePath}BuildControl.json");

                GatedEventBase.Subscribe(CommonEvents.SoftInitComplete, SoftInitCompleteHandler);

                MachineMaker.DoSoftInit();
                
                Application.Current.Exit += OnApplicationExit;
            }
            catch (Exception ex)
            {
                Logger.WriteError($"Initialization error: {ex.Message}");
                Console.WriteLine("Initialization error: {0}", ex.Message);
            }
        }

        private void SoftInitCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Thread.Sleep(1000);
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.PwmBlower2Enabled, new BoolArgs() { B = true }));  // bdc test
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            _product.MachineMaker.Shutdown(true);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
        }

        public string Describe(string Preface = "")					// Describes this model for use in a log file
        {
            return "DeDHMI";
        }
    }
}

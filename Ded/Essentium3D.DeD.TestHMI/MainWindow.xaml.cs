using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Model_gRPC_Event_Bridge;                                      // todo convert to service instead of referencing directly here
using System.IO;
using System.Windows;

namespace Essentium3D.DeD.TestHMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // TestHMI Main window

        private InitEventProcessor MachineMaker;                    // todo convert to service instead of referencing directly here
        public gRPCEventBridge Bridge;                              // todo convert to service instead of referencing directly here

        public MainWindow()
        {
            Common.Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

            InitializeComponent();
            var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            MachineMaker = new InitEventProcessor("Main Window", EventContainers);

            var ConfigFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER, "EventBridge-TestHMI.json");
            Bridge = new gRPCEventBridge("TestHMI", EventContainers, typeof(EventIDs), ConfigFile);

            //DataContext = MainViewModel;

            MachineMaker.DoSoftInit();
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(Bridge, CommonEvents.PwmBlower1Enabled, new BoolArgs() { B = true }));  // bdc test
            Application.Current.Exit += OnApplicationExit;
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            MachineMaker.Shutdown(true);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
        }

    }
}
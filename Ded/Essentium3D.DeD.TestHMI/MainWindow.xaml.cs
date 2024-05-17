using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
using Model_gRPC_Event_Bridge;  
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace Essentium3D.DeD.TestHMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDescribe
    {
        // TestHMI Main window
        private readonly Navigation.NavigationServiceEx navigationServiceEx;
        private bool _allowDirectNavigation = false;
        private NavigatingCancelEventArgs _navArgs = null;

        private Duration _duration = new Duration(TimeSpan.FromSeconds(.2));
        private double _oldHeight = 0;

        private InitEventProcessor MachineMaker;
        public gRPCEventBridge Bridge;

        public MainWindow()
        {
            Common.Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

            InitializeComponent();
            var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            MachineMaker = new InitEventProcessor("Main Window", EventContainers);

            var ConfigFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER_NEW, "EventBridge-TestHMI.json");
            Bridge = new gRPCEventBridge("BridgeHMI", EventContainers, typeof(EventIDs), ConfigFile);

            GatedEventBase.Subscribe(CommonEvents.SoftInitComplete, SoftInitCompleteHandler);

            ViewModelStorage.MainViewModel = new MainViewModel();
            DataContext = ViewModelStorage.MainViewModel;

            MachineMaker.DoSoftInit();
            Application.Current.Exit += OnApplicationExit;
        }

        private void SoftInitCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.GUIReady, null));
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabControl control = sender as TabControl;
            if (control.SelectedItem != null) // bdc added test
            {
                string uri = (control.SelectedItem as TabItem).Tag.ToString();
                frm_MainViewNavigator.Navigate(new Uri(uri, UriKind.RelativeOrAbsolute));
            }
        }

        private void frm_MainViewNavigator_Navigating(object sender, NavigatingCancelEventArgs e)
        {
            if (Content != null && !_allowDirectNavigation)
            {
                e.Cancel = true;

                _navArgs = e;
                _oldHeight = 881;

                DoubleAnimation animation0 = new DoubleAnimation();
                animation0.From = frm_MainViewNavigator.ActualHeight;
                animation0.To = 0;
                animation0.Duration = _duration;
                animation0.Completed += SlideCompleted;
                frm_MainViewNavigator.BeginAnimation(HeightProperty, animation0);
            }
            _allowDirectNavigation = false;
        }

        public string Describe()					// Describes this model for use in a log file
        {
            return "TestHMI";
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            MachineMaker.Shutdown(true);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
        }

        private void SlideCompleted(object sender, EventArgs e)
        {

            _allowDirectNavigation = true;
            switch (_navArgs.NavigationMode)
            {
                case NavigationMode.New:
                    if (_navArgs.Uri == null)
                        frm_MainViewNavigator.Navigate(_navArgs.Content);
                    else
                        frm_MainViewNavigator.Navigate(_navArgs.Uri);
                    break;
                case NavigationMode.Back:
                    frm_MainViewNavigator.GoBack();
                    break;
                case NavigationMode.Forward:
                    frm_MainViewNavigator.GoForward();
                    break;
                case NavigationMode.Refresh:
                    frm_MainViewNavigator.Refresh();
                    break;
            }

            Dispatcher.BeginInvoke(DispatcherPriority.Loaded,
                (ThreadStart)delegate ()
                {
                    DoubleAnimation animation0 = new DoubleAnimation();
                    animation0.From = 0;
                    animation0.To = _oldHeight;
                    animation0.Duration = _duration;
                    frm_MainViewNavigator.BeginAnimation(HeightProperty, animation0);
                });
        }

        private void Abort_Click(object sender, RoutedEventArgs e)
        {
            Logger.WriteDebug("User hit Abort button");
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs(true)));
        }
    }
}
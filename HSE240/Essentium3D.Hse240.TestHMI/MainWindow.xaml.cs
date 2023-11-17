using AutoMapper;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using Essentium3D.Hse240.TestHMI.Profiles;
using Essentium3D.Hse240.TestHMI.ViewModels;
using MahApps.Metro.Controls;
using MenuItem = Essentium3D.Hse240.TestHMI.ViewModels.MenuItem;
using Model_gRPC_Event_Bridge;                                      // todo convert to service instead of referencing directly here
using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace Essentium3D.Hse240.TestHMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Navigation.NavigationServiceEx navigationServiceEx;

        private InitEventProcessor MachineMaker;                    // todo convert to service instead of referencing directly here
        public gRPCEventBridge Bridge;                              // todo convert to service instead of referencing directly here
        private bool _allowDirectNavigation = false;
        private NavigatingCancelEventArgs _navArgs = null;
        private Duration _duration = new Duration(TimeSpan.FromSeconds(.2));
        private double _oldHeight = 0;

        public MainWindow()
        {
            Common.Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

            this.InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.Manual;
            this.Top = 0;
            this.Left = 0;

            /*this.navigationServiceEx = new Navigation.NavigationServiceEx();
            this.navigationServiceEx.Navigated += this.NavigationServiceEx_OnNavigated;
           // this.HamburgerMenuControl.Content = this.navigationServiceEx.Frame;


            // Navigate to the home page.
            this.Loaded += (sender, args) => this.navigationServiceEx.Navigate(new Uri("Views/InitializingPage.xaml", UriKind.RelativeOrAbsolute));*/

            var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            MachineMaker = new InitEventProcessor("Main Window", EventContainers);

            Bridge = new gRPCEventBridge("TestHMI", EventContainers, typeof(EventIDs));
            ViewModelStorage.MainViewModel = new MainViewModel(new DialogHostEncapsulate(), Application.Current.Resources, createMapper(), Bridge);
            ViewModelStorage.MainViewModel.navigationServiceEx = this.frm_MainViewNavigator;
            this.DataContext = ViewModelStorage.MainViewModel;
            
            MachineMaker.DoSoftInit();
            Application.Current.Exit += OnApplicationExit;
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            MachineMaker.Shutdown(true);
            Application.Current.Exit -= OnApplicationExit;          // Handling is static, must remove handler or it will continue to consume memory
        }

        private IMapper createMapper() {
            var configuration = new MapperConfiguration(cfg => {
                cfg.AddProfile<PrinterConfigurationProfile>();
            });
            return configuration.CreateMapper();
        }

        private void HamburgerMenuControl_OnItemInvoked(object sender, HamburgerMenuItemInvokedEventArgs e)
        {
            if (e.InvokedItem is MenuItem menuItem && menuItem.IsNavigation)
            {
                this.navigationServiceEx.Navigate(menuItem.NavigationDestination);
            }
        }

        private void NavigationServiceEx_OnNavigated(object sender, NavigationEventArgs e)
        {
            // select the menu item
          /*  this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedItemProperty,
                this.HamburgerMenuControl.Items
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));
            this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedOptionsItemProperty,
                this.HamburgerMenuControl
                    .OptionsItems
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));*/

            // or when using the NavigationType on menu item
            // this.HamburgerMenuControl.SelectedItem = this.HamburgerMenuControl
            //                                              .Items
            //                                              .OfType<MenuItem>()
            //                                              .FirstOrDefault(x => x.NavigationType == e.Content?.GetType());
            // this.HamburgerMenuControl.SelectedOptionsItem = this.HamburgerMenuControl
            //                                                     .OptionsItems
            //                                                     .OfType<MenuItem>()
            //                                                     .FirstOrDefault(x => x.NavigationType == e.Content?.GetType());

            // update back button
           // this.GoBackButton.SetCurrentValue(VisibilityProperty, this.navigationServiceEx.CanGoBack ? Visibility.Visible : Visibility.Collapsed);
        }

        private void GoBack_OnClick(object sender, RoutedEventArgs e)
        {
            this.navigationServiceEx.GoBack();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabControl control = sender as TabControl;
            string uri = (control.SelectedItem as TabItem).Tag.ToString();
            frm_MainViewNavigator.Navigate(new Uri(uri, UriKind.RelativeOrAbsolute));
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
    }
}

using Essentium3D.Hse240.TestHMI.Views;
using System;
using System.Collections.Generic;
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
using Essentium3D.Agito.Domain.Utilities;
using Model_Event_Bridge;           // todo convert to service instead of referencing directly here

using MahApps.Metro.Controls;

using MenuItem = Essentium3D.Hse240.TestHMI.ViewModels.MenuItem;
using Essentium3D.Hse240.TestHMI.ViewModels;
using MahApps.Metro.Controls.Dialogs;
using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;

namespace Essentium3D.Hse240.TestHMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow, IDescribe
    {
        private readonly Navigation.NavigationServiceEx navigationServiceEx;
        private EventBridge Bridge;
        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        private static InitEventProcessor initEventProcessor;

        public MainWindow()
        {
            _log = log4net.LogManager.GetLogger(Name);
            this.InitializeComponent();

            this.navigationServiceEx = new Navigation.NavigationServiceEx();
            this.navigationServiceEx.Navigated += this.NavigationServiceEx_OnNavigated;
            this.HamburgerMenuControl.Content = this.navigationServiceEx.Frame;

            initEventProcessor = new InitEventProcessor();          // Use temporarily until event processor set up as a service

            Bridge = new EventBridge("TestHMI");
            Bridge.RestoreSettings();

            initEventProcessor.DoSoftInit();

            // Navigate to the home page.
            this.Loaded += (sender, args) => this.navigationServiceEx.Navigate(new Uri("Views/InitializingPage.xaml", UriKind.RelativeOrAbsolute));
            ViewModelStorage.MainViewModel = new MainViewModel(DialogCoordinator.Instance,Application.Current.Resources);
            ViewModelStorage.MainViewModel.navigationServiceEx = navigationServiceEx;
            this.DataContext = ViewModelStorage.MainViewModel;
        }

        public string Describe(string Preface = "") { return Preface + "MainWindow"; }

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
            this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedItemProperty,
                this.HamburgerMenuControl.Items
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));
            this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedOptionsItemProperty,
                this.HamburgerMenuControl
                    .OptionsItems
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));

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
    }
}

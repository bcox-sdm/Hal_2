using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hse240.TestHMI.ViewModels;
using System.Runtime.CompilerServices;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Essentium3D.Hse240.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for RecoveryPage.xaml
    /// </summary>
    public partial class RecoveryPage : Page, IDescribe
    {
        public RecoveryPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
        }

        private void ResetEventLatchButton_Click(object sender, RoutedEventArgs e)
        {
            //CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.ResetEventLatch));
        }

        #region IDescribe

        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return typeof(RecoveryPage).Name;
        }

        #endregion IDescribe
    }
}


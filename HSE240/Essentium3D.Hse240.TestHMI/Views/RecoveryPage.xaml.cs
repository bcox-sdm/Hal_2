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
    public partial class RecoveryPage : Page
    {
        public RecoveryPage()
        {
            InitializeComponent();
            this.DataContext = ViewModelStorage.MainViewModel;
        }
    }
}


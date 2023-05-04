using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Essentium3D.Hse240.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for SplashScreen.xaml
    /// </summary>
    public partial class SplashScreen : Window
    {
        private readonly SynchronizationContext _syncContext = SynchronizationContext.Current;

        public SplashScreen()
        {
            InitializeComponent();
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            Task.Run(async () => {

                bool continueWaitingAPI = true;
                while (continueWaitingAPI)
                {
                    HttpClient httpClient = new HttpClient();
                    try
                    {
                        var result = await httpClient.GetAsync("http://localhost:6204/");
                        continueWaitingAPI = false;
                    }
                    catch (Exception ex) { 
                    }
                    System.Threading.Thread.Sleep(100);
                }
                _syncContext.Post(delegate
                {
                    MainWindow mainWindow = new MainWindow();
                    Close();
                    mainWindow.ShowDialog();
                },null);

            });
        }

       
    }
}

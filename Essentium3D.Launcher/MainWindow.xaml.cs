using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

namespace Essentium3D.Launcher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly string folderPath240API;
        private readonly string folderPath240HMI;
        private readonly string folderPathOldHMI;
        public MainWindow()
        {
            InitializeComponent();
            var builder = new ConfigurationBuilder()
                         .SetBasePath(Directory.GetCurrentDirectory())
                         .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfigurationRoot configuration = builder.Build();



            folderPath240API = Environment.GetEnvironmentVariable("Essentium3D_HSE240_API");
            folderPath240HMI = Environment.GetEnvironmentVariable("Essentium3D_HSE240_HMI_2");
            folderPathOldHMI = Environment.GetEnvironmentVariable("Essentium3D_HSE240_HMI_1");
//#if DEBUG
//            string path = System.IO.Path.GetDirectoryName(typeof(MainWindow).Assembly.Location) + "\\..\\..\\..\\..";
//            folderPath240API = $"{path}\\HSE240\\Essentium3D.Hse240.API\\bin\\Debug\\net6.0\\";
//            folderPath240HMI = $"{path}\\HSE240\\Essentium3D.Hse240.TestHMI\\bin\\Debug\\net6.0-windows\\";
//            folderPathOldHMI = $"{path}\\Essentium3D.AgitoHMI\\Essentium3D.AgitoHMI\\bin\\Debug\\net6.0-windows\\";
//#endif
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ProcessStartInfo processStartInfoAPI = new ProcessStartInfo();
            processStartInfoAPI.FileName = $"{folderPath240API}\\Essentium3D.Hse240.API.exe";
            processStartInfoAPI.UseShellExecute = true;
            
            processStartInfoAPI.WorkingDirectory = folderPath240API;
            Process.Start(processStartInfoAPI);



            ProcessStartInfo processStartInfoHMI = new ProcessStartInfo();
            processStartInfoHMI.FileName = $"{folderPath240HMI}\\Essentium3D.Hse240.TestHMI.exe";
            processStartInfoHMI.WorkingDirectory = folderPath240HMI;
            Process.Start(processStartInfoHMI);
            
            this.Close();
        }

        private void btnHmi1_Click(object sender, RoutedEventArgs e)
        {
            ProcessStartInfo processStartAgitoHMI = new ProcessStartInfo();
            processStartAgitoHMI.FileName = $"{folderPathOldHMI}\\Essentium3D.AgitoHMI.exe";
            processStartAgitoHMI.WorkingDirectory = folderPathOldHMI;
            Process.Start(processStartAgitoHMI);

            this.Close();
        }
    }
}

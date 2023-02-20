using Essentium3D.DesktopApps.Domain;
using Grpc.Core;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties

        #endregion

        #region Commands
        private ICommand _InitializeViewModelCommand;
        public ICommand InitializeViewModelCommand
        {
            get { return _InitializeViewModelCommand ?? (_InitializeViewModelCommand = new DelegateCommand(p => Connect(), o => true)); }
        }

        private readonly DelegateCommand _testCommand;
        public ICommand TestCommand => _testCommand;

        private void OnTestCommand(object obj)
        {
            MessageBox.Show("Testing Delegate Command", "Testing Command Succesfull", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        #endregion

        #region Methods
        public void Connect()
        {

            Task.Run(async () =>
            {
                try
                {
                    var result = await _startupPrinterServiceClient.ConnectAsync(new Google.Protobuf.WellKnownTypes.Empty());
                    var versions = await _generalServiceClient.GetVersionAsync(new Google.Protobuf.WellKnownTypes.Empty());
                    Versions = JsonSerializer.Serialize(versions);

                }
                catch (RpcException ex)
                {
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                    switch (essentiumCode)
                    {
                        case 70001:
                            MessageBox.Show("You already connect to the printer for that reason you cant connect again");
                            break;
                        case 70002:
                            await ContinueConnecting();
                            break;
                        default:
                            ProcessRpcExceptionsGlobal(ex);
                            break;
                    }

                }

            });
        }

        private async Task ContinueConnecting()
        {
            try
            {
                var resultMessage = MessageBox.Show("The last session ended with errors, do you want to go to Maintenance before continue preparing the printer?", "Previos Session closed not properly", MessageBoxButton.YesNo);
                if (resultMessage == MessageBoxResult.No)
                {
                    var resultConnecting = await _startupPrinterServiceClient.ContinueConnectingAsync(new Google.Protobuf.WellKnownTypes.Empty());
                    return;
                }
            }
            catch (RpcException ex)
            {
                ProcessRpcExceptionsGlobal(ex);
            }
        }

        private void ProcessRpcExceptionsGlobal(RpcException ex)
        {
            var essentiumCode = ex.Trailers.Where(d => d.Key == "EssentiumCode").Select(D => int.Parse(D.Value)).FirstOrDefault();
            switch (essentiumCode)
            {
                default:
                    MessageBox.Show("Please contact Essentium Support");
                    break;
            }

        }

        private void CantConnectAlreadyConnect() { }

        private void CantConnectErrorPreviousSession() { }

        #endregion Methods


    }
}

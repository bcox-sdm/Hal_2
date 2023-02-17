using Essentium3D.DesktopApps.Domain;
using Grpc.Core;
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
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "EssentiumCode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                    switch (essentiumCode)
                    {
                        case 70001:
                            //TODO : DIsplay error
                            break;
                        case 70002:
                            //TODO : DIsplay error and confirmation
                            break;
                    }

                }
                
            });

        }
        private void CantConnectAlreadyConnect() { }

        private void CantConnectErrorPreviousSession() { }

        #endregion Methods


    }
}

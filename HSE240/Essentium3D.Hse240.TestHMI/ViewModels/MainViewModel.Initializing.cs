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
using System.Windows.Controls;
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


        private ICommand _GoToMaintenanceCommand;
        public ICommand GoToMaintenanceCommand
        {
            get { return _GoToMaintenanceCommand ?? (_GoToMaintenanceCommand = new DelegateCommand(async p => await GoToMaintenance(), o => true)); }
        }

        private ICommand _ContinueConnectingCommand;
        public ICommand ContinueConnectingCommand
        {
            get { return _ContinueConnectingCommand ?? (_ContinueConnectingCommand = new DelegateCommand(async p => await ContinueConnecting(), o => true)); }
        }

        private ICommand _ContinueConnectingOnErrorCommand;
        public ICommand ContinueConnectingOnErrorCommand
        {
            get { return _ContinueConnectingOnErrorCommand ?? (_ContinueConnectingOnErrorCommand = new DelegateCommand(async p => await ContinueConnectingOnError(), o => true)); }
        }

        private readonly DelegateCommand _testCommand;
        public ICommand TestCommand => _testCommand;

        private void OnTestCommand(object obj)
        {
            MessageBox.Show("Testing Delegate Command", "Testing Command Succesfull", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        #endregion

        #region Methods

        public async Task ConnectAsync() 
        {
            try
            {
                var result = await _startupPrinterServiceClient.ConnectAsync(new Google.Protobuf.WellKnownTypes.Empty());
                var versions = await _generalServiceClient.GetVersionAsync(new Google.Protobuf.WellKnownTypes.Empty());
                Versions = JsonSerializer.Serialize(versions, options: new JsonSerializerOptions() { WriteIndented = true});
            }
            catch (RpcException ex)
            {
                SafetyStatus = _generalServiceClient.GetIOBoardStatus(new Google.Protobuf.WellKnownTypes.Empty()).SafetyChecks.ToString();
                var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                switch (essentiumCode)
                {
                    case 70001:
                        await _dialogCoordinator.ShowMessageAsync(this, "Error", "You already connect to the printer for that reason you cant connect again");
                        break;
                    case 70002:
                        await ShowDialogContinueConnecting();
                        break;
                    default:
                        await ProcessRpcExceptionsGlobal(ex);
                        break;
                }

            }

        }
        public void Connect()
        {

            Task.Run(async () =>
            {
                await ConnectAsync();
            });
        }

        private UserControl _dialogPreviousSessionContent;
        private CustomDialog _dialogPreviousSession;
        private async Task ShowDialogContinueConnecting()
        {
            await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogPreviousSession);
        }
        private async Task ContinueConnecting()
        {
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreviousSession);
            try
            {
                var resultConnecting = await _startupPrinterServiceClient.ContinueConnectingAsync(new Google.Protobuf.WellKnownTypes.Empty());
                return;
            }
            catch (RpcException ex)
            {
                await ProcessRpcExceptionsGlobal(ex);
            }
        }

        public async Task ContinueConnectingOnError()
        {
            try
            {
                switch (StatusId)
                {
                    case Internal.Domain.Enums.MainState.DISCONNECTED:
                    case Internal.Domain.Enums.MainState.INITIALIZING:
                        {
                            await ConnectAsync();
                            break;
                        }
                    case Internal.Domain.Enums.MainState.ENABLING:
                        {
                            await _startupPrinterServiceClient.ContinueConnectingAsync(new Google.Protobuf.WellKnownTypes.Empty());
                            break;
                        }
                    case Internal.Domain.Enums.MainState.COMMUTATING:
                        {
                            await _startupPrinterServiceClient.CommuteAsync(new API.gRPC.AutomaticProcessDecisions() { GoToStandBy = false });
                            break;
                        }
                    case Internal.Domain.Enums.MainState.HOMING:
                        {
                            await _startupPrinterServiceClient.HomeAsync(new Google.Protobuf.WellKnownTypes.Empty());
                            break;
                        }
                }
            }
            catch (RpcException ex)
            {
                await ProcessRpcExceptionsGlobal(ex);
            }
        }

        private async Task GoToMaintenance()
        {
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreviousSession);
            this.navigationServiceEx.Navigate(new Uri("Views/MaintenancePage.xaml", UriKind.RelativeOrAbsolute));
            try
            {
                await _maintenanceServiceClient.EnterAsync(new API.gRPC.EnterMode() { Mode = API.gRPC.MaintenanceModesEnum.General });
            }
            catch (RpcException ex)
            {
                await ProcessRpcExceptionsGlobal(ex);
            }

        }


        private async Task ProcessRpcExceptionsGlobal(RpcException ex)
        {
            var essentiumCode = ex.Trailers.Where(d => d.Key == "EssentiumCode").Select(D => int.Parse(D.Value)).FirstOrDefault();
            switch (essentiumCode)
            {
                default:
                    await _dialogCoordinator.ShowMessageAsync(this, "Error", "Please contact Essentium Support");
                    break;
            }

        }

        private void CantConnectAlreadyConnect() { }

        private void CantConnectErrorPreviousSession() { }

        #endregion Methods


    }
}

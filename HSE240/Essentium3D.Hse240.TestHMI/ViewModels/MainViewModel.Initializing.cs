using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Internal.Domain.Model.DTO;
using Grpc.Core;
using MahApps.Metro.Controls.Dialogs;
using MaterialDesignThemes.Wpf;
using NLog.LayoutRenderers.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static Essentium3D.Hse240.API.gRPC.GeneralService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties

        private PrinterMaterialSetupConfigurationLocalModel _PrinterMaterialSetupConfiguration;
        public PrinterMaterialSetupConfigurationLocalModel PrinterMaterialSetupConfiguration
        {
            get => _PrinterMaterialSetupConfiguration;
            set => SetProperty(ref _PrinterMaterialSetupConfiguration, value);
        }
        private string _PrinterMaterialSetupConfigurationErrorMessage;
        public string PrinterMaterialSetupConfigurationErrorMessage
        {
            get => _PrinterMaterialSetupConfigurationErrorMessage;
            set => SetProperty(ref _PrinterMaterialSetupConfigurationErrorMessage, value);
        }


        #endregion

        #region Commands
        private ICommand _InitializeViewModelCommand;
        public ICommand InitializeViewModelCommand
        {
            get { return _InitializeViewModelCommand ?? (_InitializeViewModelCommand = new DelegateCommand(async p => await IntialExecution(), o => true)); }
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
            get
            {
                return _ContinueConnectingOnErrorCommand ?? (_ContinueConnectingOnErrorCommand = new DelegateCommand(async p =>
                {

                    await ContinueConnectingOnError();
                }, o => true));
            }
        }


        private readonly DelegateCommand _testCommand;
        public ICommand TestCommand => _testCommand;

        private void OnTestCommand(object obj)
        {
            MessageBox.Show("Testing Delegate Command", "Testing Command Succesfull", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ConfigureInitializingCommands()
        {
            _SetPrinterMaterialSetupConfiguration = new DelegateCommand(async p => await SavePrinterMaterialSetupConfiguration(p), (object o) => true);

        }

        public ICommand SetPrinterMaterialSetupConfiguration => _SetPrinterMaterialSetupConfiguration;
        private DelegateCommand _SetPrinterMaterialSetupConfiguration;

        #endregion

        #region Dialogs
        private void ConfigureInitializingDialogs()
        {
            _dialogPrinterMaterialSetupConfiguration = _dialogResolver.Resolve("Dialog_MachineSetupConfiguration");
        }
        private UserControl _dialogPrinterMaterialSetupConfiguration;
        #endregion

        #region Methods

        private async Task CallStorePrinterMaterialSetupConfigurationAsync()
        {
            var newConfig = await _generalServiceClient.StorePrinterMaterialSetupConfigurationAsync(_mapper.Map<PrinterMaterialSetupConfiguration>(PrinterMaterialSetupConfiguration));
            var newValue = _mapper.Map<PrinterMaterialSetupConfigurationLocalModel>(newConfig);
            keepCanisterStatus(newValue, PrinterMaterialSetupConfiguration);
            PrinterMaterialSetupConfiguration = newValue;
        }

        private void keepCanisterStatus(PrinterMaterialSetupConfigurationLocalModel New, PrinterMaterialSetupConfigurationLocalModel last)
        {
            if (New is null || last is null) {
                return;
            }
            int thIndex = 0;
            int cnIndex = 0;
            for (thIndex = 0; thIndex < New.ToolHeads.Count; thIndex++)
            {
                for (cnIndex = 0; cnIndex < New.ToolHeads[thIndex].Canisters.Count; cnIndex++)
                {
                    New.ToolHeads[thIndex].Canisters[cnIndex].Status = last.ToolHeads[thIndex].Canisters[cnIndex].Status;
                }
            }
        }

        public async Task SavePrinterMaterialSetupConfiguration(object p)
        {
            PrinterMaterialSetupConfigurationErrorMessage = string.Empty;
            if (string.IsNullOrEmpty(PrinterMaterialSetupConfiguration.BedTypeID))
            {
                PrinterMaterialSetupConfigurationErrorMessage = "Please select the Bed Type";
                return;
            }

            PrinterMaterialSetupConfiguration.ToolHeads.ToList().ForEach(N =>
            {
                if (string.IsNullOrEmpty(N.Nozzle))
                {
                    PrinterMaterialSetupConfigurationErrorMessage = "Please select All the Nozzle";

                }
            });

            if (!string.IsNullOrEmpty(PrinterMaterialSetupConfigurationErrorMessage))
            {
                return;
            }

            if (string.IsNullOrEmpty(PrinterMaterialSetupConfiguration.ToolHeads[0].Canisters[0].Material))
            {
                PrinterMaterialSetupConfigurationErrorMessage = "Please select at least one material";
                return;
            }

            try
            {
                await CallStorePrinterMaterialSetupConfigurationAsync();
                _IsPrinterMaterialSetupConfigurationConfigured = true;
                await ValidatePrinterMaterialSetupConfigurationAsync();
                await _maintenanceServiceClient.ConfigureControllerWithPrinterConfigurationAsync(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (RpcException ex)
            {
                var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                switch (essentiumCode)
                {
                    default:
                        await ProcessRpcExceptionsGlobal(ex);
                        break;
                }

            }
            _dialogCoordinator.Close(null);
        }

        public async Task ConnectAsync()
        {

            try
            {
                var result = await _startupPrinterServiceClient.ConnectAsync(new Google.Protobuf.WellKnownTypes.Empty());
                var versions = await _generalServiceClient.GetVersionAsync(new Google.Protobuf.WellKnownTypes.Empty());
                Versions = JsonSerializer.Serialize(versions, options: new JsonSerializerOptions() { WriteIndented = true });
                SafetyStatus = (await _generalServiceClient.GetIOBoardStatusAsync(new Google.Protobuf.WellKnownTypes.Empty())).SafetyChecks.ToString();
            }
            catch (RpcException ex)
            {

                var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                switch (essentiumCode)
                {
                    case 70001:
                        _dialogCoordinator.ShowError("Error", "You already connect to the printer for that reason you cant connect again");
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

        public async Task IntialExecution()
        {
            Task.Run(async () =>
            {
                await ProcessStatus();

            });
            await Connect();
            await FillCatalogs();
            await GetStorePrinterMaterialSetupConfiguration();
        }

        public async Task GetStorePrinterMaterialSetupConfiguration()
        {
            var config = await _generalServiceClient.GetStorePrinterMaterialSetupConfigurationAsync(new Google.Protobuf.WellKnownTypes.Empty());
            var newValue = _mapper.Map<PrinterMaterialSetupConfigurationLocalModel>(config);
            keepCanisterStatus(newValue, PrinterMaterialSetupConfiguration);
            PrinterMaterialSetupConfiguration = newValue;
        }

        public async Task ShowStorePrinterMaterialSetupConfiguration()
        {
            await _dialogCoordinator.Show(_dialogPrinterMaterialSetupConfiguration);
        }

        public async Task FillCatalogs()
        {
            var nozzle = await _materialManagmentServiceclient.GetAllNozzlesAsync(new Google.Protobuf.WellKnownTypes.Empty());
            var materials = await _materialManagmentServiceclient.GetAllMaterialsAsync(new Google.Protobuf.WellKnownTypes.Empty());
            AllMaterialsList = materials.Materials.ToList();
            AllNozzleList = nozzle.Nozzles.ToList();
            var result = await _materialManagmentServiceclient.GetAllBedTypesAsync(new Google.Protobuf.WellKnownTypes.Empty());
            BedTypes = result.BedTypes.ToList();
        }
        public async Task Connect()
        {
            await ConnectAsync();
        }

        private UserControl _dialogPreviousSessionContent;

        private async Task ShowDialogContinueConnecting()
        {
            await _dialogCoordinator.Show(_dialogPreviousSessionContent);
        }
        private async Task ContinueConnecting()
        {
            _dialogCoordinator.Close(null);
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
                switch (PrinterState)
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
            _dialogCoordinator.Close(null);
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
                    await _dialogCoordinator.Show(new DialogMessage("Please contact Essentium Support", "Error"));
                    break;
            }
        }

        private void CantConnectAlreadyConnect() { }

        private void CantConnectErrorPreviousSession() { }




        #endregion Methods


    }
}

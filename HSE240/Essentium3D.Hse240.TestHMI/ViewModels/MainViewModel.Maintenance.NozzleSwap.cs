using ControlzEx.Standard;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Internal.Domain.Enums;
using Grpc.Core;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties
        private int? _NozzleSwapTransationIndex;
        public int? NozzleSwapTransationIndex
        {
            get => _NozzleSwapTransationIndex;
            set => SetProperty(ref _NozzleSwapTransationIndex, value);
        }

        private ToolHeadLocalModel _SelectedToolHeadSwapNozzle;
        public ToolHeadLocalModel SelectedToolHeadSwapNozzle
        {
            get => _SelectedToolHeadSwapNozzle;
            set => SetProperty(ref _SelectedToolHeadSwapNozzle, value);
        }

        private string _UnloadMaterialStatusSwapNozzle;
        public string UnloadMaterialStatusSwapNozzle
        {
            get => _UnloadMaterialStatusSwapNozzle;
            set => SetProperty(ref _UnloadMaterialStatusSwapNozzle, value);
        }

        private double? _UnloadMaterialStatusSwapNozzleStatus;
        public double? UnloadMaterialStatusSwapNozzleStatus
        {
            get => _UnloadMaterialStatusSwapNozzleStatus;
            set => SetProperty(ref _UnloadMaterialStatusSwapNozzleStatus, value);
        }
        #endregion

        #region Commands
        private void ConfigureMaintenanceNozzleSwapCommands()
        {
            _GoToNozzleSwap = new DelegateCommand(async p => await BeginNozzleSwap(p), (object o) => true);
            _BeginSwapNozzle = new DelegateCommand(async p => await PrepareToolHead(p), (object o) => true);
            _EndSwapToolHead = new DelegateCommand(async p => await EndSwapToolHeadMethod(p), (object o) => true);
        }

        public ICommand GoToNozzleSwap => _GoToNozzleSwap;
        private DelegateCommand _GoToNozzleSwap;

        public ICommand BeginSwapNozzle => _BeginSwapNozzle;
        private DelegateCommand _BeginSwapNozzle;

        public ICommand EndSwapToolHead => _EndSwapToolHead;
        private DelegateCommand _EndSwapToolHead;

        #endregion

        #region Methods

        public async Task BeginNozzleSwap(object obj)
        {
            try
            {
                await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.NozzleSwap });
                navigationServiceEx.Navigate(new Uri("Views/Maintenance/NozzleSwap.xaml", UriKind.RelativeOrAbsolute));
                NozzleSwapTransationIndex = 0;
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                _dialogCoordinator.ShowError("Error message", $"Error on Enter Maintenance Swap Nozzle:\n {ex.Message}");
            }
        }

        public async Task PrepareToolHead(object obj)
        {
            try
            {
                var stream = _maintenanceServiceClient.SwapNozzlePrepareToolHead(new SwapNozzlePrepareToolHeadMessage() { ToolHead = (int)SelectedToolHeadSwapNozzle.Index });
                NozzleSwapTransationIndex = 1;
                await ProcessSwapNozzlePrepareToolHeadResponse(stream);
               
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                _dialogCoordinator.ShowError("Error message", $"Error on Prepare Tool Head:\n {ex.Message}");
                NozzleSwapTransationIndex = 0;
            }
        }

        private async Task ProcessSwapNozzlePrepareToolHeadResponse(AsyncServerStreamingCall<SwapNozzlePrepareToolHeadStatusMessage> statusStream)
        {
            try
            {
                while (await statusStream.ResponseStream.MoveNext())
                {
                    var status = statusStream.ResponseStream.Current;
                    UnloadMaterialStatusSwapNozzle = status.Status;
                    UnloadMaterialStatusSwapNozzleStatus = status.Percentage;
                }
                NozzleSwapTransationIndex = 2;
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                await ProcessRpcExceptionsGlobal(ex);
                NozzleSwapTransationIndex = 0;
            }
        }

        public async Task EndSwapToolHeadMethod(object obj)
        {
            try
            {
                NozzleSwapTransationIndex = 1;
                UnloadMaterialStatusSwapNozzle = "Enabling ToolHead";
                UnloadMaterialStatusSwapNozzleStatus = 0;

                await _maintenanceServiceClient.EndSwapNozzleToolHeadAsync(new SwapNozzlePrepareToolHeadMessage() { ToolHead = (int)SelectedToolHeadSwapNozzle.Index, Nozzle = SelectedToolHeadSwapNozzle.Nozzle });


                await ValidatePrinterMaterialSetupConfigurationAsync();




                if (WarnigToolTipChangeNozzleButton.Contains(SelectedToolHeadSwapNozzle.Name))
                {
                    var confirmation = await _dialogCoordinator.ShowConfirmation("Warning", "The Nozzle you install is diferenct to the expected , Do you want to Continue?");
                    if (!confirmation)
                    {
                        NozzleSwapTransationIndex = 2;
                        return;
                    }
                }

                UnloadMaterialStatusSwapNozzle = "Loading ToolHead";
                UnloadMaterialStatusSwapNozzleStatus = 50;
                var canister = SelectedToolHeadSwapNozzle.Canisters.Where(d=> d.Status== CanisterState.Loaded.ToString() || d.Status == CanisterState.AutoMode.ToString()).FirstOrDefault(); ;

                if ( canister == null)  
                 canister = SelectedToolHeadSwapNozzle.Canisters.Where(d => d.Status != CanisterState.Empty.ToString()).FirstOrDefault();

                if (canister is not null)
                {
                    await _maintenanceServiceClient.LoadCanisterAsync(new LoadUnloadCanisterMessage() { Canister = canister.NameIdentification });
                }
                NozzleSwapTransationIndex = 0;
            }
            catch (Exception ex)
            {
                NozzleSwapTransationIndex = 2;
                _dialogCoordinator.ShowError("Error message", $"There was an error enabling the nozzle. Please review the installation.");
            }
        }

        #endregion
    }
}

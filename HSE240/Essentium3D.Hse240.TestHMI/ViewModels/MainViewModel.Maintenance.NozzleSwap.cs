using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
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
            _CloseRelayToolHead = new DelegateCommand(async p => await CloseRelayToolHeadMethod(p), (object o) => true);
        }

        public ICommand GoToNozzleSwap => _GoToNozzleSwap;
        private DelegateCommand _GoToNozzleSwap;

        public ICommand BeginSwapNozzle => _BeginSwapNozzle;
        private DelegateCommand _BeginSwapNozzle;

        public ICommand CloseRelayToolHead => _CloseRelayToolHead;
        private DelegateCommand _CloseRelayToolHead;

        #endregion

        #region Methods

        public async Task BeginNozzleSwap(object obj)
        {
            try
            {
                await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.NozzleSwap });
                navigationServiceEx.Navigate(new Uri( "Views/Maintenance/NozzleSwap.xaml", UriKind.RelativeOrAbsolute));
                NozzleSwapTransationIndex = 0;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Enter Maintenance Swap Nozzle:\n {ex.Message}", "Error message");
            }
        }

        public async Task PrepareToolHead(object obj)
        {
            try
            {
                var stream = _maintenanceServiceClient.SwapNozzlePrepareToolHead(new SwapNozzlePrepareToolHeadMessage() { ToolHead = SelectedToolHeadSwapNozzle.Index });
                NozzleSwapTransationIndex = 1;
                await ProcessSwapNozzlePrepareToolHeadResponse(stream);
                NozzleSwapTransationIndex = 2;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Prepare Tool Head:\n {ex.Message}", "Error message");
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
            }
            catch (RpcException ex)
            {
                await ProcessRpcExceptionsGlobal(ex);
            }
        }

        public async Task CloseRelayToolHeadMethod(object obj)
        {
            try
            {
                await _maintenanceServiceClient.CloseRelayToolHeadAsync(new SwapNozzlePrepareToolHeadMessage() { ToolHead = SelectedToolHeadSwapNozzle.Index });
                NozzleSwapTransationIndex = 0;
            }
            catch (Exception ex)
            {
                //TODO: CHECK error if is wrong Relay Move to execute again PrepareToolHead

                _dialogCoordinator.ShowError($"Error on Close Relay:\n {ex.Message}", "Error message");
            }
        }

        #endregion
    }
}

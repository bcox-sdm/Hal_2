using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Hse240.TestHMI.Views;
using Essentium3D.Hse240.TestHMI.Views.Maintenance;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties
        private int? _ReplaceSpoolTransationIndex;
        public int? ReplaceSpoolTransationIndex
        {
            get => _ReplaceSpoolTransationIndex;
            set => SetProperty(ref _ReplaceSpoolTransationIndex, value);
        }

        private CanisterLocalModel _SelectedCanisterSwap;
        public CanisterLocalModel SelectedCanisterSwap
        {
            get => _SelectedCanisterSwap;
            set => SetProperty(ref _SelectedCanisterSwap, value);
        }

        private string _MaterialAction;
        public string MaterialAction
        {
            get => _MaterialAction;
            set => SetProperty(ref _MaterialAction, value);
        }

        private string _NewMaterialSelection;
        public string NewMaterialSelection
        {
            get => _NewMaterialSelection;
            set => SetProperty(ref _NewMaterialSelection, value);
        }



        #endregion

        #region Commands
        private void ConfigureMaintenanceReplaceSpoolommands()
        {
            _GoToReplaceSpool = new DelegateCommand(async p => await BeginReplaceSpool(p), (object o) => true);
            _UnloadCanister = new DelegateCommand(async p => await UnloadMaterial(p), (object o) => true);
            _ReplaceSpool = new DelegateCommand(async p => await ReplaceloadMaterial(p), (object o) => true);
            _LoadToolHead = new DelegateCommand(async p => await LoadMaterial(p), (object o) => true);
            _ContinueReplaceSpool = new DelegateCommand(async p => await ContinueReplaceSpoolMethod(p), (object o) => true);
            _StopCanister = new DelegateCommand(async p => await StopCanisterlMethod(p), (object o) => true);
            _PurgeToolHead = new DelegateCommand(async p => await PurgeMaterial(p), (object o) => true);
            _CancelLoadUnload = new DelegateCommand(async p => CancelLoadUnloadMethod(), (object o) => true);

            _CanisterStatusDetail = new DelegateCommand(async p => await CanisterStatusDetailMethod(p), (object o) => true);
        }

        public ICommand CanisterStatusDetail => _CanisterStatusDetail;
        private DelegateCommand _CanisterStatusDetail;


        public ICommand GoToReplaceSpool => _GoToReplaceSpool;
        private DelegateCommand _GoToReplaceSpool;

        public ICommand UnloadCanister => _UnloadCanister;
        private DelegateCommand _UnloadCanister;

        public ICommand ReplaceSpool => _ReplaceSpool;
        private DelegateCommand _ReplaceSpool;

        public ICommand LoadToolHead => _LoadToolHead;
        private DelegateCommand _LoadToolHead;

        public ICommand PurgeToolHead => _PurgeToolHead;
        private DelegateCommand _PurgeToolHead;

        public ICommand ContinueReplaceSpool => _ContinueReplaceSpool;
        private DelegateCommand _ContinueReplaceSpool;


        public ICommand StopCanister => _StopCanister;
        private DelegateCommand _StopCanister;

        public ICommand CancelLoadUnload => _CancelLoadUnload;
        private DelegateCommand _CancelLoadUnload;
        #endregion




        #region Methods

        public void CancelLoadUnloadMethod()
        {
            CancellationTokenLoadUnload?.Cancel();
        }
        public async Task StopCanisterlMethod(object obj)
        {
            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            await _maintenanceServiceClient.StopCanistersAsync(new LoadUnloadCanisterMessage() { Canister = SelectedCanisterSwap.NameIdentification });
            ReplaceSpoolTransationIndex = 0;

        }

        public async Task ContinueReplaceSpoolMethod(object obj)
        {
            if (string.IsNullOrEmpty(NewMaterialSelection))
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a material");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Loading Material";
            await CallReplaceSpoolMethod();
            var canister = PrinterMaterialSetupConfiguration.Canisters.Where(C => C.NameIdentification == SelectedCanisterSwap.NameIdentification).FirstOrDefault();
            canister.Material = NewMaterialSelection;
            // await CallStorePrinterMaterialSetupConfigurationAsync();
            ReplaceSpoolTransationIndex = 0;

        }


        public async Task LoadMaterial(object obj)
        {

            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Loading Material";
            await LoadMaterialMethod();
            ReplaceSpoolTransationIndex = 0;

        }


        public async Task PurgeMaterial(object obj)
        {

            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Purging Material";
            await PurgeMaterialMethod();
            ReplaceSpoolTransationIndex = 0;

        }

        public async Task CanisterStatusDetailMethod(object obj)
        {
           
            CanisterStatus newWindow = new CanisterStatus();
            newWindow.DataContext= CanisterStateVM;
            newWindow.Show();
        }

        public async Task ReplaceloadMaterial(object obj)
        {

            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Unloading Material";
            await CallUnloadMaterialMethod();
            ReplaceSpoolTransationIndex = 2;

        }
        public async Task UnloadMaterial(object obj)
        {
            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Unloading Material";
            await CallUnloadMaterialMethod();
            ReplaceSpoolTransationIndex = 0;
        }


        public async Task CallUnloadMaterialMethod()
        {
            try
            {
                CancellationTokenLoadUnload = new CancellationTokenSource();
                await _maintenanceServiceClient.UnloadCanisterAsync(new LoadUnloadCanisterMessage() { Canister = SelectedCanisterSwap.NameIdentification }, cancellationToken: CancellationTokenLoadUnload.Token);
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                _syncContext.Post(delegate
                {
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();

                    switch (essentiumCode)
                    {
                        case 70014:
                            _dialogCoordinator.ShowError("Error message", $"The canister don't have material configured");
                            break;
                        default:
                            _dialogCoordinator.ShowError("Error message", $"Error on Unload Material:\n {ex.Message}");
                            break;
                    }
                }
                , null);

            }
        }

        public async Task CallReplaceSpoolMethod()
        {
            try
            {
                CancellationTokenLoadUnload = new CancellationTokenSource();
                await _maintenanceServiceClient.ReplaceSpoolAsync(new ReplaceSpoolMessage() { Material = NewMaterialSelection, Canister = SelectedCanisterSwap.NameIdentification, LoadToolHead = true }, cancellationToken: CancellationTokenLoadUnload.Token);
            }
            catch (RpcException ex)
            {
                _syncContext.Post(delegate
                {
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();

                    switch (essentiumCode)
                    {
                        case 70014:
                            _dialogCoordinator.ShowError("Error message", $"The canister don't have material configured");
                            break;
                        default:
                            _dialogCoordinator.ShowError("Error message", $"Error on Unload Material:\n {ex.Message}");
                            break;
                    }
                }
                , null);

            }
        }

        public async Task PurgeMaterialMethod()
        {
            try
            {
                CancellationTokenLoadUnload = new CancellationTokenSource();
                await _maintenanceServiceClient.PurgeCanisterAsync(new LoadUnloadCanisterMessage() { Canister = SelectedCanisterSwap.NameIdentification }, cancellationToken: CancellationTokenLoadUnload.Token);
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                _syncContext.Post(delegate
                {
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();

                    switch (essentiumCode)
                    {
                        case 70014:
                            _dialogCoordinator.ShowError("Error message", $"The canister don't have material configured");
                            break;
                        default:
                            _dialogCoordinator.ShowError("Error message", $"Error on Unload Material:\n {ex.Message}");
                            break;
                    }
                }
                , null);

            }
        }

        CancellationTokenSource CancellationTokenLoadUnload;
        public async Task LoadMaterialMethod()
        {
            try
            {
                CancellationTokenLoadUnload = new CancellationTokenSource();
                await _maintenanceServiceClient.LoadCanisterAsync(new LoadUnloadCanisterMessage() { Canister = SelectedCanisterSwap.NameIdentification }, cancellationToken: CancellationTokenLoadUnload.Token);
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                {
                    return;
                }
                _syncContext.Post(delegate
                {
                    var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();

                    switch (essentiumCode)
                    {
                        case 70014:
                            _dialogCoordinator.ShowError("Error message", $"The canister don't have material configured");
                            break;
                        default:
                            _dialogCoordinator.ShowError("Error message", $"Error on Unload Material:\n {ex.Message}");
                            break;
                    }
                }
                , null);

            }
        }

        public async Task BeginReplaceSpool(object obj)
        {
            try
            {
                //Wont enter to maintance mode
                // await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.MaterialSwap });
                navigationServiceEx.Navigate(new Uri("Views/Maintenance/ReplaceSpool.xaml", UriKind.RelativeOrAbsolute));
                ReplaceSpoolTransationIndex = 0;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Enter Maintenance Replace Spool:\n {ex.Message}");
            }
        }



        #endregion
    }
}

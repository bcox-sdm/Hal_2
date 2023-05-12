using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Grpc.Core;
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



        #endregion

        #region Commands
        private void ConfigureMaintenanceReplaceSpoolommands()
        {
            _GoToReplaceSpool = new DelegateCommand(async p => await BeginReplaceSpool(p), (object o) => true);
            _UnloadCanister = new DelegateCommand(async p => await UnloadMaterial(p), (object o) => true);

        }

        public ICommand GoToReplaceSpool => _GoToReplaceSpool;
        private DelegateCommand _GoToReplaceSpool;

        public ICommand UnloadCanister => _UnloadCanister;
        private DelegateCommand _UnloadCanister;

        #endregion




        #region Methods
        public async Task UnloadMaterial(object obj)
        {
            if (SelectedCanisterSwap is null)
            {
                _dialogCoordinator.ShowError("Error message", $"Plese Select a canister");
                return;
            }

            ReplaceSpoolTransationIndex = 1;
            MaterialAction = "Unloading Material";




            Task.Run(async () => await CallUnloadMaterialMethod());
        }


        public async Task CallUnloadMaterialMethod()
        {
            try
            {
                await _maintenanceServiceClient.UnloadCanisterAsync(new UnloadCanisterMessage() { Canister = SelectedCanisterSwap.NameIdentification });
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
            ReplaceSpoolTransationIndex = 0;
        }

        public async Task BeginReplaceSpool(object obj)
        {
            try
            {
                await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.MaterialSwap });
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

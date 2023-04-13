using System;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {

        #region Commands
        private void ConfigureMaintenanceCommands()
        {
            _CleanWipeStation = new DelegateCommand(async p => await CleanWipeStationMethod(p), (object o) => true);
          
        }

        public ICommand CleanWipeStation => _CleanWipeStation;
        private DelegateCommand _CleanWipeStation;

        private readonly DelegateCommand _GoToGeneral;
        public ICommand GoToGeneral => _GoToGeneral;

        

        private readonly DelegateCommand _ExitMaintenance;
        public ICommand ExitMaintenance => _ExitMaintenance;

       

        private readonly DelegateCommand _closeDoor;
        public ICommand CloseDoor => _closeDoor;

        

        private readonly DelegateCommand _openDoor;
        public ICommand OpenDoor => _openDoor;


        #endregion
        private async void OnOpenDoor(object obj)
        {
            try
            {

                _maintenanceServiceClient.OpenDoor(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message",$"Error on Open Door:\n {ex.Message}" );
            }
        }

        private void CancelMaintenance()
        {
            _maintenanceServiceClient.Cancel(new Google.Protobuf.WellKnownTypes.Empty());
        }
        private async void OnCloseDoor(object obj)
        {
            try
            {
                _maintenanceServiceClient.CloseDoor(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Close Door:\n {ex.Message}");
            }
        }

        private async void OnExitMaintenance(object obj)
        {
            try
            {
                SafetyStatus = _generalServiceClient.GetIOBoardStatus(new Google.Protobuf.WellKnownTypes.Empty()).SafetyChecks.ToString();
                _maintenanceServiceClient.Exit(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Exit Maintenance:\n {ex.Message}");
            }
        }

        private async void OnGoToGeneral(object obj)
        {
            try
            {
                _maintenanceServiceClient.Enter(new EnterMode() { Mode = MaintenanceModesEnum.General });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Enter Maintenance General:\n {ex.Message}", "Error message");
            }
        }
        public async Task CleanWipeStationMethod(object arg) {
            await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.WipeStation });
            MaintenanceMessageQueue.Enqueue("Please Remove, Empty, and Replace the Filament Purge Bucket", "Complete", (S) => MaintenanceMessageQueue.Clear(),null,true,false, TimeSpan.FromDays(15));
        }
    }
}

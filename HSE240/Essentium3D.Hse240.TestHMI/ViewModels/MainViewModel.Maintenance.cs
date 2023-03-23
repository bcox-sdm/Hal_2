using System;
using System.Windows.Input;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        private readonly DelegateCommand _GoToGeneral;
        public ICommand GoToGeneral => _GoToGeneral;

        private async void OnGoToGeneral(object obj)
        {
            try
            {
                 _maintenanceServiceClient.Enter(new EnterMode() { Mode = MaintenanceModesEnum.General });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError( $"Error on Enter Maintenance General:\n {ex.Message}", "Error message");
            }
        }

        private readonly DelegateCommand _ExitMaintenance;
        public ICommand ExitMaintenance => _ExitMaintenance;

        private async void OnExitMaintenance(object obj)
        {
            try
            {
                SafetyStatus = _generalServiceClient.GetIOBoardStatus(new Google.Protobuf.WellKnownTypes.Empty()).SafetyChecks.ToString();
                _maintenanceServiceClient.Exit(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Exit Maintenance:\n {ex.Message}", "Error message");
            }
        }

        private readonly DelegateCommand _closeDoor;
        public ICommand CloseDoor => _closeDoor;

        private async void OnCloseDoor(object obj)
        {
            try
            {
                _maintenanceServiceClient.CloseDoor(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Close Door:\n {ex.Message}", "Error message");
            }
        }

        private readonly DelegateCommand _openDoor;
        public ICommand OpenDoor => _openDoor;

        private async void OnOpenDoor(object obj)
        {
            try
            {

                _maintenanceServiceClient.OpenDoor(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError($"Error on Open Door:\n {ex.Message}", "Error message");
            }
        }

        private void CancelMaintenance()
        {
            _maintenanceServiceClient.Cancel(new Google.Protobuf.WellKnownTypes.Empty());
        }

        
       
    }
}

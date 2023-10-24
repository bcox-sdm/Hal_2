using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Views;
using Essentium3D.Internal.Domain.Enums;
using Grpc.Core;
using MahApps.Metro.Controls.Dialogs;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {

        #region Commands
        private void ConfigureMaintenanceCommands()
        {
            _CleanWipeStation = new DelegateCommand(async p => await CleanWipeStationMethod(p), (object o) => true);
            _ShowUpdateBedType = new DelegateCommand(async p => await ShowBedTypeDialog(p), (object o) => true);
            _CancelShowUpdateBedType = new DelegateCommand(p => CancelBedTypeDialog(p), (object o) => true);
            _SaveShowUpdateBedType = new DelegateCommand(async p => await SaveBedTypeDialog(p), (object o) => true);
            _HaltCalibration = new DelegateCommand(async p => await HaltCalibrationMethod(p), (object o) => true);
            _ShowGraph = new DelegateCommand(async p => await ShowGraphMethod(p), (object o) => true);
        }

        public ICommand CleanWipeStation => _CleanWipeStation;
        private DelegateCommand _CleanWipeStation;

        public ICommand ShowUpdateBedType => _ShowUpdateBedType;
        private DelegateCommand _ShowUpdateBedType;

        public ICommand CancelShowUpdateBedType => _CancelShowUpdateBedType;
        private DelegateCommand _CancelShowUpdateBedType;

        public ICommand SaveShowUpdateBedType => _SaveShowUpdateBedType;
        private DelegateCommand _SaveShowUpdateBedType;

        private readonly DelegateCommand _GoToGeneral;
        public ICommand GoToGeneral => _GoToGeneral;



        private readonly DelegateCommand _ExitMaintenance;
        public ICommand ExitMaintenance => _ExitMaintenance;



        private readonly DelegateCommand _closeDoor;
        public ICommand CloseDoor => _closeDoor;



        private readonly DelegateCommand _openDoor;
        public ICommand OpenDoor => _openDoor;

        public ICommand HaltCalibration => _HaltCalibration;
        private DelegateCommand _HaltCalibration;

        public ICommand ShowGraph => _ShowGraph;
        private DelegateCommand _ShowGraph;
        #endregion

        #region Dialogs 
        private void ConfigureMaintenanceDialogs()
        {
            _dialogConfigureBedType = _dialogResolver.Resolve("Dialog_BedTypeSelect");
        }

        private UserControl _dialogConfigureBedType;

        #endregion

        #region Notify Properties 
        private bool _WarnigChangeNozzleButton = false;
        public bool WarnigChangeNozzleButton 
        {
            get => _WarnigChangeNozzleButton;
            set => SetProperty(ref _WarnigChangeNozzleButton, value);
        }

        private bool _WarnigChangeCanisterButton= false;
        public bool WarnigChangeCanisterButton
        {
            get => _WarnigChangeCanisterButton;
            set => SetProperty(ref _WarnigChangeCanisterButton, value);
        }

        private bool _WarnigChangeBedTypeButton = false;
        public bool WarnigChangeBedTypeButton
        {
            get => _WarnigChangeBedTypeButton;
            set => SetProperty(ref _WarnigChangeBedTypeButton, value);
        }

        private string _WarnigToolTipChangeBedTypeButton = string.Empty;
        public string WarnigToolTipChangeBedTypeButton
        {
            get => _WarnigToolTipChangeBedTypeButton;
            set => SetProperty(ref _WarnigToolTipChangeBedTypeButton, value);
        }

        private string _WarnigToolTipChangeCanisterButton = string.Empty;
        public string WarnigToolTipChangeCanisterButton
        {
            get => _WarnigToolTipChangeCanisterButton;
            set => SetProperty(ref _WarnigToolTipChangeCanisterButton, value);
        }

        private string _WarnigToolTipChangeNozzleButton = string.Empty;
        public string WarnigToolTipChangeNozzleButton
        {
            get => _WarnigToolTipChangeNozzleButton;
            set => SetProperty(ref _WarnigToolTipChangeNozzleButton, value);
        }

        private bool _btnPrepareChamberEnable = true;
        public bool btnPrepareChamberEnable
        {
            get => _btnPrepareChamberEnable;
            set => SetProperty(ref _btnPrepareChamberEnable, value);
        }

        private bool _btnChangeNozzleEnable = true;
        public bool btnChangeNozzleEnable
        {
            get => _btnChangeNozzleEnable;
            set => SetProperty(ref _btnChangeNozzleEnable, value);
        }

        private bool _btnMaterialSetupEnable = true;
        public bool btnMaterialSetupEnable
        {
            get => _btnMaterialSetupEnable;
            set => SetProperty(ref _btnMaterialSetupEnable, value);
        }

        private bool _btnCleanWipeStationEnable = true;
        public bool btnCleanWipeStationEnable
        {
            get => _btnCleanWipeStationEnable;
            set => SetProperty(ref _btnCleanWipeStationEnable, value);
        }

        private bool _btnExitMaintenanceEnable = true;
        public bool btnExitMaintenanceEnable
        {
            get => _btnExitMaintenanceEnable;
            set => SetProperty(ref _btnExitMaintenanceEnable, value);
        }

        private bool _btnUpdateBedTypeEnable = true;
        public bool btnUpdateBedTypeEnable
        {
            get => _btnUpdateBedTypeEnable;
            set => SetProperty(ref _btnUpdateBedTypeEnable, value);
        }

        private bool _btnOpenDoorEnable = true;
        public bool btnOpenDoorEnable
        {
            get => _btnOpenDoorEnable;
            set => SetProperty(ref _btnOpenDoorEnable, value);
        }

        private bool _btnCloseDoorEnable = true;
        public bool btnCloseDoorEnable
        {
            get => _btnCloseDoorEnable;
            set => SetProperty(ref _btnCloseDoorEnable, value);
        }

        private bool _btnCalibrateMachineEnable = true;
        public bool btnCalibrateMachineEnable
        {
            get => _btnCalibrateMachineEnable;
            set => SetProperty(ref _btnCalibrateMachineEnable, value);
        }

        #endregion


        private void UpdateStatusAllButtons(bool Enable) { 
            btnCalibrateMachineEnable= Enable;
            btnChangeNozzleEnable= Enable;
            btnCleanWipeStationEnable= Enable;
            btnExitMaintenanceEnable= Enable;
            btnMaterialSetupEnable= Enable;
            btnOpenDoorEnable= Enable;
            btnPrepareChamberEnable= Enable;
            btnUpdateBedTypeEnable= Enable;
            btnCloseDoorEnable= Enable;
        }
        private async void OnOpenDoor(object obj)
        {
            try
            {

                _maintenanceServiceClient.OpenDoor(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Open Door:\n {ex.Message}");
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
                _dialogCoordinator.ShowError("Error message", $"Error on Enter Maintenance General:\n {ex.Message}");
            }
        }
        public async Task CleanWipeStationMethod(object arg)
        {
            var resultConfirmation = await _dialogCoordinator.ShowConfirmation( "Bed will move up to clear the wipe station bucket, make sure there is no part or object on the bed. Do you want to continue?", "Wipe Station");
            if (!resultConfirmation) return;
            try
            {
                await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.WipeStation });
                MessageQueue.Enqueue("Please Remove, Empty, and Replace the Filament Purge Bucket", "Complete", (S) => MessageQueue.Clear(), null, true, false, TimeSpan.FromDays(15));
            }catch(Exception ex)
            {
                await _dialogCoordinator.Show(new DialogMessage(ex.Message, "Error"));
            }
        }

        private string PreviusBedTypeID = string.Empty;
        public async Task ShowBedTypeDialog(object arg)
        {
            PreviusBedTypeID = PrinterMaterialSetupConfiguration.BedTypeID;
            await _dialogCoordinator.Show(_dialogConfigureBedType);
        }

        public void CancelBedTypeDialog(object arg)
        {
            PrinterMaterialSetupConfiguration.BedTypeID = PreviusBedTypeID;
            _dialogCoordinator.Close(null);
        }

        public async Task ShowGraphMethod(object arg) {
            BedMapCalibration bedMapCalibration = new BedMapCalibration();
            bedMapCalibration.DataContext = new BedMapCalibrationModel(_channel);
            bedMapCalibration.Show();
        }
        public async Task HaltCalibrationMethod(object arg)
        {
            try
            {
                await _maintenanceServiceClient.StopCalibrationAsync(new Google.Protobuf.WellKnownTypes.Empty());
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
        }

         public async Task SaveBedTypeDialog(object arg)
        {
            try
            {
                await CallStorePrinterMaterialSetupConfigurationAsync();
                await ValidatePrinterMaterialSetupConfigurationAsync();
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

        private async Task ValidatePrinterMaterialSetupConfigurationAsync()
        {
            if (SelectedsetupParameters == null)
            {
                WarnigChangeCanisterButton = false;
                WarnigChangeBedTypeButton = false;
                WarnigChangeNozzleButton = false;
                return;
            }
            var result = await _generalServiceClient.ValidateMetaDataAsync(_mapper.Map<MachineSetupParameters>(SelectedsetupParameters));
            WarnigChangeCanisterButton = !result.MaterialsOk;
            WarnigChangeBedTypeButton = !result.BedTypeOk;
            WarnigChangeNozzleButton = !result.ToolHeadsOk;

            WarnigToolTipChangeBedTypeButton = result.BedTypeMessage;
            WarnigToolTipChangeCanisterButton = result.MaterialsMessage;
            WarnigToolTipChangeNozzleButton = result.ToolHeadsMessage;
        }

        public void EnableCalibrateButtonsPerState(MainState state)
        {
            UpdateStatusAllButtons(true);

            if (state == MainState.CALIBRATING)
            {
                UpdateStatusAllButtons(false);
            }

            if (state == MainState.PAUSED)
            {
                btnChangeNozzleEnable = false;
                btnCleanWipeStationEnable = false;
            }

            if (state == MainState.PRINTING)
            {
                UpdateStatusAllButtons(false);
            }

        }

    }
}

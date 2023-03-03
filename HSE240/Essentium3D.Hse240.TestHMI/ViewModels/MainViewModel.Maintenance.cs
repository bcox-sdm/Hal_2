using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using MahApps.Metro.Controls.Dialogs;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.IO;
using Essentium3D.Internal.Domain.Model;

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
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Enter Maintenance General:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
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
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Exit Maintenance:\n {ex.Message}", "Error message", 
                   settings: new MetroDialogSettings() {DialogMessageFontSize = 5});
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
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Close Door:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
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
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Open Door:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }
        }

        private void CancelMaintenance()
        {
            _maintenanceServiceClient.Cancel(new Google.Protobuf.WellKnownTypes.Empty());
        }

        private readonly DelegateCommand _selectFile;
        public ICommand SelectFile => _selectFile;

        private async void OnSelectFile(object obj)
        {
            try
            {
                var openFileDialog = new OpenFileDialog();

                // Set the properties of the dialog
                openFileDialog.Title = "Select Gcode or NC file";
                openFileDialog.Filter = "Gcode Files (*.gcode)|*.gcode|NC Files (*.nc)|*.nc";
                openFileDialog.Multiselect = false;

                // Show the dialog and process the result
                if (openFileDialog.ShowDialog() == true)
                {
                    // Get the selected file path
                    string filePath = openFileDialog.FileName;
                    SelectedFile = Path.GetFileName(filePath);
                    _maintenanceServiceClient.SelectFile(new SelectFileMsg() { FileName = filePath});
                    var parameters= await _maintenanceServiceClient.GetMetaDataAsync(new SelectFileMsg() { FileName = filePath });
                    var setup = new SetupParameters();
                    foreach (var item in parameters.Bed)
                    {
                        setup.Bed.Add(item.Key, item.Value);
                    }
                    foreach (var item in parameters.Chamber)
                    {
                        setup.Chamber.Add(item.Key, item.Value);
                    }
                    foreach (var head in parameters.Heads)
                    {
                        setup.Heads.Add(new Internal.Domain.Model.HeadSetup()
                        {
                            Material = head.Material,
                            Nozzle = head.Nozzle
                        });
                        foreach (var param in head.Parameters)
                        {
                            setup.Heads.Last().Parameters.Add(param.Key, param.Value);
                        }
                    }
                    GcodeHeader = JsonConvert.SerializeObject(setup, Formatting.Indented);
                }
                
            }
            catch (Exception ex)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Open Door:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }
        }

        private readonly DelegateCommand _startCalibration;
        public ICommand StartCalibration => _startCalibration;

        private async void OnStartCalibration(object obj)
        {
            try
            {
                _maintenanceServiceClient.StartCalibration(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Start Calibration:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }

        }
    }
}

using Essentium3D.Hse240.API.gRPC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Essentium3D.DesktopApps.Domain;
using MahApps.Metro.Controls.Dialogs;
using System.Threading;
using System.Windows.Controls;
using Grpc.Core;
using Essentium3D.Internal.Domain.Model;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.IO;
using PreHeatStatus = Essentium3D.Hse240.API.gRPC.PreHeatStatus;
using Google.Protobuf.WellKnownTypes;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties
        private int? _RemainingTime;
        public int? RemainingTime
        {
            get => _RemainingTime;
            set => SetProperty(ref _RemainingTime, value);
        }



        private List<NozzleModelDTO> _AllNozzleList;
        public List<NozzleModelDTO> AllNozzleList
        {
            get => _AllNozzleList;
            set => SetProperty(ref _AllNozzleList, value);
        }

        private List<MaterialModelDTO> _NozzleT0MaterialsList;
        public List<MaterialModelDTO> NozzleT0MaterialsList
        {
            get => _NozzleT0MaterialsList;
            set => SetProperty(ref _NozzleT0MaterialsList, value);
        }

        private List<MaterialModelDTO> _NozzleT1MaterialsList;
        public List<MaterialModelDTO> NozzleT1MaterialsList
        {
            get => _NozzleT1MaterialsList;
            set => SetProperty(ref _NozzleT1MaterialsList, value);
        }

        private List<MaterialModelDTO> _AllMaterialsList;
        public List<MaterialModelDTO> AllMaterialsList
        {
            get => _AllMaterialsList;
            set => SetProperty(ref _AllMaterialsList, value);
        }

        private NozzleModelDTO _SelectedNozzleT0;
        public NozzleModelDTO SelectedNozzleT0
        {
            get => _SelectedNozzleT0;
            set
            {
                SetProperty(ref _SelectedNozzleT0, value);
                FillMaterialsByNozzle(value,ref _NozzleT0MaterialsList);
            }

        }


        private NozzleModelDTO _SelectedNozzleT1;
        public NozzleModelDTO SelectedNozzleT1
        {
            get => _SelectedNozzleT1;
            set
            {
                SetProperty(ref _SelectedNozzleT1, value);
                FillMaterialsByNozzle(value, ref _NozzleT1MaterialsList);
            }
        }



        private MaterialModelDTO _SelectedMaterialT0;
        public MaterialModelDTO SelectedMaterialT0
        {
            get => _SelectedMaterialT0;
            set => SetProperty(ref _SelectedMaterialT0, value);
        }


        private MaterialModelDTO _SelectedMaterialT1;
        public MaterialModelDTO SelectedMaterialT1
        {
            get => _SelectedMaterialT1;
            set => SetProperty(ref _SelectedMaterialT1, value);
        }

        #endregion



        #region Commands
        public ICommand RunPreHeat => _RunPreHeat;
        public ICommand CancelPreHeat => _CancelPreHeat;

        private readonly DelegateCommand _RunPreHeat;
        private readonly DelegateCommand _CancelPreHeat;

        private readonly DelegateCommand _selectFile;
        public ICommand SelectFile => _selectFile;

        #endregion

        private CancellationTokenSource cancellationTokenPreheat;

        private UserControl _dialogPreHeatRunningContent;
        private CustomDialog _dialogPreHeatRunningSession;

        private UserControl _dialogSelectMaterialContent;
        private CustomDialog _dialogSelectMaterialSession;

        private async Task StartPreheat(object obj)
        {
            cancellationTokenPreheat = new CancellationTokenSource();
            var preHeatStream = _printServiceClient.PreHeat(new PreHeatConfiguration() { TargetTemperature = 40 }, cancellationToken: cancellationTokenPreheat.Token);
            _dialogCoordinator.ShowMetroDialogAsync(this, _dialogPreHeatRunningSession);

            await ProcessPreHeatStream(preHeatStream);
        }

        private async Task ProcessPreHeatStream(AsyncServerStreamingCall<PreHeatStatus> preHeatStream)
        {
            try
            {
                while (await preHeatStream.ResponseStream.MoveNext() && !cancellationTokenPreheat.IsCancellationRequested)
                {
                    var remaining = preHeatStream.ResponseStream.Current;
                    RemainingTime = remaining.RemaningTimeMinutes;
                }
                if (!cancellationTokenPreheat.IsCancellationRequested)
                {
                    await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreHeatRunningSession);
                }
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

        private async void CancelPreheat(object obj)
        {
            cancellationTokenPreheat.Cancel();
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreHeatRunningSession);
        }


        private SetupParameters _setupParameters;
        private SetupParameters _SelectedsetupParameters;
        private async void OnSelectFile(object obj)
        {
            _setupParameters = null;
            _SelectedsetupParameters = null;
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
                    _maintenanceServiceClient.SelectFile(new SelectFileMsg() { FileName = filePath });
                    var parameters = await _maintenanceServiceClient.GetMetaDataAsync(new SelectFileMsg() { FileName = filePath });
                    var setup = ParseMachineSetupParameters(parameters);
                    GcodeHeader = JsonConvert.SerializeObject(setup, Formatting.Indented);
                    _setupParameters = setup;
                    if (!_setupParameters.isHeadsConfigured)
                    {
                        await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogSelectMaterialSession);

                    }




                    //Setup Preheat
                    await StartPreheat(null);
                }

            }
            catch (Exception ex)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Open Door:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }
        }


        public async Task DisplaySelectMaterialDialog()
        {
            //var printerConfig = await _generalServiceClient.GetPrinterConfigurationAsync(new GetPrinterConfigurationRequest() { PrinterVersion = "HSE 240" });
            var nozzle = await _materialManagmentServiceclient.GetAllNozzlesAsync(new Google.Protobuf.WellKnownTypes.Empty());
            AllNozzleList = nozzle.Nozzles.ToList();
        }

        public SetupParameters ParseMachineSetupParameters(MachineSetupParameters parameters)
        {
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
            return setup;
        }


        public void FillMaterialsByNozzle(NozzleModelDTO nozzle, ref List<MaterialModelDTO> materialList)
        {
            if (nozzle is null)
            {
                return;
            }
            var material = _materialManagmentServiceclient.GetMaterialsByNozzle(new GetNozzle() { Id = nozzle.Id });
            materialList = material.Materials.ToList();
            SetProperty(ref materialList, materialList);
        }

    }
}

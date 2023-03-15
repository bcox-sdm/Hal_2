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
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using System.Net.Http.Headers;
using KellermanSoftware.CompareNetObjects;
using System.Runtime.CompilerServices;
using MathNet.Numerics.LinearAlgebra.Factorization;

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
                SetProperty( ref _NozzleT0MaterialsList, FillMaterialsByNozzle(value), "NozzleT0MaterialsList");
            }

        }


        private NozzleModelDTO _SelectedNozzleT1;
        public NozzleModelDTO SelectedNozzleT1
        {
            get => _SelectedNozzleT1;
            set
            {
                SetProperty(ref _SelectedNozzleT1, value);
                SetProperty(ref _NozzleT1MaterialsList, FillMaterialsByNozzle(value), "NozzleT1MaterialsList");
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


        private bool _UseFileConfiguration;
        public bool UseFileConfiguration
        {
            get => _UseFileConfiguration;
            set => SetProperty(ref _UseFileConfiguration, value);
        }

        private string _GcodeHeader;
        public string GcodeHeader
        {
            get => _GcodeHeader;
            set => SetProperty(ref _GcodeHeader, value);
        }


        private string _DatabaseParameters;
        public string DatabaseParameters
        {
            get => _DatabaseParameters;
            set => SetProperty(ref _DatabaseParameters, value);
        }


        private string _SelectedFile;
        public string SelectedFile
        {
            get => _SelectedFile;
            set => SetProperty(ref _SelectedFile, value);
        }

        private bool _isBedSetupCalibration;
        public bool isBedSetupCalibration
        {
            get => _isBedSetupCalibration;
            set => SetProperty(ref _isBedSetupCalibration, value);
        }

        private bool _isNozzleSetupCalibration;
        public bool isNozzleSetupCalibration
        {
            get => _isNozzleSetupCalibration;
            set => SetProperty(ref _isNozzleSetupCalibration, value);
        }
        #endregion

        #region Commands
        private void ConfigureMachineSetupCommands() {
            _RunPreHeat = new DelegateCommand(async p => await StartPreheat(p), (object o) => true);
            _CancelPreHeat = new DelegateCommand(CancelPreheat, (object o) => true);
            _selectFile = new DelegateCommand(OnSelectFile, (object o) => true);
            _CompleteSelectMaterial = new DelegateCommand(SelectMaterialsDialogOK, (object o) => true);
            _CompleteSelectConfiguration = new DelegateCommand(CompleteSelectConfigurationDialogComplete, (object o) => true);
            _startCalibration = new DelegateCommand(async p => await OnStartCalibration(p), (object o) => true);
        }

        public ICommand RunPreHeat => _RunPreHeat;
        private  DelegateCommand _RunPreHeat;

        public ICommand CancelPreHeat => _CancelPreHeat;
        private  DelegateCommand _CancelPreHeat;

        public ICommand CompleteSelectMaterial => _CompleteSelectMaterial;
        private DelegateCommand _CompleteSelectMaterial;

        public ICommand CompleteSelectConfiguration => _CompleteSelectConfiguration;
        private DelegateCommand _CompleteSelectConfiguration;

        private  DelegateCommand _selectFile;
        public ICommand SelectFile => _selectFile;


        private DelegateCommand _startCalibration;
        public ICommand StartCalibration => _startCalibration;


        #endregion

        private CancellationTokenSource cancellationTokenPreheat;


        #region Dialogs

        private void ConfigureMachineSetupDialogs()
        {
            _dialogPreHeatRunningContent = (UserControl)_resourceDictionary["Dialog_PreHeatRunning"];
            _dialogPreHeatRunningContent.DataContext = this;
            _dialogPreHeatRunningSession = new CustomDialog() { Content = _dialogPreHeatRunningContent, Title = "Preheat Status" };


            _dialogSelectMaterialContent = (UserControl)_resourceDictionary["Dialog_SelectMaterial"];
            _dialogSelectMaterialContent.DataContext = this;
            _dialogSelectMaterialSession = new CustomDialog() { Content = _dialogSelectMaterialContent, Title = "Select Material" };

            _dialogSelectSetupParametersContent = (UserControl)_resourceDictionary["Dialog_SelectSetupParameters"];
            _dialogSelectSetupParametersContent.DataContext = this;
            _dialogSelectSetupParametersSession = new CustomDialog() { Content = _dialogSelectSetupParametersContent, Title = "Select Configuration" };

            _dialogSetupCheckListCalibrateContent = (UserControl)_resourceDictionary["Dialog_SetupCheckListCalibrate"];
            _dialogSetupCheckListCalibrateContent.DataContext = this;
            _dialogSetupCheckListCalibrateSession = new CustomDialog() { Content = _dialogSetupCheckListCalibrateContent, Title = "Setup Check List" };
        }
        private UserControl _dialogPreHeatRunningContent;
        private CustomDialog _dialogPreHeatRunningSession;

        private UserControl _dialogSelectMaterialContent;
        private CustomDialog _dialogSelectMaterialSession;

        private UserControl _dialogSelectSetupParametersContent;
        private CustomDialog _dialogSelectSetupParametersSession;

        private UserControl _dialogSetupCheckListCalibrateContent;
        private CustomDialog _dialogSetupCheckListCalibrateSession;
        #endregion


        #region Properties 
        private SetupParameters _setupParameters;
        public SetupParameters SetupParameters { get => _setupParameters; set => _setupParameters = value; }

        private SetupParameters _SelectedsetupParameters;
        public SetupParameters SelectedsetupParameters { get => _SelectedsetupParameters; set => _SelectedsetupParameters = value; }
        #endregion

        public void OnSetChamberTemperature(double temperature)
        {
            _maintenanceServiceClient.SetChamberTemperature(new TemperatureRequest() { Temperature = temperature, Id = 0 });
        }
        public void OnSetBedTemperature(double temperature)
        {
            _maintenanceServiceClient.SetBedTemperature(new TemperatureRequest() { Temperature = temperature, Id = 0 });
        }
        public void OnSetNozzleTemperature(double temperature, int toolheadId)
        {
            _maintenanceServiceClient.SetNozzleTemperature(new TemperatureRequest() { Temperature = temperature, Id = toolheadId });
        }
        public async Task StartPreheat(object obj)
        {
            cancellationTokenPreheat = new CancellationTokenSource();
            var preHeatStream = _printServiceClient.PreHeat(new PreHeatConfiguration() { TargetTemperature = SelectedsetupParameters.Chamber["PreHeatTemp"] }, cancellationToken: cancellationTokenPreheat.Token);
            await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogPreHeatRunningSession);

            await ProcessPreHeatStream(preHeatStream);
        }

        private async Task ProcessPreHeatStream(AsyncServerStreamingCall<PreHeatStatus> preHeatStream)
        {
            try
            {
                while (await preHeatStream.ResponseStream.MoveNext(cancellationTokenPreheat.Token))
                {
                    var remaining = preHeatStream.ResponseStream.Current;
                    RemainingTime = remaining.RemaningTimeMinutes;
                }
                if (!cancellationTokenPreheat.IsCancellationRequested)
                {
                    await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreHeatRunningSession);
                    await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogSetupCheckListCalibrateSession);
                }
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                    return;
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

        private async void SelectMaterialsDialogOK(object obj)
        {
            if (SelectedMaterialT0 is null || SelectedMaterialT1 is null) {
                await _dialogCoordinator.ShowMessageAsync(this, "Missing Materials", "Please select the material for both toolheads.");
                return;
            }
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogSelectMaterialSession);
            var tcs = _dialogSelectMaterialSession.Tag as TaskCompletionSource<bool>;
            tcs?.TrySetResult(true);
        }

        private async void CompleteSelectConfigurationDialogComplete(object obj)
        {
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogSelectSetupParametersSession);
            var tcs = _dialogSelectSetupParametersSession.Tag as TaskCompletionSource<bool>;
            tcs?.TrySetResult(true);
        }

        
        private async void OnSelectFile(object obj)
        {
            SetupParameters = null;
            UseFileConfiguration = true;
            _SelectedsetupParameters = null;
            var nozzle = await _materialManagmentServiceclient.GetAllNozzlesAsync(new Google.Protobuf.WellKnownTypes.Empty());
            var materials = await _materialManagmentServiceclient.GetAllMaterialsAsync(new Google.Protobuf.WellKnownTypes.Empty());
            AllMaterialsList = materials.Materials.ToList();
            AllNozzleList = nozzle.Nozzles.ToList();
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
                    
                    SetupParameters = setup;

                    if (SetupParameters.isHeadsConfigured)
                    {
                        SelectedNozzleT0 = AllNozzleList.Where(D => D.Name == SetupParameters.Heads[0].Nozzle).FirstOrDefault();
                        SelectedNozzleT1 = AllNozzleList.Where(D => D.Name == SetupParameters.Heads[1].Nozzle).FirstOrDefault();
                        SelectedMaterialT0 = AllMaterialsList.Where(D => D.Name == SetupParameters.Heads[0].Material).FirstOrDefault();
                        SelectedMaterialT1 = AllMaterialsList.Where(D => D.Name == SetupParameters.Heads[1].Material).FirstOrDefault();

                        SetupParameters.Heads[0].Nozzle = SelectedNozzleT0.Id;
                        SetupParameters.Heads[1].Nozzle = SelectedNozzleT1.Id;
                        SetupParameters.Heads[0].Material = SelectedMaterialT0.Id;
                        SetupParameters.Heads[1].Material = SelectedMaterialT1.Id;
                    }

                    if (!SetupParameters.isHeadsConfigured)
                    {
                        await DisplaySelectMaterialDialog();
                    }

                    var dashboardTO = await _materialManagmentServiceclient.GetMaterialSpecificationAsync(new GetMaterialSpecificationRequest()
                    {
                        Material = SelectedMaterialT0.Id,
                        Nozzle = SelectedNozzleT0.Id
                    });

                    var dashboardT1 = await _materialManagmentServiceclient.GetMaterialSpecificationAsync(new GetMaterialSpecificationRequest()
                    {
                        Material = SelectedMaterialT1.Id,
                        Nozzle = SelectedNozzleT1.Id
                    });
                    var NozzleT0Setup = ParseMaterialDashboardModelDTO(dashboardTO);
                    var NozzleT1Setup = ParseMaterialDashboardModelDTO(dashboardT1);
                    //Add Head1 to setup
                    NozzleT0Setup.Heads.Add(NozzleT1Setup.Heads.FirstOrDefault());

                    _SelectedsetupParameters = NozzleT0Setup;

                    if (SetupParameters.isHeadsConfigured)
                    {
                        await ValidateAndDisplayDiferences(SetupParameters, _SelectedsetupParameters);
                    }

                    //Enable Heaters
                    if (_SelectedsetupParameters.Bed.ContainsKey("PreHeatTemp"))
                    {
                        OnSetBedTemperature(_SelectedsetupParameters.Bed["PreHeatTemp"]);
                    }

                    if (_SelectedsetupParameters.Chamber.ContainsKey("PreHeatTemp"))
                    {
                        OnSetChamberTemperature(_SelectedsetupParameters.Chamber["PreHeatTemp"]);
                    }

                    int id = 0;
                    foreach(var tool in _SelectedsetupParameters.Heads)
                    {
                        if(tool.Parameters.ContainsKey("PreHeatTemp"))
                        {
                            OnSetNozzleTemperature(tool.Parameters["PreHeatTemp"], id);
                        }
                        id++;
                    }


                    //Setup Preheat
                    await StartPreheat(null);
                    
                }

            }
            catch (Exception ex)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Select File:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }
        }

        public async Task ValidateAndDisplayDiferences(SetupParameters fileParameters, SetupParameters dashboardParameters)
        {
            CompareLogic comparer = new CompareLogic(new ComparisonConfig() { IgnoreCollectionOrder = true });


            ComparisonResult result = comparer.Compare(fileParameters, dashboardParameters);
            if (!result.AreEqual) {
                GcodeHeader = JsonConvert.SerializeObject(fileParameters, Formatting.Indented);
                DatabaseParameters = JsonConvert.SerializeObject(dashboardParameters, Formatting.Indented);
                var tcs = new TaskCompletionSource<bool>();
                _dialogSelectSetupParametersSession.Tag = tcs;
                var settings = new MetroDialogSettings()
                {
                    MaximumBodyHeight = 300 ,

                };
                await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogSelectSetupParametersSession, settings);
                await tcs.Task;
                if (UseFileConfiguration) { 
                    _SelectedsetupParameters= fileParameters;
                }
            }
        }

        public async Task DisplaySelectMaterialDialog()
        {
            var tcs = new TaskCompletionSource<bool>();
            //var printerConfig = await _generalServiceClient.GetPrinterConfigurationAsync(new GetPrinterConfigurationRequest() { PrinterVersion = "HSE 240" });
            _dialogSelectMaterialSession.Tag = tcs;
            await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogSelectMaterialSession);
            await tcs.Task;
        }

        public async Task DisplaySelectTempDialog()
        {
            var tcs = new TaskCompletionSource<bool>();
            //var printerConfig = await _generalServiceClient.GetPrinterConfigurationAsync(new GetPrinterConfigurationRequest() { PrinterVersion = "HSE 240" });
            _dialogSelectMaterialSession.Tag = tcs;
            await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogSelectMaterialSession);
            await tcs.Task;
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


        public SetupParameters ParseMaterialDashboardModelDTO(MaterialDashboardModelDTO dashboardModelDTO)
        {
            var setup = new SetupParameters();

            setup.Chamber.Add("PreHeatTemp", dashboardModelDTO.IdleChamberTemp.GetValueOrDefault());
            setup.Chamber.Add("AnnealingTemp", dashboardModelDTO.PostPrintAnealChamberTemp.GetValueOrDefault());

            setup.Bed.Add("PreHeatTemp", dashboardModelDTO.IdleBedTemp.GetValueOrDefault());
            setup.Bed.Add("AnnealingTemp", dashboardModelDTO.PostPrintAnealBedTemp.GetValueOrDefault());

            setup.Heads.Add(new Internal.Domain.Model.HeadSetup()
            {
                Material = dashboardModelDTO.MaterialId,
                Nozzle = dashboardModelDTO.NozzleId

            });

            setup.Heads[0].Parameters.Add("StandbyTemp", dashboardModelDTO.IdleNozzleTemp.GetValueOrDefault());
            setup.Heads[0].Parameters.Add("CalibrationTemp", dashboardModelDTO.IdleNozzleTemp.GetValueOrDefault());
            setup.Heads[0].Parameters.Add("PurgeTemp", dashboardModelDTO.PurgeNozzleTemp.GetValueOrDefault());
            setup.Heads[0].Parameters.Add("PurgeVelocity", dashboardModelDTO.PurgeVel.GetValueOrDefault());
            setup.Heads[0].Parameters.Add("PurgeLength", dashboardModelDTO.PurgeLength.GetValueOrDefault());
            setup.Heads[0].Parameters.Add("UnloadTemp", dashboardModelDTO.WipeNozzleTemp.GetValueOrDefault());
            //setup.Heads[0].Parameters.Add("UnloadCurrent", dashboardModelDTO.IdleNozzleTemp.Value);
            //setup.Heads[0].Parameters.Add("UnloadVelocity", dashboardModelDTO.IdleNozzleTemp.Value);
            setup.Heads[0].Parameters.Add("WipeTemp", dashboardModelDTO.WipeNozzleTemp.GetValueOrDefault());
            //setup.Heads[0].Parameters.Add("BrushTemp", dashboardModelDTO.IdleNozzleTemp.Value);
            //setup.Heads[0].Parameters.Add("MaxExtruderCurrent", dashboardModelDTO.IdleNozzleTemp.Value);


            return setup;
        }

        public async Task OnStartCalibration(object obj)
        {
            try
            {
                if (!isBedSetupCalibration || !isNozzleSetupCalibration) {
                    await _dialogCoordinator.ShowMessageAsync(this, "End Setup", "Please configure Bed and Nozzle Before Continue");
                    return; 
                }
                await _maintenanceServiceClient.StartCalibrationAsync(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, $"Error on Start Calibration:\n {ex.Message}", "Error message",
                   settings: new MetroDialogSettings() { DialogMessageFontSize = 5 });
            }

        }

        public List<MaterialModelDTO> FillMaterialsByNozzle(NozzleModelDTO nozzle)
        {
            if (nozzle is null)
            {
                return null;
            }
            var material = _materialManagmentServiceclient.GetMaterialsByNozzle(new GetNozzle() { Id = nozzle.Id });
            return material.Materials.ToList();
        }

    }
}

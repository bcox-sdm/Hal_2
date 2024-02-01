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
using System.IO;
using PreHeatStatus = Essentium3D.Hse240.API.gRPC.PreHeatStatus;
using Google.Protobuf.WellKnownTypes;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using System.Net.Http.Headers;
using KellermanSoftware.CompareNetObjects;
using System.Runtime.CompilerServices;
using MathNet.Numerics.LinearAlgebra.Factorization;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using MaterialDesignThemes.Wpf;
using Newtonsoft.Json;
using Google.Protobuf.Compiler;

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

        private List<BedTypeModelDTO> _BedTypes;
        public List<BedTypeModelDTO> BedTypes
        {
            get => _BedTypes;
            set => SetProperty(ref _BedTypes, value);
        }

        private NozzleModelDTO _SelectedNozzleT0;
        public NozzleModelDTO SelectedNozzleT0
        {
            get => _SelectedNozzleT0;
            set
            {
                SetProperty(ref _SelectedNozzleT0, value);
                SetProperty(ref _NozzleT0MaterialsList, FillMaterialsByNozzle(value), "NozzleT0MaterialsList");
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

        private string _SelectedFileFullPath;


        private bool _isBedSetupCalibration;
        public bool isBedSetupCalibration
        {
            get => _isBedSetupCalibration;
            set
            {
                SetProperty(ref _isBedSetupCalibration, value);
                _printServiceClient.IsBedOk(new TurnOnOFFFlag() { IsOn = value });
            }
        }

        private bool _isMaterialSetupCalibration;
        public bool isMaterialSetupCalibration
        {
            get => _isMaterialSetupCalibration;
            set
            {
                SetProperty(ref _isMaterialSetupCalibration, value);
                _printServiceClient.IsMaterialOk(new TurnOnOFFFlag() { IsOn = value });
            }
        }

        private bool _isNozzleSetupCalibration;
        public bool isNozzleSetupCalibration
        {
            get => _isNozzleSetupCalibration;
            set
            {
                SetProperty(ref _isNozzleSetupCalibration, value);
                _printServiceClient.IsNozzlesOk(new TurnOnOFFFlag() { IsOn = value });
            }
        }

        private string _SelectMaterialError;
        public string SelectMaterialError
        {
            get => _SelectMaterialError;
            set => SetProperty(ref _SelectMaterialError, value);
        }

        

        #endregion

        #region Commands
        private void ConfigureMachineSetupCommands()
        {
            _RunPreHeat = new DelegateCommand(async p => await StartPreheat(p), (object o) => true);
            _selectFile = new DelegateCommand(OnSelectFile, (object o) => true);
            _CompleteSelectMaterial = new DelegateCommand(SelectMaterialsDialogOK, (object o) => true);
            _CompleteSelectConfiguration = new DelegateCommand(CompleteSelectConfigurationDialogComplete, (object o) => true);
            _startCalibration = new DelegateCommand(async p => await OnStartCalibration(p), (object o) => true);
            _ShowStartCalibration = new DelegateCommand(async p => await OnShowStartCalibration(p), (object o) => true);
            _HideStartCalibration = new DelegateCommand(async p => await OnHideStartCalibration(p), (object o) => true);

           

         


        }

        public ICommand RunPreHeat => _RunPreHeat;
        private DelegateCommand _RunPreHeat;

        public ICommand CancelPreHeat => _CancelPreHeat;
        private DelegateCommand _CancelPreHeat;

        public ICommand CompleteSelectMaterial => _CompleteSelectMaterial;
        private DelegateCommand _CompleteSelectMaterial;

        public ICommand CompleteSelectConfiguration => _CompleteSelectConfiguration;
        private DelegateCommand _CompleteSelectConfiguration;

        private DelegateCommand _selectFile;
        public ICommand SelectFile => _selectFile;


        private DelegateCommand _startCalibration;
        public ICommand StartCalibration => _startCalibration;

        private DelegateCommand _ShowStartCalibration;
        public ICommand ShowStartCalibration => _ShowStartCalibration;

        private DelegateCommand _HideStartCalibration;
        public ICommand HideStartCalibration => _HideStartCalibration;


        #endregion

        private CancellationTokenSource cancellationTokenPreheat;


        #region Dialogs

        private void ConfigureMachineSetupDialogs()
        {
            _dialogPreHeatRunningContent = _dialogResolver.Resolve("Dialog_PreHeatRunning");

            _dialogSelectMaterialContent = _dialogResolver.Resolve("Dialog_SelectMaterial");

            _dialogSelectSetupParametersContent = _dialogResolver.Resolve("Dialog_SelectSetupParameters");

            _dialogSetupCheckListCalibrateContent = _dialogResolver.Resolve("Dialog_SetupCheckListCalibrate");
        }
        private UserControl _dialogPreHeatRunningContent;
        private UserControl _dialogSelectMaterialContent;
        private UserControl _dialogSelectSetupParametersContent;
        private UserControl _dialogSetupCheckListCalibrateContent;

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
            //check if exist a previous preheat running
            if (cancellationTokenPreheat is not null)
            {
                cancellationTokenPreheat.Cancel();
            }
            cancellationTokenPreheat = new CancellationTokenSource();
            var preHeatStream = _printServiceClient.PreHeat(new PreHeatConfiguration() { TargetTemperature = SelectedsetupParameters.Chamber["PreHeatTemp"] }, cancellationToken: cancellationTokenPreheat.Token);
            //  await _dialogCoordinator.Show( _dialogPreHeatRunningContent);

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
                    MessageQueue.Enqueue($"Message PreHeat Running Remaining time {RemainingTime} minutes", "Cancel", () => CancelPreheat());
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
            cancellationTokenPreheat = null;
        }

        public void CancelPreheat()
        {
            cancellationTokenPreheat?.Cancel();
            MessageQueue.Clear();
            // _dialogCoordinator.Close( null);
        }

        private async void SelectMaterialsDialogOK(object obj)
        {
            SelectMaterialError = string.Empty;
            if (SelectedMaterialT0 is null || SelectedMaterialT1 is null)
            {
                SelectMaterialError = "Please select the material for both toolheads.";
                return;
            }
            _dialogCoordinator.Close(null);
            var tcs = _dialogSelectMaterialContent.Tag as TaskCompletionSource<bool>;
            tcs?.TrySetResult(true);
        }

        private async void CompleteSelectConfigurationDialogComplete(object obj)
        {
            _dialogCoordinator.Close(null);
            var tcs = _dialogSelectSetupParametersContent.Tag as TaskCompletionSource<bool>;
            tcs?.TrySetResult(true);
        }


        private async void OnSelectFile(object obj)
        {
            SetupParameters = null;
            UseFileConfiguration = true;
            _SelectedsetupParameters = null;

            ShowPrintProgress = Visibility.Collapsed;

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
                    _SelectedFileFullPath = filePath;
                    _maintenanceServiceClient.SelectFile(new SelectFileMsg() { FileName = filePath });
                    var parameters = await _maintenanceServiceClient.GetMetaDataAsync(new SelectFileMsg() { FileName = filePath });
                    var setup = ParseMachineSetupParameters(parameters);

                    SetupParameters = setup;

                    if (SetupParameters.isHeadsConfigured)
                    {
                        SelectedNozzleT0 = AllNozzleList.Where(D => D.Name == SetupParameters.Heads[0].Nozzle).FirstOrDefault();
                        if (SelectedNozzleT0 == null)
                        {
                            throw new Exception($"The requested T0 nozzle \"{SetupParameters.Heads[0].Nozzle}\" cannot be found in the database. ");
                        }
                        SelectedNozzleT1 = AllNozzleList.Where(D => D.Name == SetupParameters.Heads[1].Nozzle).FirstOrDefault();
                        if (SelectedNozzleT1 == null)
                        {
                            throw new Exception($"The requested T1 nozzle \"{SetupParameters.Heads[1].Nozzle}\" cannot be found in the database. ");
                        }
                        SelectedMaterialT0 = AllMaterialsList.Where(D => D.Name == SetupParameters.Heads[0].Material).FirstOrDefault();
                        if (SelectedMaterialT0 == null)
                        {
                            throw new Exception($"The requested T0 material \"{SetupParameters.Heads[0].Material}\" cannot be found in the database. ");
                        }
                        SelectedMaterialT1 = AllMaterialsList.Where(D => D.Name == SetupParameters.Heads[1].Material).FirstOrDefault();
                        if (SelectedMaterialT1 == null)
                        {
                            throw new Exception($"The requested T1 material \"{SetupParameters.Heads[1].Material}\" cannot be found in the database. ");
                        }

                        SetupParameters.Heads[0].Nozzle = SelectedNozzleT0.Name;
                        SetupParameters.Heads[1].Nozzle = SelectedNozzleT1.Name;
                        SetupParameters.Heads[0].Material = SelectedMaterialT0.Name;
                        SetupParameters.Heads[1].Material = SelectedMaterialT1.Name;

                    }

                    SelectedFile = Path.GetFileName(filePath);

                    if (!SetupParameters.isHeadsConfigured)
                    {
                        await DisplaySelectMaterialDialog();
                    }

                    var dashboardTO = await _materialManagmentServiceclient.GetMaterialSpecificationAsync(new GetMaterialSpecificationRequest()
                    {
                        Material = SelectedMaterialT0.Name,
                        Nozzle = SelectedNozzleT0.Name
                    });

                    var dashboardT1 = await _materialManagmentServiceclient.GetMaterialSpecificationAsync(new GetMaterialSpecificationRequest()
                    {
                        Material = SelectedMaterialT1.Name,
                        Nozzle = SelectedNozzleT1.Name
                    });
                    var NozzleT0Setup = ParseMachineSetupParameters(dashboardTO);
                    var NozzleT1Setup = ParseMachineSetupParameters(dashboardT1);
                    //Add Head1 to setup
                    NozzleT0Setup.Heads.Add(NozzleT1Setup.Heads.FirstOrDefault());
                    setup.Bed.BedType = NozzleT0Setup.Bed.BedType;
                    _SelectedsetupParameters = NozzleT0Setup;

                    if (SetupParameters.isHeadsConfigured)
                    {
                        // await ValidateAndDisplayDiferences(SetupParameters, _SelectedsetupParameters);
                        foreach (var param in SetupParameters.Bed.Parameters)
                        {
                            if (_SelectedsetupParameters.Bed.Parameters.ContainsKey(param.Key))
                            {
                                _SelectedsetupParameters.Bed.Parameters[param.Key] = param.Value;

                            }
                        }

                        foreach (var param in SetupParameters.Chamber)
                        {
                            if (_SelectedsetupParameters.Chamber.ContainsKey(param.Key))
                            {
                                _SelectedsetupParameters.Chamber[param.Key] = param.Value;

                            }
                        }
                    }

                    //Enable Heaters
                    if (_SelectedsetupParameters.Bed.Parameters.ContainsKey("PreHeatTemp"))
                    {
                        OnSetBedTemperature(_SelectedsetupParameters.Bed.Parameters["PreHeatTemp"]);
                    }

                    if (_SelectedsetupParameters.Chamber.ContainsKey("PreHeatTemp"))
                    {
                        OnSetChamberTemperature(_SelectedsetupParameters.Chamber["PreHeatTemp"]);
                    }

                    int id = 0;
                    foreach (var tool in _SelectedsetupParameters.Heads)
                    {
                        if (tool.Parameters.ContainsKey("PreHeatTemp"))
                        {
                            OnSetNozzleTemperature(tool.Parameters["PreHeatTemp"], id);
                        }
                        id++;
                    }


                    await ValidatePrinterMaterialSetupConfigurationAsync();

                    //Setup Preheat
                    await StartPreheat(null);

                }

            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Select File:\n {ex.Message}");
            }
        }

        public async Task ValidateAndDisplayDiferences(SetupParameters fileParameters, SetupParameters dashboardParameters)
        {
            CompareLogic comparer = new CompareLogic(new ComparisonConfig() { IgnoreCollectionOrder = true });
            comparer.Config.IgnoreProperty<SetupParameters>(x => x.Heads);
            comparer.Config.IgnoreProperty<SetupParameters>(x => x.HadSetup);
            comparer.Config.IgnoreProperty<SetupParameters>(x => x.isHeadsConfigured);
            comparer.Config.IgnoreProperty<SetupParameters>(x => x.isBedConfigured);
            comparer.Config.IgnoreProperty<SetupParameters>(x => x.isChamberrConfigured);

            ComparisonResult result = comparer.Compare(fileParameters, dashboardParameters);
            GcodeHeader = JsonConvert.SerializeObject(fileParameters, Formatting.Indented);
            DatabaseParameters = JsonConvert.SerializeObject(dashboardParameters, Formatting.Indented);
            if (!result.AreEqual)
            {

                var tcs = new TaskCompletionSource<bool>();
                _dialogSelectSetupParametersContent.Tag = tcs;
                await _dialogCoordinator.Show(_dialogSelectSetupParametersContent);
                await tcs.Task;
                if (UseFileConfiguration)
                {
                    // _SelectedsetupParameters = fileParameters;

                    foreach (var param in fileParameters.Bed.Parameters)
                    {
                        if (_SelectedsetupParameters.Bed.Parameters.ContainsKey(param.Key))
                        {
                            _SelectedsetupParameters.Bed.Parameters[param.Key] = param.Value;

                        }
                    }

                    foreach (var param in fileParameters.Chamber)
                    {
                        if (_SelectedsetupParameters.Chamber.ContainsKey(param.Key))
                        {
                            _SelectedsetupParameters.Chamber[param.Key] = param.Value;

                        }
                    }


                }
            }
        }

        public async Task DisplaySelectMaterialDialog()
        {
            var tcs = new TaskCompletionSource<bool>();
            _dialogSelectMaterialContent.Tag = tcs;
            await _dialogCoordinator.Show(_dialogSelectMaterialContent);
            await tcs.Task;
        }

        public async Task DisplaySelectTempDialog()
        {
            var tcs = new TaskCompletionSource<bool>();
            _dialogSelectMaterialContent.Tag = tcs;
            await _dialogCoordinator.Show(_dialogSelectMaterialContent);
            await tcs.Task;
        }

        public SetupParameters ParseMachineSetupParameters(MachineSetupParameters parameters)
        {
            var setup = new SetupParameters();
            if (parameters.Bed is not null)
            {
                setup.Bed.BedType = parameters.Bed.BedType;
                foreach (var item in parameters.Bed.Parameters)
                {
                    setup.Bed.Parameters.Add(item.Key, item.Value);
                }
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




        public async Task OnShowStartCalibration(object obj)
        {
            isMaterialSetupCalibration = !WarnigChangeCanisterButton;
            isNozzleSetupCalibration = !WarnigChangeNozzleButton;
            isBedSetupCalibration = !WarnigChangeBedTypeButton;
            await _dialogCoordinator.Show(_dialogSetupCheckListCalibrateContent);
        }

        public async Task OnHideStartCalibration(object obj)
        {
            _dialogCoordinator.Close(null);
            isMaterialSetupCalibration = false;
            isNozzleSetupCalibration = false;
            isBedSetupCalibration = false;
        }

        public async Task OnStartCalibration(object obj)
        {
            try
            {
                if ((!isBedSetupCalibration) || !isNozzleSetupCalibration || !isMaterialSetupCalibration)
                {
                    _dialogCoordinator.ShowWarning("End Setup", "Please configure Bed and Nozzle Before Continue");
                    return;
                }
                _dialogCoordinator.Close(null);
                UpdateStatusAllButtons(false);
                await _maintenanceServiceClient.StartCalibrationAsync(new Google.Protobuf.WellKnownTypes.Empty());
                UpdateStatusAllButtons(true);
            }
            catch (OperationCanceledException ex)
            {
            }
            catch (Exception ex)
            {
                UpdateStatusAllButtons(true);
                if (ex.Message.Contains("System.OperationCanceledException")) {
                    return; 
                }
                _dialogCoordinator.ShowError("Error message", $"Error on Start Calibration:\n {ex.Message}");
            }

        }

        public List<MaterialModelDTO> FillMaterialsByNozzle(NozzleModelDTO nozzle)
        {
            if (nozzle is null)
            {
                return null;
            }
            var material = _materialManagmentServiceclient.GetMaterialsByNozzle(new GetNozzle() { Id = nozzle.Name });
            return material.Materials.ToList();
        }

    }
}

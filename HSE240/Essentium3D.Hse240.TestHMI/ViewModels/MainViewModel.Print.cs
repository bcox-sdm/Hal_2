using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Enums;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.DirectoryServices.Protocols;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties
        private Visibility _ShowPrintProgress = Visibility.Collapsed;
        public Visibility ShowPrintProgress
        {
            get => _ShowPrintProgress;
            set => SetProperty(ref _ShowPrintProgress, value);
        }


        private bool _BeginPrintEnabled;
        public bool BeginPrintEnabled
        {
            get => _BeginPrintEnabled;
            set => SetProperty(ref _BeginPrintEnabled, value);
        }

        private double? _Percentage = 0;
        public double? Percentage
        {
            get => _Percentage;
            set => SetProperty(ref _Percentage, value);
        }

        private double? _CurrentLine;
        public double? CurrentLine
        {
            get => _CurrentLine;
            set => SetProperty(ref _CurrentLine, value);
        }

        private double? _TotalLines;
        public double? TotalLines
        {
            get => _TotalLines;
            set => SetProperty(ref _TotalLines, value);
        }

        private DateTime? _StartPrintTime;
        public DateTime? StartPrintTime
        {
            get => _StartPrintTime;
            set => SetProperty(ref _StartPrintTime, value);
        }

        private TimeSpan? _ElapsedPrintTime;
        public TimeSpan? ElapsedPrintTime
        {
            get => _ElapsedPrintTime;
            set => SetProperty(ref _ElapsedPrintTime, value);
        }

        private Visibility _ShowPause = Visibility.Collapsed;
        public Visibility ShowPause
        {
            get => _ShowPause;
            set => SetProperty(ref _ShowPause, value);
        }

        private Visibility _ShowCancelAndResume = Visibility.Collapsed;
        public Visibility ShowCancelAndResume
        {
            get => _ShowCancelAndResume;
            set => SetProperty(ref _ShowCancelAndResume, value);
        }
        private Visibility _ShowPauseSecction = Visibility.Collapsed;
        public Visibility ShowPauseSecction
        {
            get => _ShowPauseSecction;
            set => SetProperty(ref _ShowPauseSecction, value);
        }

        private Visibility _ShowPrintingTime = Visibility.Visible;
        public Visibility ShowPrintingTime
        {
            get => _ShowPrintingTime;
            set => SetProperty(ref _ShowPrintingTime, value);
        }

        private Visibility _ShowFileProgress = Visibility.Visible;
        public Visibility ShowFileProgress
        {
            get => _ShowFileProgress;
            set => SetProperty(ref _ShowFileProgress, value);
        }


        #endregion

        #region Commands

        private void ConfigureBuildCommands()
        {
            _StartPrint = new DelegateCommand(async p => await StartPrint(p), (object o) => true);
            _PausePrint = new DelegateCommand(async p => await PausePrintMethod(p), (object o) => true);
            _CancelPrint = new DelegateCommand(async p => await CancelPrintMethod(p), (object o) => true);
            _ResumePrint = new DelegateCommand(async p => await ResumePrintMethod(p), (object o) => true);
        }
        public ICommand StartPrintCommand => _StartPrint;
        private DelegateCommand _StartPrint;


        public ICommand PausePrintCommand => _PausePrint;
        private DelegateCommand _PausePrint;

        public ICommand CancelPrintCommand => _CancelPrint;
        private DelegateCommand _CancelPrint;

        public ICommand ResumePrintCommand => _ResumePrint;
        private DelegateCommand _ResumePrint;
        #endregion

        #region Dialogs
        #endregion

        #region Properties 

        #endregion

        AsyncServerStreamingCall<PrintStatus> printStream = null;
        Task processPrinting;
        public async Task StartPrint(object obj)
        {
            if (processPrinting is not null)
            {
                return;
            }
            printStream = _printServiceClient.StartPrinting(new API.gRPC.StartPrintingMessage() { File = _SelectedFileFullPath });
            processPrinting = ProcessPrintStream(printStream);
            await processPrinting;
            processPrinting = null;
        }

        public void HidePrintingSectionsValues(MainState state)
        {
            if (state == MainState.PAUSED)
            {
                ShowCancelAndResume = Visibility.Visible;
            }
            else
            {
                ShowCancelAndResume = Visibility.Collapsed;
            }

            if (state == MainState.PRINTING)
            {
                ShowPause = Visibility.Visible;
            }
            else
            {
                ShowPause = Visibility.Collapsed;
            }

            if (state == MainState.PRINTING || state == MainState.PAUSED || state == MainState.PAUSING)
            {
                ShowPauseSecction = Visibility.Visible;
                ShowPrintProgress = Visibility.Visible;
                ShowPrintingTime = Visibility.Visible;
                ShowFileProgress = Visibility.Visible;
            }
            else
            {
                ShowPauseSecction = Visibility.Collapsed;
                ShowFileProgress = Visibility.Collapsed;
            }

            BeginPrintEnabled = state == MainState.STANDBY;
        }

        public async Task PausePrintMethod(object obj)
        {
            await _printServiceClient.PauseAsync(new Google.Protobuf.WellKnownTypes.Empty());
        }

        public async Task CancelPrintMethod(object obj)
        {
            try
            {
                if (PrinterState == MainState.PRINTING)
                {
                    await _printServiceClient.PauseAsync(new Google.Protobuf.WellKnownTypes.Empty());
                }
                
                await _printServiceClient.CancelAsync(new Google.Protobuf.WellKnownTypes.Empty());
                _syncContext.Post(delegate
                {
                    this.navigationServiceEx.Navigate(new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute));
                }, null);
            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                    return;
                var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                await ProcessRpcExceptionsGlobal(ex);
            }
        }

        public async Task ResumePrintMethod(object obj)
        {
            if (processPrinting is not null)
            {
                return;
            }
            var printStream = _printServiceClient.ResumePrinting(new Google.Protobuf.WellKnownTypes.Empty());
            processPrinting = ProcessPrintStream(printStream);
            await processPrinting;
            processPrinting = null;
        }

        private async Task ProcessPrintStream(AsyncServerStreamingCall<PrintStatus> preHeatStream)
        {
            try
            {
                Percentage = 0;
                CurrentLine = 0;
                TotalLines = 0;
                StartPrintTime = DateTime.Now;
                ElapsedPrintTime = DateTime.Now - DateTime.Now;
                while (await preHeatStream.ResponseStream.MoveNext())
                {
                    var current = preHeatStream.ResponseStream.Current;
                    Percentage = current.Percentage;
                    CurrentLine = current.CurrentLine;
                    TotalLines = current.TotalLines;
                    StartPrintTime = current.StartTime.ToDateTime();
                    ElapsedPrintTime = current.ElapsedTime.ToTimeSpan();
                }

            }
            catch (RpcException ex)
            {
                if (ex.StatusCode == StatusCode.Cancelled)
                    return;
                var essentiumCode = ex.Trailers.Where(d => d.Key == "essentiumcode").Select(D => int.Parse(D.Value)).FirstOrDefault();
                switch (essentiumCode)
                {
                    case 70101:
                        _dialogCoordinator.ShowError("Error", "File Not Found");
                        break;
                    case 70102:
                        _dialogCoordinator.ShowError("Error", "Please home the machine before print");
                        break;
                    case 70103:
                        _dialogCoordinator.ShowError("Error", "Please Calibrate the machine before print");
                        break;
                    case 70104:
                        _dialogCoordinator.ShowError("Error", "Please load Material on the toolheads");
                        break;
                    default:
                        await ProcessRpcExceptionsGlobal(ex);
                        break;
                }
            }
            printStream?.Dispose();
            printStream = null;
        }
    }
}

using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Grpc.Core;
using System;
using System.Collections.Generic;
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

        private double? _Percentage=0;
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
        #endregion

        #region Commands

        private void ConfigureBuildCommands()
        {
            _StartPrint = new DelegateCommand(async p => await StartPrint(p), (object o) => true);
        }
        public ICommand StartPrintCommand => _StartPrint;
        private DelegateCommand _StartPrint;
        #endregion

        #region Dialogs
        #endregion

        #region Properties 

        #endregion

        public async Task StartPrint(object obj)
        {
              var printStream = _printServiceClient.StartPrinting(new API.gRPC.StartPrintingMessage() { File = _SelectedFileFullPath });
            await ProcessPrintStream(printStream);
        }

        private async Task ProcessPrintStream(AsyncServerStreamingCall<PrintStatus> preHeatStream)
        {
            try
            {
                ShowPrintProgress = Visibility.Visible;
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
                    default:
                        await ProcessRpcExceptionsGlobal(ex);
                        break;
                }
            }
            ShowPrintProgress = Visibility.Collapsed;
        }
    }
}

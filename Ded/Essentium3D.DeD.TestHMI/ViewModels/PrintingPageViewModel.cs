using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Internal.Domain.Enums;
using System.Windows;

namespace Essentium3D.DeD.TestHMI.ViewModels
{
    public class PrintingPageViewModel : ViewModelBase, IDescribe
    {
        public PrintingPageViewModel(bool RunTask)
        {
            if (RunTask)                                     // Will be null if instantiated for unit tests
            {
                GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
                GatedEventBase.Subscribe(AppEvents.SelectFileResponse, SelectFileResponseHandler);
            }
        }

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

        private string _SelectedFile;
        public string SelectedFile
        {
            get => _SelectedFile;
            set => SetProperty(ref _SelectedFile, value);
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

        #region Dialogs

        #endregion

        #region Properties 

        #endregion

        private string _PrinterStateStr;
        public string PrinterStateStr
        {
            get => _PrinterStateStr;
            set => SetProperty(ref _PrinterStateStr, value);
        }

        public void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterStateStr = AttributeHelpers.GetAttributesForEnum(Args.PrinterState);
            if (Args.PrinterState == MainState.PAUSED)
            {
                ShowCancelAndResume = Visibility.Visible;
            }
            else
            {
                ShowCancelAndResume = Visibility.Collapsed;
            }

            if (Args.PrinterState == MainState.PRINTING)
            {
                ShowPause = Visibility.Visible;
            }
            else
            {
                ShowPause = Visibility.Collapsed;
            }

            if (Args.PrinterState == MainState.PRINTING || Args.PrinterState == MainState.PAUSED || Args.PrinterState == MainState.PAUSING)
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

            BeginPrintEnabled = Args.PrinterState == MainState.STANDBY;
        }

        public void SelectFileResponseHandler(IDescribe Sender, GatedEventBase ThisEvent, Int2String2Args Args)
        {
            if (Args.S != "")
            {
                SelectedFile = Args.S;
                TotalLines = Args.I;
            }
        }

        public string Describe(string Preface) { return $"{Preface}PrintingPage"; }

    }
}

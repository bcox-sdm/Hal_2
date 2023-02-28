using Essentium3D.Hse240.API.gRPC;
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
using System.Threading;
using System.Windows.Controls;
using Grpc.Core;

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

        #endregion

       

        #region Commands
        public ICommand RunPreHeat => _RunPreHeat;
        public ICommand CancelPreHeat => _CancelPreHeat;

        private readonly DelegateCommand _RunPreHeat;
        private readonly DelegateCommand _CancelPreHeat;
        #endregion

        private CancellationTokenSource cancellationTokenPreheat;
       
        private UserControl _dialogPreHeatRunningContent;
        private CustomDialog _dialogPreHeatRunningSession;
        private async void StartPreheat(object obj)
        {
            cancellationTokenPreheat = new CancellationTokenSource();
            var preHeatStream = _printServiceClient.PreHeat(new PreHeatConfiguration() { TargetTemperature = 40 }, cancellationToken: cancellationTokenPreheat.Token);
            await _dialogCoordinator.ShowMetroDialogAsync(this, _dialogPreHeatRunningSession);
            while (await preHeatStream.ResponseStream.MoveNext() && !cancellationTokenPreheat.IsCancellationRequested)
            {
                var remaining = preHeatStream.ResponseStream.Current;
                RemainingTime = remaining.RemaningTimeMinutes;
            }
        }

        private async void CancelPreheat(object obj) {
            cancellationTokenPreheat.Cancel();
            await _dialogCoordinator.HideMetroDialogAsync(this, _dialogPreHeatRunningSession);
        }


    }
}

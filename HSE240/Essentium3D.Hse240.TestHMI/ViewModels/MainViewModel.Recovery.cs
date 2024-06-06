using Essentium3D.DesktopApps.Domain;
using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        private bool _isEnableRecoveryButton = true;
        public bool isEnableRecoveryButton
        {
            get => _isEnableRecoveryButton;
            set => SetProperty(ref _isEnableRecoveryButton, value);
        }


        private void ConfigureRecoveryCommands()
        {
            _TryToRecover = new DelegateCommand(async p => await TryToRecoverMethod(p), (object o) => true);

        }

        public ICommand TryToRecover => _TryToRecover;
        private DelegateCommand _TryToRecover;



        public async Task TryToRecoverMethod(object obj)
        {
            isEnableRecoveryButton = false;

            try
            {

                await _recoveryserviceClient.TryRecoverAsync(new Google.Protobuf.WellKnownTypes.Empty());
                if (this.PrinterState != Internal.Domain.Enums.MainState.RECOVERING)
                {
                    _syncContext.Post(delegate
                    {
                        this.navigationServiceEx.Navigate(new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute));
                    }, null);

                }
            }
            catch (Exception ex)
            {

            }
            isEnableRecoveryButton = true;
        }

        public async Task TryToRecoverSmallMethod(object? obj)
        {
            try
            {
                if (this.PrinterState != Internal.Domain.Enums.MainState.RECOVERING)
                {
                    return;
                }

                await _recoveryserviceClient.TryRecoverWithOutChangeStateAsync(new Google.Protobuf.WellKnownTypes.Empty());
                if (this.PrinterState != Internal.Domain.Enums.MainState.RECOVERING)
                {
                    _syncContext.Post(delegate
                    {
                        this.navigationServiceEx.Navigate(new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute));
                    }, null);

                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}

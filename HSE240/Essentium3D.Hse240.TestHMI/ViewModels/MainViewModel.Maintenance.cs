using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Essentium3D.DesktopApps.Domain;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        private readonly DelegateCommand _GoToGeneral;
        public ICommand GoToGeneral => _GoToGeneral;

        private void OnGoToGeneral(object obj)
        {
            MessageBox.Show("Missing to Implement");
        }

        private readonly DelegateCommand _ExitMaintenance;
        public ICommand ExitMaintenance => _ExitMaintenance;

        private void OnExitMaintenance(object obj)
        {
            //Just to test while moving IOBoardStatus to stream
            SafetyStatus = _generalServiceClient.GetIOBoardStatus(new Google.Protobuf.WellKnownTypes.Empty()).SafetyChecks.ToString();
        }
    }
}

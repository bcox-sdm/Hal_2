using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties

        #endregion

        #region Commands

        private readonly DelegateCommand _testCommand;
        public ICommand TestCommand => _testCommand;

        private void OnTestCommand(object obj)
        {
            MessageBox.Show("Testing Delegate Command", "Testing Command Succesfull", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        #endregion

    }
}

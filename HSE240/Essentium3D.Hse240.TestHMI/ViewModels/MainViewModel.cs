using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI
{
    public partial class MainViewModel : ViewModelBase, IDisposable
    {

        #region Notify Properties


        private string _Status;
        public string Status
        {
            get => _Status;
            set => SetProperty(ref _Status, value);
        }


        #endregion  

        public void Dispose()
        {
            
        }
    }
}

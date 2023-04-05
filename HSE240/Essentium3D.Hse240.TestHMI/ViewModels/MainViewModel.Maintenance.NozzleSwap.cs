using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Notify Properties
        private int? _NozzleSwapTransationIndex;
        public int? NozzleSwapTransationIndex
        {
            get => _NozzleSwapTransationIndex;
            set => SetProperty(ref _NozzleSwapTransationIndex, value);
        }
        #endregion
    }
}

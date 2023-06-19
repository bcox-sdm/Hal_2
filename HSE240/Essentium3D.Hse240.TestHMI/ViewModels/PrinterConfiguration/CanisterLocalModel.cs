using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration
{
    public class CanisterLocalModel : ViewModelBase
    {
        private long _Index;
        public long Index { get => _Index; set => SetProperty(ref _Index, value); }
        private string _NameIdentification;
        public string NameIdentification { get => _NameIdentification; set => SetProperty(ref _NameIdentification, value); }
        private string _Material;
        public string Material { get => _Material; set => SetProperty(ref _Material, value); }

        private string _Status;
        public string Status { get => _Status; set => SetProperty(ref _Status, value); }
    }
}

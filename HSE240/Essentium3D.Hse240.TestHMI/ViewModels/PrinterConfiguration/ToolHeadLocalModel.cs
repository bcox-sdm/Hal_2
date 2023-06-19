using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration
{
    public class ToolHeadLocalModel : ViewModelBase
    {
        public ToolHeadLocalModel() {
            RelayStatus = "Closed";
        }
        private string _ID;
        public string ID { get => _ID; set => SetProperty(ref _ID, value); }
        private string _Name;
        public string Name { get => _Name; set => SetProperty(ref _Name, value); }
        private long _Index;
        public long Index
        {
            get => _Index;
            set => SetProperty(ref _Index, value);

        }
        private string _NameIdentification;
        public string NameIdentification { get => _NameIdentification; set => SetProperty(ref _NameIdentification, value); }
        private string _Nozzle;
        public string Nozzle { get => _Nozzle; set => SetProperty(ref _Nozzle, value); }
        private string _Status;
        public string RelayStatus { get => _Status; set => SetProperty(ref _Status, value); }
        public List<CanisterLocalModel> Canisters { get; set; }
    }
}

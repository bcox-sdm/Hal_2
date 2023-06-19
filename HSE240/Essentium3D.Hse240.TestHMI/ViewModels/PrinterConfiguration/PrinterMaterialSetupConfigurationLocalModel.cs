using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration
{
    public class PrinterMaterialSetupConfigurationLocalModel : ViewModelBase
    {
        private string _Model;
        public string Model
        {
            get => _Model;
            set => SetProperty(ref _Model, value);
        }

        private string _Desciption;
        public string Desciption
        {
            get => _Desciption;
            set => SetProperty(ref _Desciption, value);

        }
        private string _BedTypeID;
        public string BedTypeID
        {
            get => _BedTypeID;
            set => SetProperty(ref _BedTypeID, value);

        }
        private string _BedType;
        public string BedType
        {
            get => _BedType;
            set => SetProperty(ref _BedType, value);

        }

        public List<ToolHeadLocalModel> ToolHeads { get;set; }

        public List<CanisterLocalModel> Canisters => this.ToolHeads.SelectMany(TH => TH.Canisters).ToList();
    }
}

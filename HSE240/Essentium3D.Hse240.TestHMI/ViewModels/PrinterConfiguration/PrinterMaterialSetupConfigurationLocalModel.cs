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
        public string Model {  get; set; }
        public string Desciption { get;set; }
        public string BedTypeID { get; set; }
        public string BedType { get; set; }

        public List<ToolHeadLocalModel> ToolHeads { get;set; }

        public List<CanisterLocalModel> Canisters => this.ToolHeads.SelectMany(TH => TH.Canisters).ToList();
    }
}

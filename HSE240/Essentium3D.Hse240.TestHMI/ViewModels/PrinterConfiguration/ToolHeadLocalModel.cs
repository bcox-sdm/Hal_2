using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration
{
    public  class ToolHeadLocalModel : ViewModelBase
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public long Index { get; set; }
        public string NameIdentification { get; set; }
        public string Nozzle { get; set; }
        public string Status { get; set; }
        public List<CanisterLocalModel> Canisters { get; set; }
    }
}

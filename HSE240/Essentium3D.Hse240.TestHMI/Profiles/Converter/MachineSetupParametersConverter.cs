using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Internal.Domain.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Profiles.Converter
{
    public class MachineSetupParametersConverter : ITypeConverter<PrinterMaterialSetupConfigurationLocalModel, PrinterMaterialSetupConfiguration>
    {
        public PrinterMaterialSetupConfiguration Convert(PrinterMaterialSetupConfigurationLocalModel source, PrinterMaterialSetupConfiguration destination, ResolutionContext context)
        {
            throw new NotImplementedException();
        }
    }
}

using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Profiles.Converter;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Profiles
{
    public class PrinterConfigurationProfile : Profile
    {
        public PrinterConfigurationProfile()
        {

            CreateMap<CanisterModel, CanisterLocalModel>();
            CreateMap<ToolHeadModel, ToolHeadLocalModel>();
            CreateMap<PrinterMaterialSetupConfiguration, PrinterMaterialSetupConfigurationLocalModel>();


            CreateMap<CanisterLocalModel, CanisterModel>();
            CreateMap<ToolHeadLocalModel, ToolHeadModel>();
            CreateMap<PrinterMaterialSetupConfigurationLocalModel, PrinterMaterialSetupConfiguration>();

            CreateMap< SetupParameters, MachineSetupParameters>().ConvertUsing<MachineSetupParametersConverter>();

        }
    }
}

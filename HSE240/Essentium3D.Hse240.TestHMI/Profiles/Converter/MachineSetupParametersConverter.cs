using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels.PrinterConfiguration;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Profiles.Converter
{
    public class MachineSetupParametersConverter : ITypeConverter<SetupParameters, MachineSetupParameters>
    {
        public MachineSetupParameters Convert(SetupParameters source, MachineSetupParameters destination, ResolutionContext context)
        {
            destination = new MachineSetupParameters();
            destination.Chamber.AddRange(source.Chamber.Select(D=>new KeyValue(){ Key = D.Key, Value= D.Value }));

            destination.Bed = new API.gRPC.BedSetup();
            destination.Bed.BedType = source.Bed.BedType;
            destination.Bed.Parameters.AddRange(source.Bed.Parameters.Select(D => new KeyValue() { Key = D.Key, Value = D.Value }));


            source.Heads.ForEach(head =>
            {
                API.gRPC.HeadSetup headSetup = new API.gRPC.HeadSetup();
                headSetup.Material = head.Material;
                headSetup.Nozzle = head.Nozzle;
                headSetup.Parameters.AddRange(head.Parameters.Select(D => new KeyValue() { Key = D.Key, Value = D.Value }));
                destination.Heads.Add(headSetup);
            });
            return destination;
        }
    }
}

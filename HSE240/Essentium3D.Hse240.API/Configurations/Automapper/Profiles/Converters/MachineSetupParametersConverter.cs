using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Model.DTO;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles.Converters
{
    public class MachineSetupParametersConverter : ITypeConverter<MaterialSpecificationDTO, MachineSetupParameters>
    {
        public MachineSetupParameters Convert(MaterialSpecificationDTO source, MachineSetupParameters destination, ResolutionContext context)
        {
            destination = new MachineSetupParameters();
            destination.Chamber.AddRange(context.Mapper.Map<List<KeyValue>>(source.ChamberSetup.Parameters));

            destination.Bed = new BedSetup();
            destination.Bed.BedType= source.BedSetup.BedType;
            destination.Bed.Parameters.AddRange(context.Mapper.Map<List<KeyValue>>(source.BedSetup.Parameters));

            HeadSetup headSetup= new HeadSetup();
            headSetup.Material = source.HeadSetup.Material;
            headSetup.Nozzle = source.HeadSetup.Nozzle;
            headSetup.Parameters.AddRange(context.Mapper.Map<List<KeyValue>>(source.HeadSetup.Parameters));
            destination.Heads.Add(headSetup);
            return destination; 
        }
    }
}

using AutoMapper;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.Model.MaterialManagment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrinterMaterialSetupConfigurationService : IPrinterMaterialSetupConfigurationService
    {
        private readonly IRepository<PrinterModel> _repository;
        private readonly IRepository<BedType> _repositoryBedType;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IRepository<Nozzle> _repositoryNozzle;
        private readonly IMapper _mapper;
        public PrinterMaterialSetupConfigurationService(IRepository<PrinterModel> repository
                                                        , IRepository<BedType> repositoryBedType
                                                        , IRepository<Material> repositoryMaterial
                                                        , IRepository<Nozzle> repositoryNozzle
                                                        , IMapper mapper
            )
        {
            _repository = repository;
            _repositoryBedType = repositoryBedType;
            _repositoryMaterial = repositoryMaterial;
            _repositoryNozzle = repositoryNozzle;
            _mapper = mapper;
        }


        public PrinterModelDTO Save(PrinterModelDTO printerModelDTO)
        {
            if (printerModelDTO is null)
            {
                throw new ArgumentNullException(nameof(printerModelDTO));
            }

            if (printerModelDTO.ToolHeads == null)
            {
                throw new ArgumentNullException(nameof(printerModelDTO.ToolHeads));
            }

            if (printerModelDTO.ToolHeads.Count < 2)
            {
                throw new ArgumentNullException(nameof(printerModelDTO.ToolHeads));
            }

            printerModelDTO.ToolHeads.ForEach(tl =>
            {
                if (tl.Canisters == null)
                {
                    throw new ArgumentNullException(nameof(tl.Canisters));
                }
                if (tl.Canisters.Count < 2)
                {
                    throw new ArgumentNullException(nameof(tl.Canisters));
                }
            });

            printerModelDTO.ToolHeads.ForEach(N => {
                if (string.IsNullOrEmpty(N.Nozzle)) { 
                 throw new EssentiumHSE240Exception(70013);
                }
            
            });

            if (string.IsNullOrEmpty(printerModelDTO.ToolHeads[0].Canisters[0].Material))
            {
                throw new EssentiumHSE240Exception(70014);
            }

            var printerModelDB = _repository.All().FirstOrDefault();
            var bedType = _repositoryBedType.Single(D => D.Type == printerModelDTO.BedTypeID);

            if (bedType is null)
            {
                throw new EssentiumHSE240Exception(70015);
            }

            _repository.Update(() =>
            {
                printerModelDB.BedType = bedType;

                printerModelDTO.ToolHeads.ForEach(tl =>
                {
                    var nozzle = _repositoryNozzle.Single(D => D.Name == tl.Nozzle);

                    if (nozzle is null)
                    {
                        throw new EssentiumHSE240Exception(70016);
                    }
                    var toolHead = printerModelDB.ToolHeads.FirstOrDefault(D => D.Index == tl.Index.ToString());
                    toolHead.Nozzle = nozzle;
                    tl.Canisters.ForEach(cn =>
                    {
                        var canister = toolHead.Canisters.FirstOrDefault(D => D.Index == cn.Index);
                        if (!string.IsNullOrEmpty(cn.Material))
                        {
                            var material = _repositoryMaterial.Single(D => D.Name == cn.Material);

                            if (material is null)
                            {
                                throw new EssentiumHSE240Exception(70017);
                            }
                            canister.Material = material;
                        }
                        else
                        {
                            canister.Material = null;
                        }
                    });
                });
            });
            return _mapper.Map<PrinterModelDTO>(printerModelDB);
        }

        public PrinterModelDTO Get()
        {
            var printerModelDB = _repository.All().FirstOrDefault();
            return _mapper.Map<PrinterModelDTO>(printerModelDB);
        }


    }
}

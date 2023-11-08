using AutoMapper;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using Remotion.Linq.Parsing.ExpressionVisitors.Transformation.PredefinedTransformations;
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


        public async Task<PrinterModelDTO> Save(PrinterModelDTO printerModelDTO)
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

            printerModelDTO.ToolHeads.ForEach(N =>
            {
                if (string.IsNullOrEmpty(N.Nozzle))
                {
                    throw new EssentiumHSE240Exception(70013);
                }

            });

            //if (string.IsNullOrEmpty(printerModelDTO.ToolHeads[0].Canisters[0].Material))
            //{
            //    throw new EssentiumHSE240Exception(70014);
            //}

            var printerModelDB = await _repository.All().Include(pm=> pm.ToolHeads).ThenInclude(tl=>tl.Canisters).FirstOrDefaultAsync();
            var bedType = await _repositoryBedType.Single(D => D.Type == printerModelDTO.BedTypeID);

            if (bedType is null)
            {
                throw new EssentiumHSE240Exception(70015);
            }

            printerModelDB.BedTypeId = bedType.Type;

            foreach (ToolHeadDTO tl in  printerModelDTO.ToolHeads)
            {
                var nozzle =  await _repositoryNozzle.Single(D => D.Name == tl.Nozzle);

                if (nozzle is null)
                {
                    throw new EssentiumHSE240Exception(70016);
                }
                var toolHead = printerModelDB.ToolHeads.FirstOrDefault(D => D.Index == tl.Index);
                toolHead.Nozzle = nozzle;
                foreach (CanisterDTO  cn in tl.Canisters)
                {
                    var canister = toolHead.Canisters.FirstOrDefault(D => D.Index == cn.Index);
                    if (!string.IsNullOrEmpty(cn.Material))
                    {
                        var material = await _repositoryMaterial.Single(D => D.Name == cn.Material);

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
                }
            }

            await _repository.Update(printerModelDB);


            return _mapper.Map<PrinterModelDTO>(printerModelDB);
        }

        public async Task<PrinterModelDTO> Get()
        {
            var printerModelDB = await _repository.All().Include(pm => pm.BedType)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl=>tl.Nozzle)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl => tl.Canisters)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl => tl.Canisters).ThenInclude(tl => tl.Material).FirstOrDefaultAsync();
            return _mapper.Map<PrinterModelDTO>(printerModelDB);
        }


        public async Task<ValidateMetaDataResults> ValidateMetaData(SetupParameters parameters)
        {
            ValidateMetaDataResults result = new ValidateMetaDataResults();
            var printerModelDB = await _repository.All().Include(pm => pm.BedType)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl => tl.Nozzle)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl => tl.Canisters)
                                                        .Include(pm => pm.ToolHeads).ThenInclude(tl => tl.Canisters).ThenInclude(tl => tl.Material).FirstOrDefaultAsync();
            var printerModel = _mapper.Map<PrinterModelDTO>(printerModelDB);

            var bedValidation = ValidateBedType(printerModel.BedType, parameters.Bed.BedType);
            result.BedTypeMessage = bedValidation.Item2;
            result.BedTypeOk = bedValidation.Item1;
            if (!bedValidation.Item1) {
                result.BedError = new ValidationError()
                {
                    Index = 0,
                    CurrentValue = printerModel.BedType,
                    ExpectedValue = parameters.Bed.BedType
                };
            }

            int toolHeadIndex = 0; 
            parameters.Heads.ForEach(Nozzle => {
                var Nozzle0Validation = ValidateToolHeadNozzle(printerModel.ToolHeads[toolHeadIndex].Nozzle, Nozzle.Nozzle, printerModel.ToolHeads[toolHeadIndex].Name);
                result.ToolHeadsOk = Nozzle0Validation.Item1 && result.ToolHeadsOk;
                if (!Nozzle0Validation.Item1)
                {
                    result.ToolHeadsMessage = result.ToolHeadsMessage + "\r\n" + Nozzle0Validation.Item2;
                    result.ToolHeadsErrors.Add(new ValidationError()
                    {
                        Index = toolHeadIndex,
                        CurrentValue = printerModel.ToolHeads[toolHeadIndex].Nozzle,
                        ExpectedValue = Nozzle.Nozzle
                    });
                }

                //material Validation
                var Canister0Validation = ValidateMaterial(printerModel.ToolHeads[toolHeadIndex].Canisters[0].Material, Nozzle.Material, printerModel.ToolHeads[toolHeadIndex].Canisters[0].NameIdentification,true);
                var Canister1Validation = ValidateMaterial(printerModel.ToolHeads[toolHeadIndex].Canisters[1].Material, Nozzle.Material, printerModel.ToolHeads[toolHeadIndex].Canisters[1].NameIdentification,false);
                result.MaterialsOk = Canister0Validation.Item1 && Canister1Validation.Item1 && result.ToolHeadsOk;
                if (!Canister0Validation.Item1 || !Canister1Validation.Item1)
                {
                    result.MaterialsMessage = result.MaterialsMessage + "\r\n" + Canister0Validation.Item2 + "\r\n" + Canister1Validation.Item2;
                }
                if (!Canister0Validation.Item1  )
                {
                    result.CanisterErrors.Add(new ValidationError()
                    {
                        Index = toolHeadIndex * 2 ,
                        CurrentValue = printerModel.ToolHeads[toolHeadIndex].Canisters[0].Material,
                        ExpectedValue = Nozzle.Material
                    });
                }
                if (!Canister1Validation.Item1)
                {
                    result.CanisterErrors.Add(new ValidationError()
                    {
                        Index = toolHeadIndex * 2+1,
                        CurrentValue = printerModel.ToolHeads[toolHeadIndex].Canisters[1].Material,
                        ExpectedValue = Nozzle.Material
                    });
                }

                toolHeadIndex++;
            });

            return result;
        }

        public Tuple<bool, string> ValidateBedType(string MachineSetupBedType, string RecomendedBedType)
        {
            if (string.IsNullOrEmpty(RecomendedBedType))
            {
                return new Tuple<bool, string>(true, string.Empty);
            }

            if (RecomendedBedType != MachineSetupBedType)
            {
                return new Tuple<bool, string>(false, $"The recommended Bed Type needs to be {RecomendedBedType}");
            }
            return new Tuple<bool, string>(true, string.Empty);
        }

        public Tuple<bool, string> ValidateToolHeadNozzle(string MachineSetupNozzle, string RecomendedNozzle,string ToolHeadID)
        {
            if (string.IsNullOrEmpty(RecomendedNozzle))
            {
                return new Tuple<bool, string>(true, string.Empty);
            }

            if (RecomendedNozzle != MachineSetupNozzle)
            {
                return new Tuple<bool, string>(false, $"The recommended Nozzle for the ToolHead {ToolHeadID} needs to be {RecomendedNozzle}");
            }
            return new Tuple<bool, string>(true, string.Empty);
        }

        public Tuple<bool, string> ValidateMaterial(string MachineSetupMaterial, string RecomendedMaterial, string CanisterID,bool NeedMaterial)
        {
            if (string.IsNullOrEmpty(RecomendedMaterial))
            {
                return new Tuple<bool, string>(true, string.Empty);
            }

            if (string.IsNullOrEmpty(MachineSetupMaterial) && !NeedMaterial)
            {
                return new Tuple<bool, string>(true, string.Empty);
            }

            if (RecomendedMaterial != MachineSetupMaterial)
            {
                return new Tuple<bool, string>(false, $"The recommended Material for the Canister {CanisterID} needs to be {RecomendedMaterial}");
            }
            return new Tuple<bool, string>(true, string.Empty);
        }

    }
}

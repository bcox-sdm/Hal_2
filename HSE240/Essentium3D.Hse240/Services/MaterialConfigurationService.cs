using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using DB = Essentium3D.Storage.Model.MaterialManagment;

namespace Essentium3D.Hse240.Services
{
    public class MaterialConfigurationService : IMaterialConfigurationService
    {
        private readonly IRepository<HeadSetup> _repositoryHeadSetup;
        private readonly IRepository<DB.PrinterModel> _repositoryPrinterModel;
        public MaterialConfigurationService(IRepository<HeadSetup> repositoryHeadSetup, IRepository<DB.PrinterModel> repositoryPrinterModel)
        {
            _repositoryHeadSetup = repositoryHeadSetup;
            _repositoryPrinterModel= repositoryPrinterModel;
        }

        public async Task<Double> GetValueOnToCanister0Async(string parameter)
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Index == 0).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.Index == 0).FirstOrDefault();
            return await GetParameterAsync(toolHead.NozzleId, canister.MaterialId, parameter);
        }

        public async Task<Double> GetParameterAsync(string nozzle, string material, string parameter)
        {

            var parameters = _repositoryHeadSetup.All().Where(PA => PA.NozzleId == nozzle && PA.MaterialId == material).SelectMany(S => S.Parameters);
            var parameterObj = await parameters.Where(pm => pm.Parameter == parameter).FirstOrDefaultAsync();
            return parameterObj.Value;
        }

        public Double GetValueOnToCanister0(string parameter)
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Index == 0).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.Index == 0).FirstOrDefault();
            if (string.IsNullOrEmpty(toolHead.NozzleId))
            {
                toolHead.NozzleId = "GEN_V_0.8";
            }
            if (string.IsNullOrEmpty(canister.MaterialId))
            {
                canister.MaterialId = "PCTG";
            }
            return GetParameter(toolHead.NozzleId, canister.MaterialId, parameter);
        }

        public Double GetParameter(string nozzle, string material, string parameter)
        {

            var parameters = _repositoryHeadSetup.All().Where(PA => PA.NozzleId == nozzle && PA.MaterialId == material).SelectMany(S => S.Parameters);
            var parameterObj =  parameters.Where(pm => pm.Parameter == parameter).FirstOrDefault();
            return parameterObj.Value;
        }
    }
}

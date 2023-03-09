using Essentium3D.Hse240.Error;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Storage.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public interface IMaterialManagmentService
    {
        Task CopyMaterialDashboard(NozzleModel Nozzle, MaterialModel Material, MaterialDashboardCreationModel model);
        Task<ICollection<MaterialModel>> GetAllMaterials();
        Task<ICollection<NozzleModel>> GetAllNozzles();
        Task<ICollection<MaterialModel>> GetMaterialsByNozzle(Guid Nozzle);
        Task<MaterialDashboardModel> GetMaterialSpecification(Guid Nozzle, Guid Material, Guid? Dashboard = null);
        Task ProcessCSV();
        Task UpdateMaterialDashboard(Guid Material, Guid Nozzle, MaterialDashboardModel model);
    }

    public class MaterialManagmentService : IMaterialManagmentService
    {
        private readonly MaterialManagmentAPI _materialManagmentAPI;
        public MaterialManagmentService(MaterialManagmentAPI materialManagmentAPI)
        {
            _materialManagmentAPI = materialManagmentAPI;
        }
        public async Task<ICollection<NozzleModel>> GetAllNozzles()
        {
            return await _materialManagmentAPI.NozzlesAllAsync();
        }

        public async Task<ICollection<MaterialModel>> GetMaterialsByNozzle(Guid Nozzle)
        {
            var Materials = await _materialManagmentAPI.MaterialsAllAsync();
            ICollection<MaterialDashboardModel> dashboards = await _materialManagmentAPI.DashboardsAsync();
            return dashboards.Where(D => D.NozzleId == Nozzle).Join(Materials, D => D.MaterialId, N => N.Id, (D, M) => new { Material = M, Dashboard = D }).Where(W => W.Dashboard.MaterialId == W.Material.Id).Select(N => N.Material).ToList();
        }
        public async Task<ICollection<MaterialModel>> GetAllMaterials()
        {
            return await _materialManagmentAPI.MaterialsAllAsync();
        }


        public async Task ProcessCSV()
        {
            await _materialManagmentAPI.SettingsuploadAsync();
        }
        public async Task<MaterialDashboardModel> GetMaterialSpecification(Guid Nozzle, Guid Material, Guid? Dashboard = null)
        {
            if (!(Dashboard is null))
            {
                return await GetMaterialSpecificationWithDashBoard(Nozzle, Material, Dashboard.Value);
            }
            return await GetMaterialSpecificationWithoutDashBoard(Nozzle, Material);
        }

        private async Task<MaterialDashboardModel> GetMaterialSpecificationWithDashBoard(Guid Nozzle, Guid Material, Guid Dashboard)
        {
            return await _materialManagmentAPI.DashboardAsync(Material, Nozzle, Dashboard);
        }

        private async Task<MaterialDashboardModel> GetMaterialSpecificationWithoutDashBoard(Guid Nozzle, Guid Material)
        {
            ICollection<MaterialDashboardModel> dashboards = await _materialManagmentAPI.DashboardsAsync();
            return dashboards.Where(D => D.MaterialId == Material && D.NozzleId == Nozzle).FirstOrDefault();
        }
        public async Task UpdateMaterialDashboard(Guid Material, Guid Nozzle, MaterialDashboardModel model)
        {
            var dashBoardModel = await GetMaterialSpecificationWithoutDashBoard(Nozzle, Material);
            MaterialDashboardUpdateModel updateModel = new MaterialDashboardUpdateModel()
            {
                AnnealMat = model.AnnealMat,
                AnnealTime = model.AnnealTime,
                CanisterTime = model.CanisterTime,
                DryboxDryingTemp = model.DryboxDryingTemp,
                DryboxDryingTime = model.DryboxDryingTime,
                IdleBedTemp = model.IdleBedTemp,
                IdleChamberTemp = model.IdleChamberTemp,
                IdleNozzleTemp = model.IdleNozzleTemp,
                LoadVel = model.LoadVel,
                MaterialClass = model.MaterialClass,
                Name = model.Name,
                OvenDryingTemp = model.OvenDryingTemp,
                OvenDryingTime = model.OvenDryingTime,
                PostPrintAnealBedTemp = model.PostPrintAnealBedTemp,
                PostPrintAnealChamberTemp = model.PostPrintAnealChamberTemp,
                PostPrintRemovalBedTemp = model.PostPrintRemovalBedTemp,
                PostPrintRemovalChamberTemp = model.PostPrintRemovalChamberTemp,
                PrintBedTemp = model.PrintBedTemp,
                PrintChamberTemp = model.PrintChamberTemp,
                PrintNozzleTemp = model.PrintNozzleTemp,
                PurgeLength = model.PurgeLengthShort,
                PurgeLengthLong = model.PurgeLengthLong,
                PurgeLengthShort = model.PurgeLengthShort,
                PurgeNozzleTemp = model.PurgeNozzleTemp,
                PurgeVel = model.PurgeVel,
                Readonly = model.Readonly,
                RetractNozzleTemp = model.RetractNozzleTemp,
                SoakTime = model.SoakTime,
                WipeNozzleTemp = model.WipeNozzleTemp,
            };
            await _materialManagmentAPI.Dashboard2Async(Material, Nozzle, dashBoardModel.Id, updateModel);
        }
        public async Task CopyMaterialDashboard(NozzleModel Nozzle, MaterialModel Material, MaterialDashboardCreationModel model)
        {
            if (Nozzle.Id == Guid.Empty)
            {
                var listNozzle = await _materialManagmentAPI.NozzlesAllAsync();
                var existingNozzle = listNozzle.Where(D => D.Name.ToLower() == Nozzle.Name.ToLower()).FirstOrDefault();
                if (existingNozzle is null)
                {
                    var result = await _materialManagmentAPI.NozzlesAsync(new NozzleCreationModel() { Id = Guid.NewGuid(), Name = Nozzle.Name });
                    Nozzle.Id = result.Id;
                }
                else
                {
                    Nozzle.Id = existingNozzle.Id;
                }
            }

            if (Material.Id == Guid.Empty)
            {
                var listMaterials = await _materialManagmentAPI.MaterialsAllAsync();
                var existingMaterial = listMaterials.Where(D => D.Name.ToLower() == Material.Name.ToLower()).FirstOrDefault();
                if (existingMaterial is null)
                {
                    var resultMaterial = await _materialManagmentAPI.MaterialsAsync(new MaterialCreationModel() { Id = Guid.NewGuid(), Name = Material.Name });
                    Material.Id = resultMaterial.Id;
                }
                else
                {
                    Material.Id = existingMaterial.Id;
                }
            }

            var dashBoardModel = await GetMaterialSpecificationWithoutDashBoard(Nozzle.Id, Material.Id);
            if (!(dashBoardModel is null))
            {
                throw new EssentiumHSE240Exception(71001);
            }
            model.Name = $"{Material.Name}-{Nozzle.Name}";
            await _materialManagmentAPI.Dashboard3Async(Material.Id, Nozzle.Id, model);
        }
    }
}

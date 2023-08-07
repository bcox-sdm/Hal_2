using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class MaterialManagmentDataSeed
    {
        public static void AddMaterialManagment(this ModelBuilder builder)
        {
            builder.Entity<BedType>().HasData(
                   new BedType()
                   {
                       Type = "PEI_P",
                       Description = "PEI Powdercoat"
                   },
                   new BedType()
                   {
                       Type = "PEI_F",
                       Description = "PEI Film"
                   }
               );


            builder.Entity<Nozzle>().HasData(
                   new Nozzle()
                   {
                       Name = "GEN_V_0.8",
                       Description = "GEN_V_0.8"
                   },
                   new Nozzle()
                   {
                       Name = "GEN_V_0.4",
                       Description = "GEN_V_0.4"
                   },
                   new Nozzle()
                   {
                       Name = "GEN_VI_0.8",
                       Description = "GEN_VI_0.8"
                   },
                   new Nozzle()
                   {
                       Name = "GEN_VI_0.4",
                       Description = "GEN_VI_0.4"
                   }
               );

            builder.Entity<Material>().HasData(
                   new Material()
                   {
                       Name = "HTN",
                       Description = "HTN"
                   },
                   new Material()
                   {
                       Name = "PLA",
                       Description = "PLA"
                   },
                   new Material()
                   {
                       Name = "PCTG",
                       Description = "PCTG"
                   },
                   new Material()
                   {
                       Name = "HTN_CF",
                       Description = "HTN_CF"
                   },
                   new Material()
                   {
                       Name = "PACF",
                       Description = "PACF"
                   },
                   new Material()
                   {
                       Name = "PET_CF",
                       Description = "PET_CF"
                   },
                   new Material()
                   {
                       Name = "TPU_74D",
                       Description = "TPU_74D"
                   },
                   new Material()
                   {
                       Name = "9085",
                       Description = "9085"
                   }

               );

            builder.AddMaterialManagmentBedSetup();
            builder.AddMaterialManagmentChamberSetup();
            builder.AddMaterialManagmentHeadSetup();
        }

        public static void AddMaterialManagmentBedSetup(this ModelBuilder builder)
        {
            builder.Entity<BedSetup>().HasData(
                    new BedSetup()
                    {
                        Id = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B"),
                        BedTypeId = "PEI_P",
                        Description = string.Empty,
                        Name = "HTN",
                        MaterialId = "HTN"
                    },
                    new BedSetup()
                    {
                        Id = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED"),
                        BedTypeId = "PEI_F",
                        Description = string.Empty,
                        Name = "PLA",
                        MaterialId = "PLA"
                    },
                    new BedSetup()
                    {
                        Id = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F"),
                        BedTypeId = "PEI_P",
                        Description = string.Empty,
                        Name = "PCTG",
                        MaterialId = "PCTG"
                    },
                    new BedSetup()
                    {
                        Id = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62"),
                        BedTypeId = "PEI_F",
                        Description = string.Empty,
                        Name = "HTN_CF",
                        MaterialId = "HTN_CF"
                    },
                    new BedSetup()
                    {
                        Id = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231"),
                        BedTypeId = "PEI_P",
                        Description = string.Empty,
                        Name = "PACF",
                        MaterialId = "PACF"
                    }
                    ,
                    new BedSetup()
                    {
                        Id = new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"),
                        BedTypeId = "PEI_P",
                        Description = string.Empty,
                        Name = "PET_CF",
                        MaterialId = "PET_CF"
                    },
                    new BedSetup()
                    {
                        Id = new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"),
                        BedTypeId = "PEI_P",
                        Description = string.Empty,
                        Name = "TPU_74D",
                        MaterialId = "TPU_74D"
                    }
                    ,
                    new BedSetup()
                    {
                        Id = new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb"),
                        BedTypeId = "PEI_F",
                        Description = string.Empty,
                        Name = "9085",
                        MaterialId = "9085"
                    }
                );

            builder.Entity<BedSetupParameter>().HasData(
                    new BedSetupParameter()
                    {
                        Id_Combination = "HTN-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "HTN-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PLA-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PLA-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PCTG-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PCTG-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "HTN_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "HTN_CF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PACF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PACF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PET_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PET_CFF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "TPU_74D-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "TPU_74D-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "9085-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "9085-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb")
                    }
                );
        }

        public static void AddMaterialManagmentChamberSetup(this ModelBuilder builder)
        {
            builder.Entity<ChamberSetup>().HasData(
                    new ChamberSetup()
                    {
                        Id = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B"),
                        MaterialId = "HTN"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED"),
                        MaterialId = "PLA"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F"),
                        MaterialId = "PCTG"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62"),
                        MaterialId = "HTN_CF"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231"),
                        MaterialId = "PACF"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("CB6B675E-07C6-401B-B842-FF0422A00375"),
                        MaterialId = "PET_CF"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd"),
                        MaterialId = "TPU_74D"
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34"),
                        MaterialId = "9085"
                    }
                );

            builder.Entity<ChamberSetupParameter>().HasData(
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "HTN-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "HTN-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("49FE240B-1DCC-4849-BFBB-7042F766AE5B")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PLA-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PLA-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("863E7D9E-F156-41B5-A79C-04B7B97B4AED")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PCTG-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PCTG-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("6BB28E24-E41B-46BA-BDE8-6B68E6AB105F")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "HTN_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "HTN_CF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("15568CA8-7D53-4C62-89AB-3BADA4836F62")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PACF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PACF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("3FB4CE22-1539-4002-87D5-8E1607E16231")
                    }
                    ,
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PET_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("CB6B675E-07C6-401B-B842-FF0422A00375")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PET_CF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("CB6B675E-07C6-401B-B842-FF0422A00375")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "TPU_74D-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "TPU_74D-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "9085-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "9085-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34")
                    }
                );
        }

        public static void AddMaterialManagmentHeadSetup(this ModelBuilder builder)
        {
            builder.Entity<HeadSetup>().HasData(
                    new HeadSetup() { Id = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), MaterialId = "HTN", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), MaterialId = "HTN", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), MaterialId = "HTN", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), MaterialId = "HTN", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), MaterialId = "PLA", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), MaterialId = "PLA", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), MaterialId = "PLA", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), MaterialId = "PLA", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), MaterialId = "PCTG", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), MaterialId = "PCTG", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), MaterialId = "PCTG", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), MaterialId = "PCTG", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), MaterialId = "HTN_CF", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), MaterialId = "HTN_CF", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), MaterialId = "HTN_CF", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), MaterialId = "HTN_CF", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), MaterialId = "PACF", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), MaterialId = "PACF", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), MaterialId = "PACF", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), MaterialId = "PACF", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35"), MaterialId = "PET_CF", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910"), MaterialId = "PET_CF", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5"), MaterialId = "PET_CF", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("41439354-87D3-40F0-B586-DD173B51184A"), MaterialId = "PET_CF", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7"), MaterialId = "TPU_74D", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93"), MaterialId = "TPU_74D", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), MaterialId = "TPU_74D", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), MaterialId = "TPU_74D", NozzleId = "GEN_VI_0.4" },
                    new HeadSetup() { Id = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5"), MaterialId = "9085", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322"), MaterialId = "9085", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), MaterialId = "9085", NozzleId = "GEN_VI_0.8" },
                    new HeadSetup() { Id = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), MaterialId = "9085", NozzleId = "GEN_VI_0.4" }
                );

            builder.Entity<HeadSetupParameter>().HasData(
                   new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 233, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 233, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 233, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 233, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 233, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("a71d4879-2aea-4244-9c72-5a35a8250620") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 233, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 233, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 233, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 178, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 270, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 178, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 178, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 178, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 178, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 178, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 178, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 178, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 178, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 260, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 178, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 178, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 178, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 178, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 260, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 178, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 178, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 178, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 202, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 202, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 202, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 270, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 202, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 202, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 202, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 202, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 270, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 202, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 202, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 202, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 234, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 285, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 234, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 234, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 234, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 234, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 234, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 234, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 234, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 234, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 234, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 234, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 234, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("cfd0afed-9229-4ca9-9d84-94204559367c") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 234, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 285, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 234, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 234, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 234, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "HTN_CF_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 250, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 250, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 250, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("47BE0CBE-7267-47B0-B9A8-BE20586E20F5") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 250, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 233, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("41439354-87D3-40F0-B586-DD173B51184A") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 192, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 285, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 192, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 192, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 192, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 192, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 192, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 192, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 192, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 192, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 192, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 192, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 192, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("7983e86b-202a-4673-8dbe-287185544e0f") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 192, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 30, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 192, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 30, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 192, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 192, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 0.7, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 100, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 80, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "PACF_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 96, HeadSetupId = new Guid("5f57c061-37ec-4415-b98f-269b568e024e") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 200, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 200, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 200, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 200, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("2476625d-b8c0-49bb-b615-b1b58afba045") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 425, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 360, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 290, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 280, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 70, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 95, HeadSetupId = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 425, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 360, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 290, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 280, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 70, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 95, HeadSetupId = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 425, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 360, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_WipeTemp", Parameter = "WipeTemp", Value = 290, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_BrushTemp", Parameter = "BrushTemp", Value = 280, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 70, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 95, HeadSetupId = new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 425, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 360, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_WipeTemp", Parameter = "WipeTemp", Value = 290, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_BrushTemp", Parameter = "BrushTemp", Value = 280, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 70, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") },
new HeadSetupParameter() { Id_Combination = "9085_GEN_VI_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 95, HeadSetupId = new Guid("c0f34b69-1a59-4440-bc61-16078d25943e") }
                );
        }
    }
}

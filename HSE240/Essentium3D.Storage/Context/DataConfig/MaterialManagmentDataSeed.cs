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
                   },
                   new Material()
                   {
                       Name = "PA_CF",
                       Description = "PA_CF"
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
                    },
                    new BedSetup()
                    {
                        Id = new Guid("d40d5701-d83b-40c0-ae81-59935ed97280"),
                        BedTypeId = "PEI_F",
                        Description = string.Empty,
                        Name = "PA_CF",
                        MaterialId = "PA_CF"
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
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PA_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        BedSetupId = new Guid("d40d5701-d83b-40c0-ae81-59935ed97280")
                    },
                    new BedSetupParameter()
                    {
                        Id_Combination = "PA_CF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        BedSetupId = new Guid("d40d5701-d83b-40c0-ae81-59935ed97280")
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
                    },
                    new ChamberSetup()
                    {
                        Id = new Guid("923c556c-0803-4d9b-9435-8bcff340a45d"),
                        MaterialId = "PA_CF"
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
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PA_CF-PreHeatTemp",
                        Parameter = "PreHeatTemp",
                        Value = 80,
                        ChamberSetupId = new Guid("923c556c-0803-4d9b-9435-8bcff340a45d")
                    },
                    new ChamberSetupParameter()
                    {
                        Id_Combination = "PA_CF-AnnealingTemp",
                        Parameter = "AnnealingTemp",
                        Value = 20,
                        ChamberSetupId = new Guid("923c556c-0803-4d9b-9435-8bcff340a45d")
                    }
                );
        }

        public static void AddMaterialManagmentHeadSetup(this ModelBuilder builder)
        {
            builder.Entity<HeadSetup>().HasData(
                    new HeadSetup() { Id = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), MaterialId = "HTN", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), MaterialId = "HTN", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), MaterialId = "PLA", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), MaterialId = "PLA", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), MaterialId = "PCTG", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), MaterialId = "PCTG", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35"), MaterialId = "PET_CF", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910"), MaterialId = "PET_CF", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7"), MaterialId = "TPU_74D", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93"), MaterialId = "TPU_74D", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("ac6e2e17-26ab-41d1-89da-af90570af3a5"), MaterialId = "9085", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("f89236da-b820-4eaa-a7fb-0d162a434322"), MaterialId = "9085", NozzleId = "GEN_V_0.4" },
                    new HeadSetup() { Id = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), MaterialId = "PA_CF", NozzleId = "GEN_V_0.8" },
                    new HeadSetup() { Id = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), MaterialId = "PA_CF", NozzleId = "GEN_V_0.4" }
                    );

            builder.Entity<HeadSetupParameter>().HasData(
               new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("289ba967-79a7-446b-b984-d4d93fe096b7") },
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
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "HTN_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 90, HeadSetupId = new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 160, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 120, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 275, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 50, HeadSetupId = new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 160, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 120, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 220, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 210, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PLA_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 50, HeadSetupId = new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 160, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 280, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 160, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 150, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 250, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 10, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PCTG_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 70, HeadSetupId = new Guid("238656de-adb1-4478-81a6-8e215cdfcd96") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 80, HeadSetupId = new Guid("2E221F28-F382-4C6B-9B19-503DEC00BD35") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "PET_CF_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 80, HeadSetupId = new Guid("DE687A47-A03D-4954-9E56-7D8160B12910") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 120, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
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
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 50, HeadSetupId = new Guid("12b490ca-8a89-42ea-aa3e-e4cea78e34a7") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 130, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 120, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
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
new HeadSetupParameter() { Id_Combination = "TPU_74D_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 50, HeadSetupId = new Guid("b515ca0a-b84f-4dec-8d43-12b14b742f93") },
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
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_PurgeTemp", Parameter = "PurgeTemp", Value = 290, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_PurgeVelocity", Parameter = "PurgeVelocity", Value = 5, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.8_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 80, HeadSetupId = new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_StandbyTemp", Parameter = "StandbyTemp", Value = 180, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_CalibrationTemp", Parameter = "CalibrationTemp", Value = 180, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_PurgeTemp", Parameter = "PurgeTemp", Value = 300, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_PurgeVelocity", Parameter = "PurgeVelocity", Value = 3, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_PurgeLength", Parameter = "PurgeLength", Value = 50, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_UnloadTemp", Parameter = "UnloadTemp", Value = 255, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_UnloadCurrent", Parameter = "UnloadCurrent", Value = 1.5, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_UnloadVelocity", Parameter = "UnloadVelocity", Value = 5, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_WipeTemp", Parameter = "WipeTemp", Value = 260, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_BrushTemp", Parameter = "BrushTemp", Value = 250, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_MaxExtruderCurrent", Parameter = "MaxExtruderCurrent", Value = 1.5, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_ExtruderPeakCurrent", Parameter = "ExtruderPeakCurrent", Value = 2, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_ExtruderContinousCurrent", Parameter = "ExtruderContinousCurrent", Value = 1.5, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_UnloadLength", Parameter = "UnloadLength", Value = 100, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_LoadLength", Parameter = "LoadLength", Value = 150, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_VacuumIdleTime", Parameter = "VacuumIdleTime", Value = 50, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") },
new HeadSetupParameter() { Id_Combination = "PA_CF_GEN_V_0.4_VacuumPrintingTime", Parameter = "VacuumPrintingTime", Value = 80, HeadSetupId = new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3") }

                );
        }
    }
}

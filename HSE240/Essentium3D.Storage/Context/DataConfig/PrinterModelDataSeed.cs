using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class PrinterModelDataSeed
    {
        public static void AddPrinterModels(this ModelBuilder builder)
        {
            builder.Entity<PrinterModel>().HasData(
                    new PrinterModel()
                    {
                        Model = "240",
                        Description = "HSE 240"
                    }
                );

            builder.Entity<ToolHead>().HasData(
                    new ToolHead()
                    {
                        Id = "ToolHead0_240",
                        Name = "ToolHead T0",
                        Index = 0,
                        PrinterModelId = "240"
                    },
                    new ToolHead()
                    {
                        Id = "ToolHead1_240",
                        Name = "ToolHead T1",
                        Index = 1,
                        PrinterModelId = "240"
                    }

                );


            builder.Entity<Canister>().HasData(
                   new Canister()
                   {
                       Id = "Canister_1",
                       NameIdentification = "Canister T0 A",
                       Index = 0,
                       ToolHeadId= "ToolHead0_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_2",
                       NameIdentification = "Canister T0 B",
                       Index = 1,
                       ToolHeadId = "ToolHead0_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_3",
                       NameIdentification = "Canister T1 A",
                       Index = 0,
                       ToolHeadId = "ToolHead1_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_4",
                       NameIdentification = "Canister T1 B",
                       Index = 1,
                       ToolHeadId = "ToolHead1_240"
                   }
               );

        }
    }
}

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
                        Name = "ToolHead 1 (T0)",
                        Index = 0,
                        PrinterModelId = "240"
                    },
                    new ToolHead()
                    {
                        Id = "ToolHead1_240",
                        Name = "ToolHead 2 (T1)",
                        Index = 1,
                        PrinterModelId = "240"
                    }

                );


            builder.Entity<Canister>().HasData(
                   new Canister()
                   {
                       Id = "Canister_1",
                       NameIdentification = "Canister 0",
                       Index = 0,
                       ToolHeadId= "ToolHead0_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_2",
                       NameIdentification = "Canister 1",
                       Index = 1,
                       ToolHeadId = "ToolHead0_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_3",
                       NameIdentification = "Canister 2",
                       Index = 0,
                       ToolHeadId = "ToolHead1_240"
                   },
                   new Canister()
                   {
                       Id = "Canister_4",
                       NameIdentification = "Canister 3",
                       Index = 1,
                       ToolHeadId = "ToolHead1_240"
                   }
               );

        }
    }
}

using Essentium3D.Storage.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class MaintenanceModeTableDataSeed
    {
        public static void AddMaintenanceMode(this ModelBuilder builder)
        {
            builder.Entity<MaintenanceModeTable>().HasData(
                    new MaintenanceModeTable()
                    {
                        Id = new Guid("23528B02-A12C-49BC-87B0-576362B40D52"),
                        MaintenanceModeId = 0,
                        PosX = 222,
                        PosY = 380,
                        PosZ = 370
                    },
                    new MaintenanceModeTable()
                    {
                        Id = new Guid("30AF85F8-CACD-4592-AE71-7B3501AB232B"),
                        MaintenanceModeId = 1,
                        PosX = 0,
                        PosY = 0,
                        PosZ = 300
                    },
                    new MaintenanceModeTable()
                    {
                        Id = new Guid("30F4D64B-ABF4-441C-932B-5F76D1F23BC1"),
                        MaintenanceModeId = 2,
                        PosX = 0,
                        PosY = 0,
                        PosZ = 300
                    },
                    new MaintenanceModeTable()
                    {
                        Id = new Guid("08910255-F61B-418A-8666-BBCD30CD57BE"),
                        MaintenanceModeId = 3,
                        PosX = 0,
                        PosY = 0,
                        PosZ = 300
                    },
                    new MaintenanceModeTable()
                    {
                        Id = new Guid("1E78F136-D181-4B64-87FE-97B395B75988"),
                        MaintenanceModeId = 4,
                        PosX = 222,
                        PosY = 380,
                        PosZ = 20
                    }
                );
        }
    }
}

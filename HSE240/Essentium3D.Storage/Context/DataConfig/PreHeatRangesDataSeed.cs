using Essentium3D.Storage.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class PreHeatRangesDataSeed
    {

        public static void AddPreHeatRanges(this ModelBuilder builder)
        {
            builder.Entity<PreHeatRanges>().HasData(
                   new PreHeatRanges()
                   {
                       Id = new Guid("E11E2113-3C01-4D89-8807-8C327F5BE6D9"),
                       MinTemperature = 0,
                       MaxTemperature = 60,
                       PreHeatTime = 15,
                       OpenDoorMultiplier = 1,
                   },
                   new PreHeatRanges()
                   {
                       Id = new Guid("4A732A00-9306-4EFD-BA61-2C4450B0C5FE"),
                       MinTemperature = 61,
                       MaxTemperature = 100,
                       PreHeatTime = 30,
                       OpenDoorMultiplier = 2,
                   },
                   new PreHeatRanges()
                   {
                       Id = new Guid("1FA5A2B8-E0DF-4A67-B644-FE33979D2B0B"),
                       MinTemperature = 101,
                       MaxTemperature = 120,
                       PreHeatTime = 60,
                       OpenDoorMultiplier = 3,
                   },
                   new PreHeatRanges()
                   {
                       Id = new Guid("96E069DF-E306-4DD7-91CC-440C0D54929E"),
                       MinTemperature = 121,
                       MaxTemperature = 150,
                       PreHeatTime = 90,
                       OpenDoorMultiplier = 3.5,
                   },
                   new PreHeatRanges()
                   {
                       Id = new Guid("AD8708AE-1BD3-49E5-A6D4-BC4FB0E6AE90"),
                       MinTemperature = 151,
                       MaxTemperature = 9999999999999,
                       PreHeatTime = 120,
                       OpenDoorMultiplier = 4,
                   }
            );
        }
    }
}

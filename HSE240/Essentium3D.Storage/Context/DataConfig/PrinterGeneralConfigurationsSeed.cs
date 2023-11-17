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
    public static class PrinterGeneralConfigurationsSeed
    {
        public static void AddPrinterGeneralConfigurations(this ModelBuilder builder)
        {
            builder.Entity<PrinterGeneralConfigurations>().HasData(
                    new PrinterGeneralConfigurations()
                    {
                        Id = new Guid("20463577-6627-45f6-a742-83012ebccfb2"),
                        TurnOffLightTime = 900000
                    }
                );

        }
    }
}

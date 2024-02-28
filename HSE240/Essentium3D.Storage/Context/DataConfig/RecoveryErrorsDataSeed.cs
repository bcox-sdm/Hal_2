using Essentium3D.Storage.Model.Errors;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class RecoveryErrorsDataSeed
    {
        public static void AddRecoveryErrors(this ModelBuilder builder)
        {
            builder.Entity<RecoveryError>().HasData( 
                    new RecoveryError() { Id = new Guid("94FCF8E2-0AB5-4D66-985E-87D7D1B1A196"), ErrorNo= "2800000100001" , Name= "User Abort" , Description= "User has pressed abort button" }
                );

            builder.Entity<RecoveryErrorStep>().HasData(
                    new RecoveryErrorStep() { Id = new Guid("5F21687F-3CB6-48E5-82F6-55B76A2B7733"),  ErrorID = new Guid("94FCF8E2-0AB5-4D66-985E-87D7D1B1A196"), StepNo = "1" , Order=0, Description = "Recover Machine" },
                    new RecoveryErrorStep() { Id = new Guid("E454C027-11C9-4EB1-A52D-A75A6BBF6B12"), ErrorID = new Guid("94FCF8E2-0AB5-4D66-985E-87D7D1B1A196"), StepNo = "2", Order = 1, Description = "Test Nozzle or temperature commands in case of suspecting Thermal runaway" }
                );


            builder.Entity<RecoveryErrorFieldRule>().HasData(
                    new RecoveryErrorFieldRule() { Id = new Guid("37A20EAA-B5DE-4DFF-A258-4AEBB59F480F"), ErrorID = new Guid("94FCF8E2-0AB5-4D66-985E-87D7D1B1A196"),  Field= "CriticalEventCode" , Contains= false , Validation=2 },
                    new RecoveryErrorFieldRule() { Id = new Guid("A512E679-89F3-4F33-BCCA-2CDE5D853709"), ErrorID = new Guid("94FCF8E2-0AB5-4D66-985E-87D7D1B1A196"), Field = "CriticalEventModel", Contains = false , Validation =15 }
                );
        }
    }
}

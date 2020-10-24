using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Parameters;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class DualHeadHSE : SingleHeadHSE
    {

        double triggerDist0, triggerDist1;
        public async override void StartABL()
        {
            IsABLActive = true;

            LoadTriggerDist();
            ToolHeads[0].TriggerDistance = triggerDist0;
            ToolHeads[1].TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{MachineParameters.BedLevelingZSafeDistance}");

            ActiveToolHead = 1;
            ZSpeed = MachineParameters.BedLevelingZSpeed;
            MoveToPoint(
                ToolHeads[ActiveToolHead].X.InitialConfiguration.HomePosition,
                ToolHeads[ActiveToolHead].Y.InitialConfiguration.HomePosition,
                MachineParameters.BedLevelingZSafeDistance, false);

            await Task.Run(() =>
            {
                while (Z1.IsInMotion | ToolHeads[ActiveToolHead].X.IsInMotion | ToolHeads[ActiveToolHead].X.IsInMotion)
                {
                    Thread.Sleep(500);
                }
            });

            X0.SetPositionLimits(X0.InitialConfiguration.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMaxLimit_X0 + MachineParameters.ToolHeadSafeDistance,
                                 X1.InitialConfiguration.MaxPositionLimit);

            ActiveToolHead = 0;
            base.StartABL();

            //TODO: Calibration process
        }


        private void LoadTriggerDist()
        {   
            MachineParametersType machineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}"));
            
            triggerDist0 = machineParameters.TriggerDistance_T0;
            triggerDist1 = machineParameters.TriggerDistance_T1;
        }

    }

}

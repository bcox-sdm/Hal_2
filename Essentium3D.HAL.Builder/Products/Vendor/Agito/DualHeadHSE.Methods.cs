using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Parameters;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Configuration;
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
        private ManualResetEvent _mreDualHead = new ManualResetEvent(true);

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

            Logger.WriteLine($"Moving Z down:{BedFindParameters.BedLevelingZSafeDistance}");

            ActiveToolHead = 1;
            ZSpeed = BedFindParameters.BedLevelingZSpeed;
            MoveToPoint(
                ToolHeads[ActiveToolHead].X.InitialConfiguration.HomePosition,
                ToolHeads[ActiveToolHead].Y.InitialConfiguration.HomePosition,
                BedFindParameters.BedLevelingZSafeDistance, false);

            await Task.Run(() =>
            {
                while (Z1.IsInMotion | ToolHeads[ActiveToolHead].X.IsInMotion | ToolHeads[ActiveToolHead].Y.IsInMotion)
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

        public override void Planarization((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;
            (double coarseInc, double fineInc) = increments;
            (int coarseN, int fineN) = nxn;

            LoadTriggerDist(); // Why use this? Why not just set trig distance directly with machineParameters.TriggerDistance_T0 and T1;
            ToolHeads[0].TriggerDistance = triggerDist0;
            ToolHeads[1].TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{BedFindParameters.BedLevelingZSafeDistance}");

            _mreDualHead.Set();

            ActiveToolHead = 1;
            ZSpeed = BedFindParameters.BedLevelingZSpeed;
            MoveToPoint(
                ToolHeads[ActiveToolHead].X.InitialConfiguration.HomePosition,
                ToolHeads[ActiveToolHead].Y.InitialConfiguration.HomePosition,
                BedFindParameters.BedLevelingZSafeDistance, false);

            while (Z1.IsInMotion | ToolHeads[ActiveToolHead].X.IsInMotion | ToolHeads[ActiveToolHead].Y.IsInMotion)
            {
                if (_mreDualHead.WaitOne(1) == false)
                    break; // Do we need some message here?
                Thread.Sleep(500);
            }

            base.Planarization((startX, startY, startZ), (coarseInc, fineInc), (coarseN, fineN), nSamples, minZ, toolHead);
            
            _mreDualHead.Reset(); //Do we need this?
        }

        private void LoadTriggerDist()
        {   
            MachineParametersType machineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}"));
            
            triggerDist0 = machineParameters.TriggerDistance_T0;
            triggerDist1 = machineParameters.TriggerDistance_T1;
        }

    }

}

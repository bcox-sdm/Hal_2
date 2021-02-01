using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        double triggerDist0, triggerDist1;
        public override void StartABL()
        {
            IsABLActive = true;
            _mreCalibration.Set();

            LoadTriggerDist();
            ToolHeads[0].TriggerDistance = triggerDist0;
            ToolHeads[1].TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.InitialConfiguration.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1 + MachineParameters.ToolHeadSafeDistance,
                                 X1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Parking T1");

            Logger.WriteLine($"Moving Z down");
            Z1.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, BedFindParameters.BedLevelingZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            Logger.WriteLine($"Parking T1 X and Y");
            ToolHeads[1].X.MoveAbsolute(position: ToolHeads[1].X.InitialConfiguration.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            ToolHeads[1].Y.MoveAbsolute(position: ToolHeads[1].Y.InitialConfiguration.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            while (ToolHeads[1].X.IsInMotion || ToolHeads[1].Y.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.StartABL();

            
            //TODO: Calibration process
        }

        public override void BedMapping(int toolHead = 0)
        {
            _mreCalibration.Set();

            // Set trig distance.
            LoadTriggerDist();
            ToolHeads[0].TriggerDistance = triggerDist0;
            ToolHeads[1].TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            Logger.WriteLine($"Moving Z down:{BedFindParameters.BedLevelingZSafeDistance}");

            // Move unused head out of way.
            ActiveToolHead = toolHead == 0 ? 1 : 0;
            ZSpeed = BedFindParameters.BedLevelingZSpeed;
            MoveToPoint(
                ToolHeads[ActiveToolHead].X.InitialConfiguration.HomePosition,
                ToolHeads[ActiveToolHead].Y.InitialConfiguration.HomePosition,
                BedFindParameters.BedLevelingZSafeDistance, false);

            while (Z1.IsInMotion | ToolHeads[ActiveToolHead].X.IsInMotion | ToolHeads[ActiveToolHead].Y.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;
            
            // Set active toolhead back to the one being used for bed mapping.
            ActiveToolHead = toolHead;

            base.BedMapping(toolHead);
        }

        private void LoadTriggerDist()
        {   
            MachineParametersType machineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}"));
            
            triggerDist0 = machineParameters.TriggerDistance_T0;
            triggerDist1 = machineParameters.TriggerDistance_T1;

        }

    }

}

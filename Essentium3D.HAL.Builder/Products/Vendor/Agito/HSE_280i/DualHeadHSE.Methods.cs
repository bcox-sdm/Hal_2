using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Domain;
using Newtonsoft.Json;
using System.IO;
using System.Threading;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        public override void Park(ParkOptions parkOption = ParkOptions.Purge, bool retractExtruder = false)
        {
            if (!IsSynchronized)
            {
                string location = "Park";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            // Retract
            if (retractExtruder)
            {
                double eSpeed = ToolHeads[0].ParkParameters[parkOption][(int) ParkArgs.ESpeed];
                ToolHeads[0].Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOption][(int) ParkArgs.E], eSpeed);

                eSpeed = ToolHeads[1].ParkParameters[parkOption][(int) ParkArgs.ESpeed];
                ToolHeads[1].Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOption][(int) ParkArgs.E], eSpeed);
            }

            // Move Bed Down
            if (Z1.Position + ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Z] <
                Z1.MaxPositionLimit)
            {
                double zSpeed = ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.ZSpeed];
                Z1.MoveRelative(Directions.POSITIVE, ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Z], zSpeed);

                while (Z1.IsInMotion)
                {
                    Thread.Sleep(100);
                }
            }

            // Move XY
            double xySpeed = ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.XYSpeed];
            ToolHeads[0].X.MoveAbsolute(ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.X], xySpeed);
            ToolHeads[0].Y.MoveAbsolute(ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Y], xySpeed);
            xySpeed = ToolHeads[1].ParkParameters[parkOption][(int)ParkArgs.XYSpeed];
            ToolHeads[1].X.MoveAbsolute(ToolHeads[1].ParkParameters[parkOption][(int)ParkArgs.X], xySpeed);
            ToolHeads[1].Y.MoveAbsolute(ToolHeads[1].ParkParameters[parkOption][(int)ParkArgs.Y], xySpeed);
        }

        double triggerDist0, triggerDist1;
        public override void StartABL()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Auto Bed Level";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            EnableDynamicJogLimits = false;
            IsABLActive = true;
            _mreCalibration.Set();

            LoadTriggerDist();
            T0.TriggerDistance = triggerDist0;
            T1.TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting Auto Bed Level");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1 + MachineParameters.ToolHeadSafeDistance,
                                 X1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Parking T1");

            Logger.WriteLine($"Moving Z down");
            Z1.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, UserParameters.ZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            Logger.WriteLine($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.StartABL();

            EnableDynamicJogLimits = true;
        }

        public override void ZHomeRoughTouch()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Z Home Rough Touch";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mreCalibration.Set();

            LoadTriggerDist();
            T0.TriggerDistance = triggerDist0;
            T1.TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting Z Home Rough Touch");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1 + MachineParameters.ToolHeadSafeDistance,
                                 X1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Parking T1");

            Logger.WriteLine($"Moving Z down");
            Z1.MoveAbsolute(position: BedFindParameters.RoughTouch_Z_Pos, speed: MachineParameters.ZHomeSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            Logger.WriteLine($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.ZHomeRoughTouch();

            EnableDynamicJogLimits = true;
        }
        public override void AutoBedLevel(bool runOnce = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Auto Bed Level";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            EnableDynamicJogLimits = false;
            IsABLActive = true;
            _mreCalibration.Set();

            LoadTriggerDist();
            T0.TriggerDistance = triggerDist0;
            T1.TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting Auto Bed Level");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1 + MachineParameters.ToolHeadSafeDistance,
                                 X1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Parking T1");

            Logger.WriteLine($"Moving Z down");
            Z1.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, UserParameters.ZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            Logger.WriteLine($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: BedFindParameters.BedLevelingXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.AutoBedLevel(runOnce);

            EnableDynamicJogLimits = true;
        }

        public override void BedMapping(int toolHead = 0)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Bed Mapping";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mreCalibration.Set();

            // Set trig distance.
            LoadTriggerDist();
            T0.TriggerDistance = triggerDist0;
            T1.TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1, X1.InitialConfiguration.MaxPositionLimit);
            // If doing bed mapping with T1, then increase Z limit range to account for possible mechanical differences.
            if(toolHead > 0)
                Z1.SetPositionLimits(Z1.InitialConfiguration.MinPositionLimit + -2, Z1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Moving Z down:{BedFindParameters.BedLevelingZSafeDistance}");

            // Move unused head out of way.
            ActiveToolHeadId = toolHead == 0 ? 1 : 0;
            ZSpeed = UserParameters.ZSpeed;
            MoveToPoint(
                _currentToolhead._x.HomePosition,
                _currentToolhead._y.HomePosition,
                BedFindParameters.BedLevelingZSafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Set active toolhead back to the one being used for bed mapping.
            ActiveToolHeadId = toolHead;

            base.BedMapping(toolHead);

            EnableDynamicJogLimits = true;
        }

        public override void BedMappingWithABL(int toolHead = 0, bool shortZStart = false, bool skipABLandDataTrans = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Bed Mapping";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mreCalibration.Set();

            // Set trig distance.
            LoadTriggerDist();
            T0.TriggerDistance = triggerDist0;
            T1.TriggerDistance = triggerDist1;

            Logger.WriteLine($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z1.Enable();

            X0.SetPositionLimits(X0.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1, X1.InitialConfiguration.MaxPositionLimit);
            // If doing bed mapping with T1, then increase Z limit range to account for possible mechanical differences.
            if (toolHead > 0)
                Z1.SetPositionLimits(Z1.InitialConfiguration.MinPositionLimit + -2, Z1.InitialConfiguration.MaxPositionLimit);

            Logger.WriteLine($"Moving Z down:{BedFindParameters.BedLevelingZSafeDistance}");

            // Move unused head out of way.
            ActiveToolHeadId = toolHead == 0 ? 1 : 0;
            ZSpeed = UserParameters.ZSpeed;
            MoveToPoint(
                _currentToolhead._x.HomePosition,
                _currentToolhead._y.HomePosition,
                BedFindParameters.BedLevelingZSafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Set active toolhead back to the one being used for bed mapping.
            ActiveToolHeadId = toolHead;

            base.BedMappingWithABL(toolHead, shortZStart, skipABLandDataTrans);

            EnableDynamicJogLimits = true;
        }

        private void LoadTriggerDist()
        {
            MachineParametersType machineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}"));

            triggerDist0 = machineParameters.TriggerDistance_T0;
            triggerDist1 = machineParameters.TriggerDistance_T1;

        }

    }

}

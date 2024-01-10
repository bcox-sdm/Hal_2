using Common.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse280.Settings;
using Essentium3D.Hse.Models;
using System;
using System.Threading;
using Essentium3D.Support.Extensions;
using Essentium3D.Hse.Interfaces.Features;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct: IBedCalibration
    {

        public override void Park(ParkOptions parkOption = ParkOptions.Purge, bool retractExtruder = false)
        {
            if (!IsSynchronized)
            {
                string message = $"Park, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            // Retract
            if (retractExtruder)
            {
                double eSpeed = ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.ESpeed];
                ToolHeads[0].Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOption][(int)ParkArgs.E], eSpeed);

                eSpeed = ToolHeads[1].ParkParameters[parkOption][(int)ParkArgs.ESpeed];
                ToolHeads[1].Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOption][(int)ParkArgs.E], eSpeed);
            }

            // Move Bed Down
            if (Z0.Position + ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Z] <
                Z0.MaxPositionLimit)
            {
                double zSpeed = ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.ZSpeed];
                Z0.MoveRelative(Directions.POSITIVE, ToolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Z], zSpeed);

                while (Z0.IsInMotion)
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

        public override void StartABL()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Auto Bed Level, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            EnableDynamicJogLimits = false;
            IsABLActive = true;
            _mre.Set();

            // Load Trigger distance from configuration files
            LoadTriggerDistances();

            Logger.WriteDebug($"Starting Auto Bed Level");
            X1.Enable();
            Y1.Enable();
            Z0.Enable();

            SetFullBed(toolhead: 0);

            Logger.WriteDebug($"Parking T1");

            Logger.WriteDebug($"Moving Z down");
            Z0.MoveAbsolute(SyncBedParameters.SafeDistance, SyncBedParameters.RoutineZSpeed);
            while (Z0.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            Logger.WriteDebug($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: SyncBedParameters.RoutineXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: SyncBedParameters.RoutineXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.StartABL();

            EnableDynamicJogLimits = true;
        }

        /// <summary>
        /// Set limits to toolheads X axis to grant full bed access to the desired <paramref name="toolhead"/> and limit the motion to the others toolheads
        /// -1 is both heads full bead
        /// </summary>
        /// <param name="toolhead"> Selected toolhead</param>
        void SetFullBed(int toolhead = -1)
        {
            switch (toolhead)
            {
                case 0:
                    X0.SetPositionLimits(_toolHeads[0].X.MinPositionLimit, _toolHeads[0].X.MaxPositionLimit);
                    X1.SetPositionLimits(_toolHeads[0].X.MaxPositionLimit + (CncSettings as CncSettings).ToolHeadSafeDistance, _toolHeads[1].X.MaxPositionLimit);
                    break;
                case 1:
                    X0.SetPositionLimits(_toolHeads[0].X.MinPositionLimit, _toolHeads[1].X.MinPositionLimit - (CncSettings as CncSettings).ToolHeadSafeDistance);
                    X1.SetPositionLimits(_toolHeads[1].X.MinPositionLimit, _toolHeads[1].X.MinPositionLimit);
                    break;
                case -1:
                default:
                    X0.SetPositionLimits(_toolHeads[0].X.MinPositionLimit, _toolHeads[0].X.MaxPositionLimit);
                    X1.SetPositionLimits(_toolHeads[1].X.MinPositionLimit, _toolHeads[1].X.MaxPositionLimit);
                    break;
            }
        }

        public void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Z Home Rough Touch, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mre.Set();

            LoadTriggerDistances();

            Logger.WriteDebug($"Starting Z Home Rough Touch");
            X1.Enable();
            Y1.Enable();
            Z0.Enable();

            SetFullBed(toolhead: 0);

            Logger.WriteDebug($"Parking T1");

            Logger.WriteDebug($"Moving Z down");
            Z0.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: BedSettings.RoutineZSpeed);
            while (Z0.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            Logger.WriteDebug($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: BedSettings.RoutineXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: BedSettings.RoutineXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.BedHomeRoughTouch(null,null, new CancellationTokenSource().Token);

            EnableDynamicJogLimits = true;
        }
        public override void AutoBedLevel(bool runOnce = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Auto Bed Level, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            EnableDynamicJogLimits = false;
            IsABLActive = true;
            _mre.Set();

            LoadTriggerDistances();

            Logger.WriteDebug($"Starting Auto Bed Level");
            X1.Enable();
            Y1.Enable();
            Z0.Enable();

            SetFullBed(toolhead: 0);

            Logger.WriteDebug($"Parking T1");

            Logger.WriteDebug($"Moving Z down");
            Z0.MoveAbsolute(SyncBedParameters.SafeDistance, SyncBedParameters.RoutineZSpeed);
            while (Z0.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            Logger.WriteDebug($"Parking T1 X and Y");
            T1.X.MoveAbsolute(position: T1.X.HomePosition, speed: SyncBedParameters.RoutineXYSpeed);
            T1.Y.MoveAbsolute(position: T1.Y.HomePosition, speed: SyncBedParameters.RoutineXYSpeed);
            while (T1.IsInMotion || T1.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            ActiveToolHeadId = 0;
            base.AutoBedLevel(runOnce);

            EnableDynamicJogLimits = true;
        }

        public void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Bed Mapping, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mre.Set();

            // Set trig distance.
            LoadTriggerDistances();

            Logger.WriteDebug($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z0.Enable();

            SetFullBed(-1);

            // If doing bed mapping with T1, then increase Z limit range to account for possible mechanical differences.
            if (toolHead > 0)
                Z0.SetPositionLimits(Z0.MinPositionLimit - 2, Z0.MaxPositionLimit);

            Logger.WriteDebug($"Moving Z down:{BedMapSettings.SafeDistance}");

            // Move unused head out of way.
            ActiveToolHeadId = toolHead == 0 ? 1 : 0;
            ZSpeed = UserSettings.ZSpeed;
            MoveToPoint(
                _currentToolhead.X.HomePosition,
                _currentToolhead.Y.HomePosition,
                BedMapSettings.SafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Set active toolhead back to the one being used for bed mapping.
            ActiveToolHeadId = toolHead;

            base.BedMapping(toolHead,null,null, new CancellationTokenSource().Token);

            EnableDynamicJogLimits = true;
        }

        public override void BedMappingWithABL(int toolHead = 0, bool skipABLandDataTrans = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string message = $"Bed Mapping, Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
                return;
            }

            EnableDynamicJogLimits = false;
            _mre.Set();

            // Set trig distance.
            LoadTriggerDistances();

            Logger.WriteDebug($"Starting DualHead Homing");
            X1.Enable();
            Y1.Enable();
            Z0.Enable();

            // Set full bed access to both toolheads
            SetFullBed(-1);

            // If doing bed mapping with T1, then increase Z limit range to account for possible mechanical differences.
            if (toolHead > 0)
                Z0.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit + -2, Z0.InitialConfiguration.MaxPositionLimit);

            Logger.WriteDebug($"Moving Z down:{BedMapSettings.SafeDistance}");

            // Move unused head out of way.
            ActiveToolHeadId = toolHead == 0 ? 1 : 0;
            ZSpeed = UserSettings.ZSpeed;
            MoveToPoint(
                _currentToolhead.X.HomePosition,
                _currentToolhead.Y.HomePosition,
                BedMapSettings.SafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Set active toolhead back to the one being used for bed mapping.
            ActiveToolHeadId = toolHead;

            base.BedMappingWithABL(toolHead, skipABLandDataTrans);

            EnableDynamicJogLimits = true;
        }

        /// <summary>
        /// Loads trigger distances to all toolheads from configuration files
        /// </summary>
        private void LoadTriggerDistances()
        {
            foreach (var toolhead in _toolHeads)
            {
                switch (toolhead.ID)
                {
                    case 0:
                        {
                            var settings = ToolheadT0Settings.Load($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}T{(int)toolhead.ID}.json");

                            toolhead.TriggerDistance = settings.TriggerDistance;

                            break;
                        }
                    case 1:
                        {
                            var settings = ToolheadT1Settings.Load($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}T{(int)toolhead.ID}.json");

                            toolhead.TriggerDistance = settings.TriggerDistance;

                            break;
                        }
                    default:
                    {
                            throw new Exception($@"Encountered unsupported toolhead id {toolhead.ID}");
                    }
                }
            }
        }

        public void CalibrateAxesMaxLimit()
        {
            throw new NotImplementedException();
        }
    }
}

using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using CommonNet6;
using Device_Controller_Agito.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Model_Toolhead;
using Essentium3D.DeD.Model_Toolhead.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Internal.Domain.Enums;
using System.Numerics;

using Axis = Essentium3D.Agito.Core.Axis;

namespace DeD.Model_Toolhead
{
    public enum ErrorCodes
    {
        PlaceHolder = 1000,
        MustHomeBeforeAbsoluteMove = 1001,
        UnrecognizedAxis = 1002,
        ZAxisNotSynchronized = 1003,
        ZAxisSynchronized = 1004,
        AxisError = 1005,
        HomeBeforeMeasuringCoupon = 1006,
        AxisInMotionWhenHomeRequested = 1007,
        ControllerNotInitialized = 1008,
        AlreadyMovingToTouch = 1009,
        WireAlreadyTouching = 1010,
        StopMotionBeforeMeasuringCoupon = 1011,
        StopMotionBeforeLocatingCoupon = 1012,
        CannotFindCoupon = 1013,
        CirclePointsCollinear = 1014,
        IdenticalPoints = 1015,
        SelectCouponTypeFirst = 1016,
        SetLimitBeforeSetOrigin = 1017,
        SetOriginBeforeMeasureCoupon = 1018,
        HomingUnsuccessful = 1019,
        CannotSynchZAxes = 1020,
        CannotUnSynchZAxes = 1021,
        UnrecognizedAxisForUnsynchronizedMove = 1022,
        UnrecognizedAxisForSynchronizedMove = 1023,
        EStopPressed = 1024,
        SetOriginBeforeMovingToIt = 1025,
        MeasurePartBeforeDryRun = 1026,
        AxesNotReady = 1027,
        AxesNotHomed = 1028,
        AxisAlreadyInMotion = 1029,
        MustBeConnected = 1030,
        BedLevelingPointsError = 1031,
        LevelPointsBad = 1032,
        ErrorMovingBack = 1033,
    }

    public class Toolhead : ModelBase
    {
        private ToolheadSettings ToolheadSettings;

        private bool GantrySetupDone = false;

        private ToolheadBase Toolhead0;
        protected ReportingAxis X0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected ReportingAxis Y0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected ReportingAxis Z1 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected ReportingExtruder E0 { get; set; }

        #region FOR PRODUCTS WITH SYNC BED 

        //public SyncBedSettings SyncBedParameters { get; set; }
        public bool IsSynchronized => Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z);

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected ReportingAxis Z2 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected ReportingAxis Z3 { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        #endregion FOR PRODUCTS WITH SYNC BED 

        private Axis[] Axes;

        public virtual bool GetAxesFault() { return Axes.Any(a => (a != null) ? !a.NoFault : false); }
        public double CalibrationMinZ
        {
            get => Z1.ConvertToUserUnits(Messenger101.GetRegister<int>(Registers.Controller101.MIN_Z_CAL));
            set => Messenger101.SetRegister(Registers.Controller101.MIN_Z_CAL, Z1.ConvertToCounts(value));
        }

        public Toolhead(string Name, string ConfigFile) : base(Name)
        {
            ToolheadSettings = ToolheadSettings.Load(ConfigFile) as ToolheadSettings;
            ToolheadSettings.Save();

            GatedEventBase.Subscribe(AgitoEvents.MessengerInfo, MessengerInfoHandler);
            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.SoftInitComplete, SoftInitCompleteHandler);
            GatedEventBase.Subscribe(CommonEvents.IOInitComplete, IOInitCompleteHandler);
            GatedEventBase.Subscribe(CommonEvents.SoftInitComplete, SoftInitCompleteHandler);

            CommonEvents.StartMove.RegisterEventGate(this, StartMoveGateHandler);
            GatedEventBase.Subscribe(CommonEvents.StartMove, StartMoveHandler);

            CommonEvents.StartMoveRelative.RegisterEventGate(this, StartMoveGateHandler);
            GatedEventBase.Subscribe(CommonEvents.StartMoveRelative, StartMoveHandler);

            CommonEvents.MoveRelativeInd.RegisterEventGate(this, MoveRelativeIndGateHandler);
            GatedEventBase.Subscribe(CommonEvents.MoveRelativeInd, MoveRelativeIndHandler);

            GatedEventBase.Subscribe(CommonEvents.WaitForMove, WaitForMoveHandler);

            CommonEvents.GantryMove.RegisterEventGate(this, GantryMoveGateHandler);
            GatedEventBase.Subscribe(CommonEvents.GantryMove, GantryMoveHandler);

            GatedEventBase.Subscribe(CommonEvents.WaitForGantryMove, WaitForGantryMoveHandler);
            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(AppEvents.Print, PrintHandler);
            GatedEventBase.Subscribe(AppEvents.WorkingDistance, WorkingDistanceHandler);
            GatedEventBase.Subscribe(AppEvents.AdjustZOffset, AdjustZOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.TouchPart, TouchPartHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeight, PartHeightHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);
            GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);

            GatedEventBase.Subscribe(AppEvents.NormalXYSpeed, NormalXYSpeedHandler);
            GatedEventBase.Subscribe(AppEvents.SlowXYSpeed, SlowXYSpeedHandler);
            GatedEventBase.Subscribe(AppEvents.NormalZSpeed, NormalZSpeedHandler);
            GatedEventBase.Subscribe(AppEvents.SlowZSpeed, SlowZSpeedHandler);
            GatedEventBase.Subscribe(AppEvents.NormalESpeed, NormalESpeedHandler);
            GatedEventBase.Subscribe(AppEvents.SlowESpeed, SlowESpeedHandler);
            GatedEventBase.Subscribe(AppEvents.CouponType, CouponTypeHandler);

            AppEvents.SetLimitButton1.RegisterEventGate(this, SetLimitButtonGateHandler);
            GatedEventBase.Subscribe(AppEvents.SetLimitButton1, SetLimitButton1Handler);

            AppEvents.SetLimitButton2.RegisterEventGate(this, SetLimitButtonGateHandler);
            GatedEventBase.Subscribe(AppEvents.SetLimitButton2, SetLimitButton2Handler);

            AppEvents.SelectOrigin.RegisterEventGate(this, SelectOriginGateHandler);
            GatedEventBase.Subscribe(AppEvents.SelectOrigin, SelectOriginHandler);

            AppEvents.MeasureCoupon.RegisterEventGate(this, MeasureCouponGateHandler);
            GatedEventBase.Subscribe(AppEvents.MeasureCoupon, MeasureCouponHandler);

            AppEvents.MoveToOrigin.RegisterEventGate(this, MoveToOriginGateHandler);
            GatedEventBase.Subscribe(AppEvents.MoveToOrigin, MoveToOriginHandler);

            AppEvents.DryRun.RegisterEventGate(this, DryRunGateHandler);
            AppEvents.Print.RegisterEventGate(this, PrintGateHandler);

            GatedEventBase.Subscribe(AppEvents.WireInContact, WireInContactHandler);

            CommonEvents.HardwareComplete.RegisterEventGate(this, HardwareCompleteGateHandler);

            AppEvents.Home.RegisterEventGate(this, HomeGateHandler);
            GatedEventBase.Subscribe(AppEvents.Home, HomeHandler);
            GatedEventBase.Subscribe(AppEvents.RecoverAxes, RecoverAxesHandler);
            GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
            GatedEventBase.Subscribe(AgitoEvents.StopCNC, StopCNCHandler);
            GatedEventBase.Subscribe(AppEvents.SetLevelButton1, SetLevelButton1Handler);
            GatedEventBase.Subscribe(AppEvents.SetLevelButton2, SetLevelButton2Handler);
            GatedEventBase.Subscribe(AppEvents.SetLevelButton3, SetLevelButton3Handler);
            GatedEventBase.Subscribe(AppEvents.ApplyLevelOffsets, ApplyLevelOffsetsHandler);
            GatedEventBase.Subscribe(AppEvents.SaveLevelOffsets, SaveLevelOffsetsHandler);
            GatedEventBase.Subscribe(AppEvents.LevelBed, LevelBedHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
        }

        private string ControllerName;
        private Messenger Messenger101;
        private bool HardwareInitializationComplete = false;
        private void MessengerInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, MessengerInfoArgs Args)
        {
            ControllerName = Args.Name;
            Messenger101 = Args.Messengers[0];
            Build();
            HardwareInitializationComplete = true;
            if (HardwareCompleteGateRequested)
                CommonEvents.HardwareComplete.ReleaseEvent(this);
        }

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            int trys = 20;
            while (!Messenger101.IsConnected && trys > 0)
            {                                                       // Wait for connect to happen (also on Softinit event in another model)
                Thread.Sleep(50);
                trys--;
            }
            if (Messenger101.IsConnected)
            {
                SyncAxes_Disable();
            }
            else
            {
                Logger.WriteDebug($"Messenger did not connect for {Describe()} Connect");
            }
        }

        private void IOInitCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Messenger101.IsConnected)
            {
                Messenger101.SetRegister<int>(Registers.Controller101.MOVE_XY_TO_TOUCH, 0);
                Messenger101.SetRegister<bool>(Registers.Controller101.EXTRUDE_TO_TOUCH, false);
            }
            else
            {
                Logger.WriteDebug($"Messenger did not connect for {Describe()} Connect");
            }
            Logger.WriteDebug("Toolhead, IOInitCompleteDone");
        }

        private void SoftInitCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Recover();
        }

        private void Build()
        {
            CreateAxes();
            CreateCncAxes();

            Toolhead0 = new ToolheadBase(new List<Axis> { X0, Y0, Z1, E0 }, E0, ToolheadSettings);

            GcodeSegmentStreamerBase.Toolheads = new List<IToolhead>() { Toolhead0 };
                                                                    // Accomodate linked architecture of gcode processor
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.NormalXYSpeed, new DoubleArgs(ToolheadSettings.NormalXYSpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.SlowXYSpeed, new DoubleArgs(ToolheadSettings.SlowXYSpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.NormalZSpeed, new DoubleArgs(ToolheadSettings.NormalZSpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.SlowZSpeed, new DoubleArgs(ToolheadSettings.SlowZSpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.NormalESpeed, new DoubleArgs(ToolheadSettings.NormalESpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.SlowESpeed, new DoubleArgs(ToolheadSettings.SlowESpeed),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.WorkingDistance, new DoubleArgs(ToolheadSettings.ToolOffset),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.Z2OffsetFromHome, new DoubleArgs(ToolheadSettings.Z2OffsetFromHome),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.Z3OffsetFromHome, new DoubleArgs(ToolheadSettings.Z3OffsetFromHome)))))))))));
                                                                    // Report current values to whomever wants to know
            z2Offset = ToolheadSettings.Z2OffsetFromHome;           // Set temporary working variables. Allows user to work with leveling before committing
            z3Offset = ToolheadSettings.Z3OffsetFromHome;
        }

        private List<AgitoMainAxis> MainAxes;
        
        public void CreateAxes()
        {
            string _axisFilePath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER_NEW}{FilePathCommon.AGITO_FOLDER}";

            X0 = new ReportingAxis(ModelNames.AxisX, Settings.X0.Load($"{_axisFilePath}{FileNames.X}").Backup().Save().Cast(), ControllerName, Messenger101);
            Y0 = new ReportingAxis(ModelNames.AxisY, Settings.Y0.Load($"{_axisFilePath}{FileNames.Y}").Backup().Save().Cast(), ControllerName, Messenger101);
            Z1 = new ReportingAxis(ModelNames.AxisZ, Settings.Z1.Load($"{_axisFilePath}{FileNames.Z}").Backup().Save().Cast(), ControllerName, Messenger101);
            Z2 = new ReportingAxis(ModelNames.AxisZ2, Settings.Z1.Load($"{_axisFilePath}{FileNames.Z2}").Backup().Save().Cast(), ControllerName, Messenger101);
            Z3 = new ReportingAxis(ModelNames.AxisZ3, Settings.Z1.Load($"{_axisFilePath}{FileNames.Z3}").Backup().Save().Cast(), ControllerName, Messenger101);
            E0 = new ReportingExtruder(Settings.E0.Load($"{_axisFilePath}{FileNames.E}").Backup().Save().Cast(), ControllerName, Messenger101);

            Axes = new Axis[] { X0, Y0, Z1, E0, null, null, Z1, Z2, Z3 };
                                                                    // Axes list must correspond to AxisID assignments
            MainAxes = new List<AgitoMainAxis>() { X0, Y0, Z1 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 };
        }

        public void CreateCncAxes()
        {
            E0.CncTarget = new Register(Registers.Controller101.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Registers.Controller101.EXTRUDER_K_VALUE_E0);
            E0.CncMotionMode = new Register(Registers.Controller101.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Registers.Controller101.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Registers.Controller101.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Registers.Controller101.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(Registers.Controller101.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();

            ConversionUtilities.ConfigurePathUnitsConversion(X0.InitialConfiguration.UserUnitsDenominator / X0.InitialConfiguration.UserUnitsNumerator);
            ConversionUtilities.ConfigureVerticalUnitsConversion(Z1.InitialConfiguration.UserUnitsDenominator / Z1.InitialConfiguration.UserUnitsNumerator);
        }

        private void StartMoveGateHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            var AxesIdx = (int)Args.AxisID;
            if (!HardwareInitializationComplete)
            {
                var message = $"Controller must be initialized prior to moving any axis";
                Logger.WriteDebug("StartMove, " + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ControllerNotInitialized, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (AxesIdx < 0 || AxesIdx >= Axes.Length)
            {
                var message = $"Unrecognized axis: {Args.AxisID}";
                Logger.WriteDebug("StartMove, " + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedAxis, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (Homing)
            {
                string message = "Please wait for homing on axis {Args.AxisID} to complete before starting a move";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ZAxisSynchronized, ModelNames.ToolHead0, message));
            }
            else if (!(Axes[AxesIdx].IsHomeSuccessful) && ThisEvent != CommonEvents.StartMoveRelative)
            {
                string message = $"Please home axis {Args.AxisID} before doing an absolute move";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.MustHomeBeforeAbsoluteMove, ModelNames.ToolHead0, message));
            }
            else if (Args.AxisID != AxisID.X && Args.AxisID != AxisID.Y && Args.AxisID != AxisID.E && Args.AxisID != AxisID.Z)
            {
                var message = $"Unrecognized axis for synchronized move: {Args.AxisID}";
                Logger.WriteDebug("StartMove, " + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedAxisForSynchronizedMove, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (Axes[AxesIdx].IsInMotion || Homing)
            {
                var message = $"Axis {Args.AxisID} is already in motion";
                Logger.WriteDebug("StartMove, " + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.AxisAlreadyInMotion, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (Args.AxisID == AxisID.Z && !IsSynchronized)
            {
                var message = "Z axis not syncronized";
                Logger.WriteDebug("StartMove, " + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ZAxisNotSynchronized, ModelNames.AxisZ, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else
            {
                ThisEvent.ReleaseEvent(this);
            }
        }

        private void StartMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            double speed = Args.Speed;
            Axis ThisAxis;
            switch (Args.AxisID)
            {
                case AxisID.X:
                    ThisAxis = X0;
                    if (speed == 0)
                        speed = ToolheadSettings.NormalXYSpeed;
                    break;
                case AxisID.Y:
                    ThisAxis = Y0;
                    if (speed == 0)
                        speed = ToolheadSettings.NormalXYSpeed;
                    break;
                case AxisID.E:
                    ThisAxis = E0;
                    if (speed == 0)
                        speed = ToolheadSettings.NormalESpeed;
                    break;
                case AxisID.Z:
                    if (!IsSynchronized)
                    {
                        Logger.WriteDebug("Z axis not synchronized on Z move request");
                        if (!SyncAxes_Enable())
                            return;
                    }
                    ThisAxis = Z1;
                    if (speed == 0)
                        speed = ToolheadSettings.NormalZSpeed;
                    break;
                default:
                    Logger.WriteDebug($"StartMoveHandler, unrecognized axis: {Args.AxisID}");
                    return;
            }
            Logger.WriteDebug($"StartMove, axis: {Args.AxisID}, Position: {ThisAxis.Position}, Speed:{speed}");
            if (ThisEvent == CommonEvents.StartMoveRelative)
                ThisAxis.MoveRelative(Args.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, Args.Position, speed);
            else
                ThisAxis.MoveAbsolute(Args.IsPartCoordinates ? Args.Position + Toolhead0.Offsets[(int)Args.AxisID] : Args.Position, speed);
        }

        private void MoveRelativeIndGateHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            var AxesIdx = (int)Args.AxisID;
            if (!HardwareInitializationComplete)
            {
                var message = $"Controller must be initialized prior to moving any axis";
                Logger.WriteDebug("StartMove" + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ControllerNotInitialized, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (AxesIdx < 0 || AxesIdx >= Axes.Length)
            {
                var message = $"Unrecognized axis: {Args.AxisID}";
                Logger.WriteDebug("StartMove" + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedAxis, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (Args.AxisID != AxisID.Z1 && Args.AxisID != AxisID.Z2 && Args.AxisID != AxisID.Z3)
            {
                var message = $"Unrecognized axis for unsynchronized move: {Args.AxisID}";
                Logger.WriteDebug("StartMove" + message);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedAxisForUnsynchronizedMove, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (Homing)
            {
                string message = "Can't start a move while homing in progress";
                Logger.WriteDebug("StartMove" + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ZAxisSynchronized, ModelNames.ToolHead0, message));
            }
            else 
            {
                ThisEvent.ReleaseEvent(this);
            }
        }

        private void MoveRelativeIndHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            if (IsSynchronized)
            {
                if (!SyncAxes_Disable())
                    return;
            }

            double speed = Args.Speed == 0 ? ToolheadSettings.NormalZSpeed : Args.Speed;

            Axis ThisAxis;
            switch (Args.AxisID)
            {
                case AxisID.Z1:
                    ThisAxis = Z1;
                    break;
                case AxisID.Z2:
                    ThisAxis = Z2;
                    break;
                case AxisID.Z3:
                    ThisAxis = Z3;
                    break;
                default:
                    Logger.WriteDebug($"StartIndMoveHandler, unrecognized axis: {Args.AxisID}");
                    return;
            }
            Logger.WriteDebug($"StartIndMove, axis: {Args.AxisID}, Position: {ThisAxis.Position}");
            ThisAxis.MoveRelative(Args.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, Args.Position, speed);
            WaitForMoveHandler(Sender, ThisEvent, Args);
            SyncAxes_Enable();
        }

        private void WaitForMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, MovementArgs Args)
        {
            Axis axis = Axes[(int)Args.AxisID];
            while (axis.IsInMotion)
            {
                Logger.WriteDebug("Waiting for Move");
                Thread.Sleep(50);
                if (IsAborted)
                {
                    ThisEvent.CancelEvent(this, Args);
                    Logger.WriteDebug("Move aborted");
                    break;
                }
            }
            Logger.WriteDebug($"Move Complete, axis: {Args.AxisID}, Position: {axis.Position}");
        }

        private void GantryMoveGateHandler(IDescribe Sender, GatedEventBase ThisEvent, GantryMoveArgs Args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (Args.args[(int)AxisID.Z] != null && !IsSynchronized)
            {
                string message = "StartMove: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ZAxisNotSynchronized, ModelNames.AxisZ, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else
            {
                for (int i = 0; i < Args.args.Length; i++)
                {
                    var args = Args.args[i];
                    if (args != null)
                    {
                        var AxesIdx = (int)args.AxisID;
                        if (AxesIdx < 0 || AxesIdx >= Axes.Length)
                        {
                            var message = $"StartMove, unrecognized axis: {args.AxisID}";
                            Logger.WriteDebug(message);
                            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedAxis, ModelNames.ToolHead0, message));
                            ThisEvent.CancelEvent(this, Args);
                            return;
                        }
                        Axis axis = Axes[AxesIdx];
                        while (axis.IsInMotion)
                        {
                            Thread.Sleep(10);
                            if (IsAborted)
                            {
                                ThisEvent.CancelEvent(this, Args);
                                return;
                            }
                        }
                    }
                }

                ThisEvent.ReleaseEvent(this);
            }
        }

        private void GantryMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, GantryMoveArgs Args)
        {
            double speed;
            var ThisArgs = Args.args[(int)AxisID.X];
            if (ThisArgs != null)
            {
                speed = ThisArgs.Speed == 0 ? ToolheadSettings.NormalXYSpeed : ThisArgs.Speed;
                if (Args.events[(int)AxisID.X] == CommonEvents.StartMoveRelative)
                    X0.MoveRelative(ThisArgs.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, ThisArgs.Position, speed);
                else
                    X0.MoveAbsolute(ThisArgs.IsPartCoordinates ? ThisArgs.Position + Toolhead0.Offsets[(int)AxisID.X] : ThisArgs.Position, speed);
            }
            ThisArgs = Args.args[(int)AxisID.Y];
            if (ThisArgs != null)
            {
                speed = ThisArgs.Speed == 0 ? ToolheadSettings.NormalXYSpeed : ThisArgs.Speed;
                if (Args.events[(int)AxisID.X] == CommonEvents.StartMoveRelative)
                    Y0.MoveRelative(ThisArgs.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, ThisArgs.Position, speed);
                else
                    Y0.MoveAbsolute(ThisArgs.IsPartCoordinates ? ThisArgs.Position + Toolhead0.Offsets[(int)AxisID.Y] : ThisArgs.Position, speed);
            }
            ThisArgs = Args.args[(int)AxisID.Z];
            if (ThisArgs != null)
            {
                speed = ThisArgs.Speed == 0 ? ToolheadSettings.NormalZSpeed : ThisArgs.Speed;
                if (Args.events[(int)AxisID.X] == CommonEvents.StartMoveRelative)
                    Z1.MoveRelative(ThisArgs.Position > 0 ? Directions.POSITIVE : Directions.NEGATIVE, ThisArgs.Position, speed);
                else
                    Z1.MoveAbsolute(ThisArgs.IsPartCoordinates ? ThisArgs.Position + Toolhead0.Offsets[(int)AxisID.Z] : ThisArgs.Position, speed);
            }
        }

        private void WaitForGantryMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, GantryMoveArgs Args)
        {
            for (int i = 0; i < Args.args.Length; i++)
            {
                var args = Args.args[i];
                if (args != null)
                {
                    Axis axis = Axes[(int)args.AxisID];
                    while (axis.IsInMotion)
                    {
                        Thread.Sleep(10);
                        if (IsAborted)
                        {
                            ThisEvent.CancelEvent(this, Args);
                            return;
                        }
                    }
                }
            }
        }

        private MainState PrinterState;
        public void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
            if (PrinterState == MainState.PRINTING)
            {
                SendDataLoggingHeaderText();
            }
        }

        private void SendDataLoggingHeaderText()
        {
            var Desc = $"Conversions: X=[{X0.ConvertToCounts(1)} counts/mm], Y=[{Y0.ConvertToCounts(1)} counts/mm], Z=[{Z1.ConvertToCounts(1)} counts/mm], E=[{E0.ConvertToCounts(1)} counts/mm]\n" +
                       $"Working Distance: {ToolheadSettings.ToolOffset:F3}";
            CommonEvents.Processor.DoTask(new TaskEvent<IntStringArgs>(this, CommonEvents.DataLoggingHeaderText, new IntStringArgs(0, Desc)));
        }

        private void PrintHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            StartingZHeight = LastPartHeight;                       // Record at start of print
        }

        public void WorkingDistanceHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            if (sender != this)
            {
                ToolheadSettings.ToolOffset = args.D;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.WorkingDistance, args));
                                                                    // Echo new distance back to gui
                CouponStepsDone &= ~IdentifyCouponSteps.Measure;    // Force user to remeasure to effect change
            }
        }

        private double LastPartHeight = 0;
        private double FinalPartHeight = 0;
        private double StartingZHeight = 0;
        private AutoResetEvent WaitForMeasurement = new AutoResetEvent(false);
        /// <summary>
        /// AdjustZOffset - Measure part height and set offset from ideal height specified
        /// </summary>
        public void AdjustZOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, AdjustZOffsetArgs Args)
        {
            if (!IsSynchronized)
            {
                var message = $"AdjustZOffset: Z axis not synchronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));
                return;
            }

            if (Toolhead0.IsInMotion)
                throw new Exception("Still in motion at beginning");

            var SaveX = Toolhead0.X.Position;
            var SaveY = Toolhead0.Y.Position;
            var SaveZ = Toolhead0.Z.Position;

            try
            {
                TaskEventBase Task = null;
                if (Args.SamplePoints == null)
                {
                    double[] SamplePoint;
                    SamplePoint = new double[3];
                    SamplePoint[0] = SaveX;
                    SamplePoint[1] = SaveY;

                    CalibrationMinZ = SaveZ - 20;                   // Permit larger movement when requested by hand
                    MeasureOneHeight(SamplePoint, false);
                }
                else
                {
                    CalibrationMinZ = SaveZ - (Args.CheckHeightVariation ? 2 : 20);
                                                                    // If Checking variation, only permit small movement past where it was last printing to avoid collisions
                    if (Args.SamplePoints.Count == 0)               // No printing on that layer, so no need to adjust offset
                        return;

                    var SampleHeights = new List<double>();
                    for (int i=0; i < Args.SamplePoints.Count; i++)
                    {
                        MeasureOneHeight(Args.SamplePoints[i]);
                        SampleHeights.Add(PartHeight);
                    }

                    FinalPartHeight = SampleHeights.Average();           // Average of all points
                    for (int i=0; i < Args.SamplePoints.Count; i++)
                    {
                        Task = new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = i, D = SampleHeights[i] - FinalPartHeight }, Task);
                    }
                    for (int i = Args.SamplePoints.Count; i < 4; i++)
                    {                        
                        Task = new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = i, D = 0 }, Task);
                                                                    // Zero heights not used
                    }
                    if (SampleHeights.Count > 2)
                    {
                        double SelectedValue = SampleHeights[0];
                        for (int i = 1; i < SampleHeights.Count; i++)
                        {
                            if (Math.Abs(SampleHeights[i] - FinalPartHeight) > Math.Abs(SelectedValue - FinalPartHeight))
                                SelectedValue = SampleHeights[i];
                        }
                        SampleHeights.Remove(SelectedValue);        // Remove largest outlier
                        FinalPartHeight = SampleHeights.Average();       // Average remaining samples
                    }
                }

                if (IsAborted)
                    return;

                Logger.WriteDebug($"Moving x,y {SaveX:F3}, {SaveY:F3}");
                Toolhead0.X.MoveAbsolute(SaveX, ToolheadSettings.NormalXYSpeed);
                Toolhead0.Y.MoveAbsolute(SaveY, ToolheadSettings.NormalXYSpeed);

                if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                    throw new Exception("Error moving back to original position");

                if (GetAxesFault() || FinalPartHeight > 500 || FinalPartHeight <= 0 || Double.IsNaN(FinalPartHeight) || IsAborted)
                    throw new Exception("Error measuring part surface");

                if (Args.CheckHeightVariation && (Math.Abs(LastPartHeight - FinalPartHeight) > 2))
                {                                                   // If measurement fails, we might hit the head.  Don't proceed if we get something too off from last time
                    throw new Exception($"Current height, {FinalPartHeight}, is too different from last height, {LastPartHeight}");
                }

                LastPartHeight = FinalPartHeight;

                // Set new z offset for each toolhead
                Toolhead0.Offsets[2] = FinalPartHeight + ToolheadSettings.ToolOffset;

                Logger.WriteInfo($"Setting initial offset: {Toolhead0.Offsets[2]:F3}, ToolOffset:{ToolheadSettings.ToolOffset}, FinalPartHeight: {FinalPartHeight}");
                var ActualPartHeight = (PrinterState == MainState.PRINTING ? FinalPartHeight - StartingZHeight : 0);
                {
                    Task.AddAsLastTask(new TaskEvent<DoubleArgs>(this, AppEvents.ActualPartHeight, new DoubleArgs() { D = ActualPartHeight }));
                }

                Task.AddAsLastTask(new TaskEvent<DoubleArgs>(this, AppEvents.FinalPartHeight, new DoubleArgs() { D = FinalPartHeight }));
                CommonEvents.Processor.AddTask(Task);

                SendDataLoggingHeaderText();                        // Send with new offset in case modified

                if (IsAborted)
                    return;

                Toolhead0.Z.MoveAbsolute(Toolhead0.Offsets[2], ToolheadSettings.NormalZSpeed);
                if (MotionResult(eMotionAxis.Z))
                    throw new Exception("Error moving Z back to start");
            }
            catch (Exception ex)
            {
                string s = $"Error measuring Z Offset: {ex.Message}";
                Logger.WriteError(s);
                var message = $"Touch Routine T{Toolhead0.ID} {s}";
                IsAborted = true;
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
            }
            finally
            {
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
            }
        }

        /// <summary>
        /// Move to part coordinates specified and make a part height measurment
        /// 
        /// Note: will automatically add offset to height sensor (point specified should be where the wire is)
        /// 
        /// </summary>
        /// <param name="x">Part coordinate X where part should be measured</param>
        /// <param name="y">Part coordinate X where part should be measured</param>
        /// <returns>true if successful</returns>
        /// <exception cref="Exception"></exception>
        private bool MeasureOneHeight(double[] SamplePoint, bool PartCoordinates = true)
        {
            if (IsAborted)
                return false;

            var x = SamplePoint[0] - PartHeightSensorXOffset;
            var y = SamplePoint[1] - PartHeightSensorYOffset;

            if (PartCoordinates)
            {
                x += Toolhead0.Offsets[0];
                y += Toolhead0.Offsets[1];
            }

            Logger.WriteDebug($"Moving x,y {x:F3}, {y:F3}");

            if (IsAborted)
                return false;

            Toolhead0.X.MoveAbsolute(x, ToolheadSettings.NormalXYSpeed);
            Toolhead0.Y.MoveAbsolute(y, ToolheadSettings.NormalXYSpeed);

            if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                throw new Exception("Error moving to touch Sensor");

            return MeasureOneHeight();
        }

        private bool MeasureOneHeight(double[] SamplePoint, double[] result)
        {
            if (MeasureOneHeight(SamplePoint, false))
            {
                result[0] = Toolhead0.X.Position;
                result[1] = Toolhead0.Y.Position;
                result[2] = PartHeight;
                return true;
            }
            return false;
        }

        private bool MeasureOneHeight()
        { 
            if (IsAborted)
                return false;

            WaitForMeasurement.Reset();
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartPrepare, new BaseArgs(),
                                          new TaskEvent<IntDoubleArgs>(this, AppEvents.MeasurePartHeight, new IntDoubleArgs() { I = 0, D = Toolhead0.Z.Position })));
            if (!WaitForMeasurement.WaitOne(10000))             // Use Timeout, critical error will toggle IsAborted, which will trigger this AutoResetEvent 
            {
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));

                var Args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, "Measure part height did not complete on time");
                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));

                return false;
            }

            Logger.WriteDebug("Done");

            if (GetAxesFault() || IsAborted)
                throw new Exception("Error measuring part surface");

            Logger.WriteInfo($"Sample @ ({Toolhead0.X.Position:F3}, {Toolhead0.Y.Position:F3}): {PartHeight:F3}");
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));

            return true;
        }

        [Flags]
        private enum eMotionAxis
        {
            X = 1,
            Y = 2,
            Z = 4
        }

        /// <summary>
        /// Wait for motion to end, return result
        /// </summary>
        /// <returns>True if error on Move, false if move successful</returns>
        private bool MotionResult(eMotionAxis axes)
        {
            InTargetStatType StatusX = Toolhead0.X.InTargetStat;
            InTargetStatType StatusY = Toolhead0.Y.InTargetStat;
            InTargetStatType StatusZ = Toolhead0.Z.InTargetStat;

            while (StatusX == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusX == InTargetStatType.IN_MOTION ||
                   StatusY == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusY == InTargetStatType.IN_MOTION ||
                   StatusZ == InTargetStatType.WAITING_INTARGETTIME_ELAPSED || StatusZ == InTargetStatType.IN_MOTION)
            {
                Thread.Sleep(100);

                StatusX = Toolhead0.X.InTargetStat;
                StatusY = Toolhead0.Y.InTargetStat;
                StatusZ = Toolhead0.Z.InTargetStat;
            }

            return (StatusX != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.X) != 0) ||
                   (StatusY != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.Y) != 0) ||
                   (StatusZ != InTargetStatType.TARGET_REACHED && (axes & eMotionAxis.Z) != 0) ||
                   GetAxesFault();
        }

        /// <summary>
        /// Move Z axis until an input from a sensor like BLTouch is asserted 
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="ThisEvent"></param>
        /// <param name="Args"></param>
        private void TouchPartHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            bool valid = false;                                     // Assume sample not valid
            Logger.WriteDebug($"Starting Touch Routine, Speed: {Args.D:F3}");

            if (!IsSynchronized)
            {
                ThisEvent.CancelEvent(this, Args);
                string message = $"Start Touch Routine: Z axis not syncronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, message));
            }
            else if (!IsAborted)
            {
                Z1.Enable();

                if (Args.I != 0)
                {
                    CalibrationMinZ = Toolhead0.Z.Position - Args.I;
                                                                    // Set allowable excursion if requested
                }

                Messenger101.SetRegister<int>(Registers.Controller101.Z_SEARCH_SPEED, Z1.ConvertToCounts(Args.D));
                Messenger101.SetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_T0, true);

                Thread.Sleep(50);
                int i = 0;
                while (Messenger101.GetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_T0) && !IsAborted)
                {
                    Thread.Sleep(100);
                    if (i++ % 4 == 0)
                        Logger.WriteDebug($"Z1: {Z1.Position}");
                    //CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartReset));
                    // The BLTouch sensor can get locked in a state.  This is a poor way to get around this
                    //    Logger.WriteDebug($"Sensor Value: {TouchSensor.GetState()}");
                }
                //Logger.WriteDebug($"Sensor Value: {CurrentToolHead.TouchSensor.GetState()}");
                valid = Messenger101.GetRegister<bool>(Registers.Controller101.VALID_SAMPLE);
            }

            double result;
            if (valid && !IsAborted)
            {
                result = Z1.ConvertToUserUnits(Messenger101.GetRegister<int>(Registers.Controller101.SAMPLE_T0));
                                                                    // + CurrentToolHead.TriggerDistance;
            }
            else
            {
                result = double.MinValue;
            }
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.TouchPartResult, new DoubleArgs() { D = result }));
        }

        private double PartHeight;
        private void PartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeight = Args.D;
            WaitForMeasurement.Set();
        }

        private double PartHeightSensorXOffset;
        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorXOffset = Args.D;
        }

        private double PartHeightSensorYOffset;
        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorYOffset = Args.D;
        }

        private void HseEventHandler(IDescribe sender, GatedEventBase thisEvent, HseEventArgs args)
        {
            if (args.Severity == ErrorSeverity.Critical)
            {
                if (!IsAborted)                                     // Abort if not already aborted
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs(true)));
            }
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (IsAborted != Args.B)
            {
                IsAborted = Args.B;
                Logger.WriteDebug($"IsAborted: {IsAborted}");
                if (IsAborted)
                {
                    if (Messenger101.IsConnected)
                    {
                        Array.ForEach(Axes, a => { if (a != null) a.Abort(); });
                    }
                    Homing = false;
                }
            }
        }

        private void NormalXYSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.NormalXYSpeed != Args.D)
                ToolheadSettings.NormalXYSpeed = Args.D;
        }

        private void SlowXYSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.SlowXYSpeed != Args.D)
                ToolheadSettings.SlowXYSpeed = Args.D;
        }

        private void NormalZSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.NormalZSpeed != Args.D)
                ToolheadSettings.NormalZSpeed = Args.D;
        }

        private void SlowZSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.SlowZSpeed != Args.D)
                ToolheadSettings.SlowZSpeed = Args.D;
        }

        private void NormalESpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.NormalESpeed != Args.D)
                ToolheadSettings.NormalESpeed = Args.D;
        }

        private void SlowESpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (ToolheadSettings.SlowESpeed != Args.D)
                ToolheadSettings.SlowESpeed = Args.D;
        }

        [Flags]
        private enum IdentifyCouponSteps
        {
            CouponSelected = 1,
            SetLimit1 = 2,
            SetLimit2 = 4,
            SetOrigin = 0x20,
            Measure = 0x40,
        }

        private IdentifyCouponSteps _CouponStepsDone = 0;
        private IdentifyCouponSteps CouponStepsDone
        {
            get { return _CouponStepsDone;}
            set
            {
                if (((value & IdentifyCouponSteps.CouponSelected) != (_CouponStepsDone & IdentifyCouponSteps.CouponSelected)) ||
                    ((value & IdentifyCouponSteps.SetLimit1) == 0 && (_CouponStepsDone & IdentifyCouponSteps.SetLimit1) != 0) ||
                    ((value & IdentifyCouponSteps.SetLimit2) == 0 && (_CouponStepsDone & IdentifyCouponSteps.SetLimit2) != 0) ||
                    ((value & IdentifyCouponSteps.SetOrigin) == 0 && (_CouponStepsDone & IdentifyCouponSteps.SetOrigin) != 0))
                {
                    OriginX = 0;
                    OriginY = 0;
                    CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 0, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 1, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 2, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 3, D = 0 },
                                                   new TaskEvent<DoubleArgs>(this, AppEvents.FinalPartHeight, new DoubleArgs() { D = 0 }))))));
                }
                else if (((value & IdentifyCouponSteps.Measure) == 0 && (_CouponStepsDone & IdentifyCouponSteps.Measure) != 0) ||
                         ((value & IdentifyCouponSteps.SetOrigin) != (_CouponStepsDone & IdentifyCouponSteps.SetOrigin)))
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 0, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 1, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 2, D = 0 },
                                                   new TaskEvent<IntDoubleArgs>(this, AppEvents.HeightDiff, new IntDoubleArgs() { I = 3, D = 0 },
                                                   new TaskEvent<DoubleArgs>(this, AppEvents.FinalPartHeight, new DoubleArgs() { D = 0 }))))));
                }

                _CouponStepsDone = value;
            }
        }

        CouponTypes SelectedCoupon;
        private void CouponTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            if ((CouponTypes)Args.I != SelectedCoupon)
            {
                SelectedCoupon = (CouponTypes)Args.I;
                CouponStepsDone = 0;                                // Toggle to get a change to reset
                CouponStepsDone = IdentifyCouponSteps.CouponSelected;
            }
        }

        private void SetLimitButtonGateHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug(message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (Messenger101.GetRegister<int>(Registers.Controller101.MOVE_XY_TO_TOUCH) > 0)
            {
                var msg = "Please wait until current coupon search is complete";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.AlreadyMovingToTouch, ModelNames.ToolHead0, msg));
            }
            else if (WireInContact)
            {
                var msg = "Please resposition head so that wire is not touching coupon and retry";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.WireAlreadyTouching, ModelNames.ToolHead0, msg));
            }
            else if (!HardwareInitializationComplete)
            {
                var message = $"Controller must be initialized prior to moving any axis";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ControllerNotInitialized, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (!X0.IsEnabled || !Y0.IsEnabled || !Z1.IsEnabled || !E0.IsEnabled)
            {
                string message = "x,y,z and extruder axes must be ready";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.AxesNotReady, ModelNames.ToolHead0, message));
            }
            else if (X0.IsInMotion || Y0.IsInMotion || Z1.IsInMotion)
            {
                string message = "Axes must not be in motion before setting coupon limits";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.StopMotionBeforeLocatingCoupon, ModelNames.ToolHead0, message));
            }
            else if (Homing || !X0.IsHomeSuccessful || !Y0.IsHomeSuccessful || !Z1.IsHomeSuccessful)
            {
                string message = "Please make sure X, Y, Z axes are homed prior to locating coupon";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.AxesNotHomed, ModelNames.ToolHead0, message));
            }
            else if ((CouponStepsDone & IdentifyCouponSteps.CouponSelected) == 0)
            {
                string message = "Please select coupon type prior to locating coupon";
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.SelectCouponTypeFirst, ModelNames.ToolHead0, message));
            }
            else
            {
                ThisEvent.ReleaseEvent(this);
            }
        }

        private const IdentifyCouponSteps SetLimitMask = IdentifyCouponSteps.CouponSelected | IdentifyCouponSteps.SetLimit1 | IdentifyCouponSteps.SetLimit2;

        private Complex[] Coupon = new Complex[4];
        private const double MeasureClearance = 3;
        private void SetLimitButton1Handler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            try
            {
                switch (SelectedCoupon)
                {
                    case CouponTypes.Pipe:                          // CouponX,Y assignments: 0 - 9:00, 1 - 6:00, 2 - 3:00, 3, 12:00
                        var XCenter = X0.Position;                  // Save approximate center as the user sees it
                        var YCenter = Y0.Position;
                        // 9:00
                        var inside = CouponLineSearch(X0, -X0.Position);
                        X0.MoveRelative(Directions.NEGATIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        var outside = CouponLineSearch(X0, Args.D + 2 * MeasureClearance);
                        Coupon[0] = new Complex((inside + outside) / 2, YCenter);
                        Logger.WriteDebug($"9:00 {Coupon[0].Real: F3}, Wall: {inside - outside:F3}");

                        X0.MoveAbsolute(XCenter, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(X0);                          // Move back to approx coupon center

                        // 3:00
                        inside = CouponLineSearch(X0, 2 * (XCenter - inside));
                        X0.MoveRelative(Directions.POSITIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        outside = CouponLineSearch(X0, -(Args.D + 2 * MeasureClearance));
                        Coupon[2] = new Complex((inside + outside) / 2, YCenter);
                        Logger.WriteDebug($"3:00 {Coupon[2].Real: F3}, Wall: {inside - outside:F3}");

                        XCenter = (Coupon[0].Real + Coupon[2].Real) / 2;
                        X0.MoveAbsolute(XCenter, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(X0);                          // Move to more exact center

                        // 6:00
                        inside = CouponLineSearch(Y0, -Y0.Position);
                        Y0.MoveRelative(Directions.NEGATIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        outside = CouponLineSearch(Y0, Args.D + 2 * MeasureClearance);
                        Coupon[1] = new Complex(XCenter, (inside + outside) / 2);
                        Logger.WriteDebug($"6:00 {Coupon[1].Imaginary: F3}, Wall: {inside - outside:F3}, Diameter: {(Coupon[2].Real - Coupon[0].Real):F3}");

                        Y0.MoveAbsolute(YCenter, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(Y0);                          // Move to more exact center, should be at exact center now in both x and y

                        // 12:00
                        inside = CouponLineSearch(Y0, Y0.Position);
                        Y0.MoveRelative(Directions.POSITIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        outside = CouponLineSearch(Y0, -(Args.D + 2 * MeasureClearance));
                        Coupon[3] = new Complex(XCenter, (inside + outside) / 2);
                        Logger.WriteDebug($"12:00 {Coupon[3].Imaginary: F3}, Wall: {inside - outside:F3}");
                        YCenter = (Coupon[1].Imaginary + Coupon[3].Imaginary) / 2;
                        Logger.WriteDebug($"Circle diameter: X: {Coupon[0].Real - Coupon[2].Real:F3}, Y: {Coupon[3].Imaginary - Coupon[1].Imaginary:F3}, Center: {XCenter:F3}, {YCenter:F3}");

                        Y0.MoveAbsolute(YCenter, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(Y0);                          // Move to more exact center, should be at exact center now in both x and y
                        break;
                    case CouponTypes.PlateEdge:
                        var start = X0.Position;
                        var left = CouponLineSearch(X0, 20);
                        X0.MoveRelative(Directions.POSITIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        var right = CouponLineSearch(X0, -(Args.D + 2 * MeasureClearance));
                        Coupon[0] = new Complex((left + right) / 2, Y0.Position);
                        X0.MoveAbsolute(start, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(X0);                          // Move back to original position
                        break;
                    case CouponTypes.FlatPlate:                     // Nothing to do for SetLimit point one for this type
                    default:
                        break;
                }
                CouponStepsDone |= IdentifyCouponSteps.SetLimit1;  // Mark SetLimit1 done
            }
            catch (Exception e)
            {
                if (!IsAborted)
                {
                    var msg = $"Exception finding coupon: {e.Message}";
                    Logger.WriteError($"Exception finding coupon: {e}");
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.CannotFindCoupon, ModelNames.ToolHead0, msg));
                }
                CouponStepsDone &= ~IdentifyCouponSteps.SetLimit1;
            }
            CouponStepsDone &= CouponStepsDone & SetLimitMask;     // Mask out later steps that need to be done/redone after this change.
        }

        private const double SampleWireLength = 8;
        private void ExtendWire()
        {
            var start = E0.Position;
            var ArgsE = new MovementArgs(AxisID.E, SampleWireLength, ToolheadSettings.NormalESpeed);
            CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, ArgsE,
                                           new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsE)));
            var end = E0.Position;
            if (Math.Abs(end - start - SampleWireLength) > 0.5)
            {
                Logger.WriteDebug($"Extend wire, start: {start}, end: {end}, fault: {E0.ConFlt}");
                throw new Exception("Wire not extending while locating coupon");
            }
        }

        private void RetractWire()
        {
            var start = E0.Position;
            var ArgsE = new MovementArgs(AxisID.E, -SampleWireLength, ToolheadSettings.NormalESpeed);
            CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, ArgsE,
                                          new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsE)));
            var end = E0.Position;
            if (Math.Abs(start - end - SampleWireLength) > 0.5)
            {
                Logger.WriteDebug($"Retract wire, start: {start}, end: {end}, fault: {E0.ConFlt}");
                throw new Exception("Wire not retracting while locating coupon");
            }
        }

        private void SetLimitButton2Handler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            try
            {
                switch (SelectedCoupon)
                {
                    case CouponTypes.PlateEdge:
                        var start = X0.Position;
                        var left = CouponLineSearch(X0, 20);
                        X0.MoveRelative(Directions.POSITIVE, Args.D + MeasureClearance, ToolheadSettings.NormalXYSpeed);
                        var right = CouponLineSearch(X0, -(Args.D + 2 * MeasureClearance));
                        Coupon[1] = new Complex((left + right) / 2, Y0.Position);
                        X0.MoveAbsolute(start, ToolheadSettings.NormalXYSpeed);
                        WaitForMotion(X0);                          // Move back to original position
                        break;
                    case CouponTypes.FlatPlate:                     // Nothing to do for SetLimit two for these types
                    case CouponTypes.Pipe:
                    default:
                        break;
                }
                CouponStepsDone |= IdentifyCouponSteps.SetLimit2;
            }
            catch (Exception e)
            {
                if (!IsAborted)
                {
                    var msg = $"Exception finding coupon: {e.Message}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.CannotFindCoupon, ModelNames.ToolHead0, msg));
                }
                CouponStepsDone &= ~IdentifyCouponSteps.SetLimit2;
            }
            CouponStepsDone &= CouponStepsDone & SetLimitMask;     // Mask out later steps that need to be done/redone after this change.
        }

        private bool WaitForTouch()
        {
            while (Messenger101.GetRegister<int>(Registers.Controller101.MOVE_XY_TO_TOUCH) > 0 && !IsAborted)
            {                                                       // Note that this is only for coordination.  The high speed test is done in the controller user program.
                Thread.Sleep(100);
            }
            if (IsAborted)
                throw new Exception("Operation aborted");
            return (Messenger101.GetRegister<int>(Registers.Controller101.MOVE_XY_TO_TOUCH) == 0);
        }

        private void WaitForMotion(Axis axis)
        {
            while (axis.IsInMotion && !IsAborted)
            {
                Thread.Sleep(100);
            }
            if (IsAborted)
                throw new Exception("Operation aborted");
        }

        private void WaitForHoming(Axis axis)
        {
            var status = axis.HomingStat;
            while ((int) status >= 0 && status < HomingStatType.HomeSuccessful && !IsAborted)
            {
                Logger.WriteDebug($"WaitForHoming: {status}, flt: {axis.ConFlt}, motion: {axis.IsInMotion}");
                Thread.Sleep(100);
                status = axis.HomingStat;
            }
            if (IsAborted)
                throw new Exception("Operation aborted");
        }

        /// <summary>
        /// Search for contact on the axis specified
        /// </summary>
        /// <param name="axis">Axis to move</param>
        /// <param name="MaxDistance">Distance and maximum direction to move while looking for wire touch</param>
        /// <returns></returns>
        private double CouponLineSearch(Axis axis, double MaxDistance)
        {
            ExtendWire();
            var StartingPoint = axis.Position;
            Messenger101.SetRegister<int>(Registers.Controller101.TOUCH_SPEED, axis.ConvertToCounts(ToolheadSettings.SlowXYSpeed)/2); // bdc
            Messenger101.SetRegister<int>(Registers.Controller101.MAX_XY_MOVEMENT_TO_TOUCH, axis.ConvertToCounts(MaxDistance));
            Messenger101.SetRegister<int>(Registers.Controller101.MOVE_XY_TO_TOUCH, ((int)axis.PortId) + 1);

            if (WaitForTouch())
            {
                var response = axis.Position;
                axis.MoveRelative(MaxDistance > 0 ? Directions.NEGATIVE : Directions.POSITIVE, 1, ToolheadSettings.SlowXYSpeed);
                WaitForMotion(axis);                                    // Move back from touch slightly (reverse direction)
                Logger.WriteDebug($"LineSearch Axis {((ReportingAxis)axis).Describe()}, Pos: {response}");
                RetractWire();
                return response;
            }
            else
            {
                RetractWire();
                throw new Exception("Wire didn't contact coupon");
            }
        }

        private const IdentifyCouponSteps PipeStepsForSetOrigin = IdentifyCouponSteps.CouponSelected | IdentifyCouponSteps.SetLimit1;
        private const IdentifyCouponSteps PlateEdgeStepsForSetOrigin = IdentifyCouponSteps.CouponSelected | IdentifyCouponSteps.SetLimit1 | IdentifyCouponSteps.SetLimit2;
        private const IdentifyCouponSteps FlatPlateStepsForSetOrigin = IdentifyCouponSteps.CouponSelected;
        private void SelectOriginGateHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs Args)
        {
            bool ok;
            switch (SelectedCoupon)
            {
                case CouponTypes.Pipe:
                    ok = (CouponStepsDone & PipeStepsForSetOrigin) == PipeStepsForSetOrigin;
                    break;
                case CouponTypes.PlateEdge:
                    ok = (CouponStepsDone & PlateEdgeStepsForSetOrigin) == PlateEdgeStepsForSetOrigin;
                    break;
                case CouponTypes.FlatPlate:
                    ok = (CouponStepsDone & FlatPlateStepsForSetOrigin) == FlatPlateStepsForSetOrigin;
                    break;
                default:
                    ok = false;                               // No origin selected
                    break;
            }
            if (ok)
                thisEvent.ReleaseEvent(this);
            else
            {
                var msg = $"Please set coupon limits before selecting origin";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.SetLimitBeforeSetOrigin, ModelNames.ToolHead0, msg));
                thisEvent.CancelEvent(this, Args);
            }
        }

        private double _OriginX = 0;
        private double OriginX
        {
            get { return _OriginX; }
            set
            {
                _OriginX = value;
                if (Toolhead0 != null)
                    Toolhead0.Offsets[0] = OriginX;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.OriginX, new DoubleArgs() { D = OriginX }));
            }
        }

        private double _OriginY = 0;
        private double OriginY
        {
            get { return _OriginY; }
            set
            {
                _OriginY = value;
                if (Toolhead0 != null)
                    Toolhead0.Offsets[1] = OriginY;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.OriginY, new DoubleArgs() { D = OriginY }));
            }
        }

        private void SelectOriginHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs Args)
        {
            if (sender != this)
            {
                var desired = Args.I;
                switch (SelectedCoupon)
                {
                    case CouponTypes.Pipe:
                        ComputeOriginPipe(ref desired);
                        break;
                    case CouponTypes.PlateEdge:
                        ComputeOriginPlateEdge(ref desired);
                        break;
                    case CouponTypes.FlatPlate:
                        ComputeOriginFlatPlate(ref desired);
                        break;
                    default:
                        desired = -1;                               // No origin selected
                        break;
                }

                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.SelectOrigin, new IntArgs() { I = desired }));
                                                                    // Indicate origin selected or not
                if (desired == -1)
                {
                    CouponStepsDone &= ~(IdentifyCouponSteps.SetOrigin | IdentifyCouponSteps.Measure);
                }
                else
                {
                    CouponStepsDone |= IdentifyCouponSteps.SetOrigin;
                                                                    // Mark step done
                    CouponStepsDone &= ~IdentifyCouponSteps.Measure;// Don't really need to remeasure, but do need to do offset calculation that comes with it.
                }
            }
        }

        /// <summary>
        /// Find pipe coupon from three points identified already
        /// Note: CouponX,Y assignments: 0 - 9:00, 1 - 6:00, 2 - 3:00, 3, 12:00
        /// </summary>
        /// <param name="desired"></param>
        private void ComputeOriginPipe(ref int desired)
        {
            Logger.WriteDebug($"ComputeOriginPipe, 0: {Coupon[0]}, 1: {Coupon[1]}, 2: {Coupon[2]}, 0: {Coupon[3]}");
            if (desired != 0)                                       // Only one button allowed
                desired = -1;                                       // No origin selected
            else if (Coupon[0] == Coupon[1] || Coupon[1] == Coupon[2] || Coupon[0] == Coupon[2])
            {
                desired = -1;                                       // No origin selected
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.IdenticalPoints, ModelNames.ToolHead0, $"Must have 3 unique points to find a circle"));
            }
            else
            {
                var working = (Coupon[2] - Coupon[0]) / (Coupon[1] - Coupon[0]);

                if (working.Imaginary == 0)
                {
                    desired = -1;                                   // No origin selected
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.CirclePointsCollinear, ModelNames.ToolHead0, $"Can't find a circle from collinear points"));
                }
                else
                {
                    var magnitude_w = working.Magnitude;
                    var center = (Coupon[1] - Coupon[0]) * (working - magnitude_w * magnitude_w)
                                / (2 * Complex.ImaginaryOne * working.Imaginary)
                                + Coupon[0];
                    var radius = (Coupon[0] - center).Magnitude;
                    Coupon[0] = center - radius;
                    Coupon[1] = center - radius * Complex.ImaginaryOne;
                    Coupon[2] = center + radius;
                    Coupon[3] = center + radius * Complex.ImaginaryOne; 
                    OriginX = center.Real;
                    OriginY = center.Imaginary;
                    CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.CouponSize, new DoubleArgs(2 * radius)));
                    Logger.WriteDebug($"ComputeOriginPipe, 0: {Coupon[0]}, 1: {Coupon[1]}, 2: {Coupon[2]}, 0: {Coupon[3]}");
                }
            }
        }

        private void ComputeOriginPlateEdge(ref int desired)
        {
            Coupon[2] = (Coupon[0] + Coupon[1])/ 2;                 // Sample at halfway point between front and back also
            switch(desired)
            {
                case 0:                                             // Origin at front
                    OriginX = Coupon[0].Real;
                    OriginY = Coupon[0].Imaginary;
                    break;
                case 1:                                             // Origin at center
                    OriginX = Coupon[2].Real;                   
                    OriginY = Coupon[2].Imaginary;
                    break;
                default:
                    desired = -1;
                    break;
            }
        }

        private void ComputeOriginFlatPlate(ref int desired)
        {
            if (desired >= 0 && desired < 5)
            {
                switch (desired)
                {
                    case 0:                                         // Center
                        OriginX = (ToolheadSettings.BuildAreaXMax + ToolheadSettings.BuildAreaXMin) / 2;
                        OriginY = (ToolheadSettings.BuildAreaYMax + ToolheadSettings.BuildAreaYMin) / 2;
                        break;
                    case 1:                                         // Back Left
                        OriginX = ToolheadSettings.BuildAreaXMin;
                        OriginY = ToolheadSettings.BuildAreaYMax;
                        break;
                    case 2:                                         // Front Left
                        OriginX = ToolheadSettings.BuildAreaXMin;
                        OriginY = ToolheadSettings.BuildAreaYMin;
                        break;
                    case 3:                                         // Front Right
                        OriginX = ToolheadSettings.BuildAreaXMax;
                        OriginY = ToolheadSettings.BuildAreaYMin;
                        break;
                    case 4:                                         // Back Right
                        OriginX = ToolheadSettings.BuildAreaXMax;
                        OriginY = ToolheadSettings.BuildAreaYMax;
                        break;
                    default:
                        desired = -1;                               // No origin selected
                        break;
                }
            }
        }

        private const IdentifyCouponSteps PipeStepsForMeasureCoupon = PipeStepsForSetOrigin | IdentifyCouponSteps.SetOrigin;
        private const IdentifyCouponSteps PlateEdgeStepsForMeasureCoupon = PlateEdgeStepsForSetOrigin | IdentifyCouponSteps.SetOrigin;
        private const IdentifyCouponSteps FlatPlateStepsForMeasureCoupon = FlatPlateStepsForSetOrigin | IdentifyCouponSteps.SetOrigin;
        private void MeasureCouponGateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            bool ok;
            switch (SelectedCoupon)
            {
                case CouponTypes.Pipe:
                    ok = (CouponStepsDone & PipeStepsForMeasureCoupon) == PipeStepsForMeasureCoupon;
                    break;
                case CouponTypes.PlateEdge:
                    ok = (CouponStepsDone & PlateEdgeStepsForMeasureCoupon) == PlateEdgeStepsForMeasureCoupon;
                    break;
                case CouponTypes.FlatPlate:
                    ok = (CouponStepsDone & FlatPlateStepsForMeasureCoupon) == FlatPlateStepsForMeasureCoupon;
                    break;
                default:
                    ok = false;
                    break;
            }
            if (!ok)
            {
                var msg = $"Please set origin before measuring coupon height";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.SetOriginBeforeMeasureCoupon, ModelNames.ToolHead0, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (!HardwareInitializationComplete)
            {
                var message = $"Controller must be initialized prior to moving any axis";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ControllerNotInitialized, ModelNames.ToolHead0, message));
                thisEvent.CancelEvent(this, args);
            }
            else if (WireInContact)
            {
                var msg = "Please resposition head so that wire is not touching coupon and retry";
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.WireAlreadyTouching, ModelNames.ToolHead0, msg));
            }
            else if (!X0.IsEnabled || !Y0.IsEnabled || !Z1.IsEnabled)
            {
                string message = "x,y and z axes must be ready";
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.AxesNotReady, ModelNames.ToolHead0, message));
            }
            else if (X0.IsInMotion || Y0.IsInMotion || Z1.IsInMotion)
            {
                string message = "Axes must not be in motion when setting measuring coupon";
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.StopMotionBeforeMeasuringCoupon, ModelNames.ToolHead0, message));
            }
            else if (Homing || !X0.IsHomeSuccessful || !Y0.IsHomeSuccessful || !Z1.IsHomeSuccessful)
            {
                string message = "Please make sure X, Y, Z axes are homed prior to measuring coupon";
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.HomeBeforeMeasuringCoupon, ModelNames.ToolHead0, message));
            }
            else if (!IsSynchronized)
            {
                string message = "Z axis must be syncronized to measure coupon";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ZAxisNotSynchronized, ModelNames.AxisZ, message));
                thisEvent.CancelEvent(this, args);
            }
            else
            {
                thisEvent.ReleaseEvent(this);
            }
        }

        private void MeasureCouponHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs Args)
        {
            if (sender != this)
            {
                List<double[]> SamplePoints = new List<double[]>();
                int n; 
                switch (SelectedCoupon)
                {
                    case CouponTypes.Pipe:
                        n = 4;
                        break;
                    case CouponTypes.PlateEdge:
                        n = 3;
                        break;
                    case CouponTypes.FlatPlate:
                        n = 1;
                        break;
                    default:
                        n = 0;
                        break;
                }

                for (int i = 0; i < n; i++)
                {
                    double[] SamplePoint = new double[3];
                    SamplePoint[0] = Coupon[i].Real - Toolhead0.Offsets[0];
                    SamplePoint[1] = Coupon[i].Imaginary - Toolhead0.Offsets[1];
                    SamplePoint[2] = Z1.Position;
                    SamplePoints.Add(SamplePoint);
                }

                AutoResetEvent StillMeasuring = new AutoResetEvent(false);

                if (SamplePoints.Count != 0)                        // Measure if sample points to do (no error so far)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<AdjustZOffsetArgs>(this, AppEvents.AdjustZOffset, new AdjustZOffsetArgs(SamplePoints, false),
                                                   new TaskEvent<BaseArgs>(this, AppEvents.MoveToOrigin, null,
                                                   new TaskEvent<WaitForEventArgs>(this, CommonEvents.WaitForThisTaskToFinish, new WaitForEventArgs(StillMeasuring), null, true))));
                    StillMeasuring.WaitOne();                       // Wait for measurement process

                    CouponStepsDone |= IdentifyCouponSteps.Measure; // Mark Measure step done
                }
            }
        }

        private void MoveToOriginGateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("StartMove, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if ((CouponStepsDone & IdentifyCouponSteps.SetOrigin) != 0)
                thisEvent.ReleaseEvent(this);
            else
            {
                var msg = $"Please set origin first";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.SetOriginBeforeMovingToIt, ModelNames.ToolHead0, msg));
                thisEvent.CancelEvent(this, args);
            }
        }

        private void MoveToOriginHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            var ArgsX = new MovementArgs(AxisID.X, OriginX);
            var ArgsY = new MovementArgs(AxisID.Y, OriginY);
            CommonEvents.Processor.DoTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsX,
                                           new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsY,
                                           new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsX,
                                           new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsY)))));
        }

        private void DryRunGateHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("DryRunGateHandler, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if ((CouponStepsDone & IdentifyCouponSteps.Measure) == 0)
            {
                var msg = $"Please measure part first";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.MeasurePartBeforeDryRun, ModelNames.ToolHead0, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private void PrintGateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("PrintGateHandler, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if ((CouponStepsDone & IdentifyCouponSteps.Measure) == 0)
            {
                var msg = $"Please measure part first";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.MeasurePartBeforeDryRun, ModelNames.ToolHead0, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private bool WireInContact;
        private void WireInContactHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            WireInContact = Args.B;
        }

        private bool HardwareCompleteGateRequested = false;
        private void HardwareCompleteGateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            HardwareCompleteGateRequested = true;
            if (HardwareInitializationComplete)
                CommonEvents.HardwareComplete.ReleaseEvent(this);
        }

        private bool Homing = false;
        private void HomeGateHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            if (!HardwareInitializationComplete)
            {
                var message = $"Controller must be initialized prior to homing any axis";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ControllerNotInitialized, ModelNames.ToolHead0, message));
                ThisEvent.CancelEvent(this, Args);
            }
            else if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before moving axes";
                Logger.WriteDebug("StartMove, " + message);
                ThisEvent.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else
            {
                bool CannotHomeNow = ((Args.I & (1 << (int)AxisID.X)) != 0 && X0.IsInMotion) ||
                                     ((Args.I & (1 << (int)AxisID.Y)) != 0 && Y0.IsInMotion) ||
                                     ((Args.I & ((1 << (int)AxisID.Z) | (1 << (int)AxisID.Z1))) != 0 && Z1.IsInMotion);
                if (CannotHomeNow)
                {
                    var msg = $"Please wait for all motion to finish before homing";
                    ThisEvent.CancelEvent(this, Args);
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.AxisInMotionWhenHomeRequested, ModelNames.ToolHead0, msg));
                }
                else if (Homing)
                {
                    string message = "Please wait for current homing operation to finish";
                    ThisEvent.CancelEvent(this, Args);
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ZAxisSynchronized, ModelNames.ToolHead0, message));
                }
                else
                {
                    ThisEvent.ReleaseEvent(this);
                }
            }
        }

        private void HomeHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            Logger.WriteDebug($"HomeHandler");
            Homing = true;

            if ((Args.I & ((1 << (int)AxisID.Z) | (1 << (int)AxisID.Z1) | (1 << (int)AxisID.Z2) | (1 << (int)AxisID.Z3))) != 0)
            {                                                       // Need to home one of the z axes
                SyncAxes_Disable();                                 // All Z axes home individually, even when homing all three at once.

                if ((Args.I & (1 << (int)AxisID.Z)) != 0)
                {
                    SyncAxes_SetOffsets(ToolheadSettings.Z2OffsetFromHome, ToolheadSettings.Z3OffsetFromHome);
                    SyncAxes_Home();                                // Will move to home, and use new offsets to move axes to correct position to level
                                                                    // User program controls homing when all three z axes homed at the same time
                    if (Z1.IsHomeSuccessful && Z2.IsHomeSuccessful && Z3.IsHomeSuccessful)
                    {
                        Z1.SetPositionLimitsAndHome(false);         // Set home position to config home position and limits
                        Z2.SetPosition(Z1.Position);                // Set position to same as Z1
                        Z3.SetPosition(Z1.Position);
                    }
                    else
                    {
                        var msg = $"Z Axis homing unsuccessful, values: {AttributeHelpers.GetAttributesForEnum(Z1.HomingStat)}, {AttributeHelpers.GetAttributesForEnum(Z2.HomingStat)}, {AttributeHelpers.GetAttributesForEnum(Z3.HomingStat)}";
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisZ, msg));
                    }
                    Z2.SetPosition(Z1.Position);                    // Set position to same as Z1
                    Z3.SetPosition(Z1.Position);
                }
                else
                {
                    if ((Args.I & (1 << (int)AxisID.Z1)) != 0)
                    {
                        Z1.Home();
                        WaitForHoming(Z1);
                        if (Z1.IsHomeSuccessful)
                        {
                            Z1.SetPositionLimitsAndHome(false);     // Set home position to config home position and limits
                            Z2.SetPosition(Z1.Position);            // Set position to same as Z1
                            Z3.SetPosition(Z1.Position);
                        }
                        else
                        {
                            var msg = $"Z1 Axis homing unsuccessful: {AttributeHelpers.GetAttributesForEnum(Z1.HomingStat)}";
                            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisZ, msg));
                        }
                        Z2.SetPosition(Z1.Position);                // Set position to same as Z1
                        Z3.SetPosition(Z1.Position);
                    }
                    else if ((Args.I & (1 << (int)AxisID.Z2)) != 0)
                    {
                        Z2.Home();
                        WaitForHoming(Z2);
                        if (!Z2.IsHomeSuccessful)
                        {
                            var msg = $"Z2 Axis homing unsuccessful: {AttributeHelpers.GetAttributesForEnum(Z2.HomingStat)}";
                            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisZ2, msg));
                        }
                        Z2.SetPosition(Z1.Position);                // Set position to same as Z1
                    }
                    else if ((Args.I & (1 << (int)AxisID.Z3)) != 0)
                    {
                        Logger.WriteDebug($"MotionMode: {Z3.MotionMode}");
                        Z3.Home();
                        Logger.WriteDebug("after home written");
                        WaitForHoming(Z3);
                        if (!Z3.IsHomeSuccessful)
                        {
                            var msg = $"Z3 Axis homing unsuccessful: {AttributeHelpers.GetAttributesForEnum(Z3.HomingStat)}";
                            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisZ3, msg));
                        }
                        Z3.SetPosition(Z1.Position);                // Set position to same as Z1
                    }
                }
            }

            if ((Args.I & (1 << (int)AxisID.X)) != 0)               // Start homing x but don't wait to allow Y axis homing at the same time
            {
                X0.SetPositionLimits(-30E6, 30E6);                  // Let move far enough no matter what initial position is
                X0.Home();
            }

            if ((Args.I & (1 << (int)AxisID.Y)) != 0)               // Start homing y
            {
                Y0.SetPositionLimits(-30E6, 30E6);                  // Let move far enough no matter what initial position is
                Y0.Home();
                WaitForHoming(Y0);
                if (Y0.IsHomeSuccessful)                            // Wait for y axis homing to complete
                    Y0.SetPositionLimitsAndHome(true);
                else
                {
                    var msg = $"Y Axis homing unsuccessful, error: {AttributeHelpers.GetAttributesForEnum(Y0.HomingStat)}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisY, msg));
                }
            }

            if ((Args.I & (1 << (int)AxisID.X)) != 0)               // X homing started earlier, wait for it to finish now that Y axis is done
            {
                WaitForHoming(X0);
                if (X0.IsHomeSuccessful)
                    X0.SetPositionLimitsAndHome(true);              // Set home position to zero, config limits
                else
                {
                    var msg = $"X Axis homing unsuccessful, error: {AttributeHelpers.GetAttributesForEnum(X0.HomingStat)}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.HomingUnsuccessful, ModelNames.AxisX, msg));
                }
            }

            if (!IsAborted)
            {
                SyncAxes_Reset();
                Thread.Sleep(250);                                  // Let axes settle
            }
            Logger.WriteDebug($"Exiting Home, Positions: {Z1.Position:F3}, {Z2.Position:F3}, {Z3.Position:F3}");

            Homing = false;
            Logger.WriteDebug($"HomeHandler end");
        }

        #region Synchronize Axes Methods

        private void RecoverAxesHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Recover();
        }

        /// <summary>
        /// Synchronize Z axes
        /// </summary>
        /// <returns>true if successful, false if error (reported)</returns>
        public bool SyncAxes_Enable()
        {
            Messenger101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
            Logger.WriteDebug($"Enabling Sync Axes...");
            int i = ToolheadSettings.TimeOut_Desync / 100 + 1;
            while ((Z1.IsInMotion |
                    Z1.MotionMode != MotionModeType.PTP |
                    Z2.MotionMode != MotionModeType.ECAM_Dir |
                    Z3.MotionMode != MotionModeType.ECAM_Dir |
                    Messenger101.GetRegister<bool>(Registers.Controller101.AXES_RESET_Z) |
                    !Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z)
                   ) &&
                   !IsAborted && i > 0)
            {
                Thread.Sleep(100);
                i--;
            }

            if (IsSynchronized)
                return true;
            else
            {
                string message = $"Cannot synchronize Z axes";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.CannotSynchZAxes, ModelNames.AxisZ, message));
                return false;
            }
        }

        /// <summary>
        /// Unsynchronize Z axes
        /// </summary>
        /// <returns>true if successful, false if error (reported)</returns>
        public bool SyncAxes_Disable()
        {
            Messenger101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
            Logger.WriteDebug($"Disabling Sync Axes...");

            int i = ToolheadSettings.TimeOut_Desync / 100 + 1;
            while ((Z1.IsInMotion |
                    Z1.MotionMode != MotionModeType.PTP |
                    Z2.MotionMode != MotionModeType.PTP |
                    Z3.MotionMode != MotionModeType.PTP |
                    Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z)
                   ) &&
                   !IsAborted && i > 0)
            {
                Thread.Sleep(100);
                i--;
            }
            Logger.WriteDebug($"Disabling Sync Axes, Done");
            if (!IsSynchronized)
                return true;
            else
            {
                string message = $"Cannot unsynchronize Z axes";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.CannotUnSynchZAxes, ModelNames.AxisZ, message));
                return false;
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void SyncAxes_Home()
        {
            Messenger101.SetRegister<bool>($"{Registers.Controller101.AXES_HOME_Z}", true);
                                                                    // Hardware home all Z axes
            while (Messenger101.GetRegister<bool>(Registers.Controller101.AXES_HOME_Z) && !IsAborted)
            {
                Thread.Sleep(200);
            }
        }

        public void Recover()
        {
            CommonEvents.Processor.DoTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs(false)));
            if (!Messenger101.IsConnected)
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, CommonEvents.SoftInit));
            if (Messenger101.IsConnected)
            {
                MainAxes.ForEach(a => a.Reset());
                MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
                SyncAxes_Reset();
                E0.Stop();
                E0.Enable();
            }
        }

        /// <summary>
        /// Commands a reset to the Synchronized axes, after reset axis will be in sync mode.
        /// </summary>
        public void SyncAxes_Reset()
        {
            Logger.WriteDebug($"SyncAxes_Reset, Positions: {Z1.Position}, {Z2.Position}, {Z3.Position}, Aborted: {IsAborted}");
            if (IsAborted)
                return;
            Messenger101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_RESET_Z}", ON_OFF.ON);

            Logger.WriteDebug($"Resetting Sync Axes...");
            Task task = Task.Run(() =>
            {
                Thread.Sleep(1000);                                 // Sleep a bit to allow reset to occur
                while (!IsAborted &&
                       (Z1.IsInMotion |
                        Z1.MotionMode != MotionModeType.PTP |
                        Z2.MotionMode != MotionModeType.ECAM_Dir |
                        Z3.MotionMode != MotionModeType.ECAM_Dir |
                        Messenger101.GetRegister<bool>(Registers.Controller101.AXES_RESET_Z) |
                        !Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z)))
                {
                    Logger.WriteDebug($"Sync, Z1Motion: {Z1.IsInMotion}, Z1,2,3 Motion Mode: {Z1.MotionMode}, {Z2.MotionMode}, {Z3.MotionMode}");
                    Logger.WriteDebug($"Sync, Reset Flag: {Messenger101.GetRegister<bool>(Registers.Controller101.AXES_RESET_Z)}, Sync Flag: {Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z)}");
                    if (IsAborted)
                    {
                        return;
                    }
                    Messenger101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_RESET_Z}", ON_OFF.ON);
                                                                    // User program may not be up yet.  if it starts, it will zero the reset flag and the reset won't occur, so set flag again.
                    Thread.Sleep(2000);                             // Sleep a bit to allow reset to occur
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((ToolheadSettings.TimeOut_ResetAxis))))
                return;
            else
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.AxisZ, "Timeout: SyncAxes Reset"));
                return;
            }
        }

        /// <summary>
        /// Commands the offsets to the Synchronized Z Axis
        /// </summary>
        /// <param name="z2Offset"> In User Units (mm) </param>
        /// <param name="z3Offset"> In User Units (mm) </param>
        public void SyncAxes_SetOffsets(double z2Offset, double z3Offset)
        {
            Messenger101.SetRegister<int>(Registers.Controller101.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(z2Offset));
            Messenger101.SetRegister<int>(Registers.Controller101.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(z3Offset));
        }

        public void SyncAxes_Abort()
        {
            if (Messenger101.GetRegister<bool>(Registers.Controller101.AXES_HOME_Z))
                SynchronizedAxes.ForEach(a => a.Abort());
            Messenger101.SetRegister<ON_OFF>($"{Registers.Controller101.AXES_ABORT_Z}", ON_OFF.ON);
        }

        #endregion Synchronize Axes Methods

        private bool EStopPressed = false;
        private void EStopPressedHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            if (EStopPressed != args.B)
            {
                EStopPressed = args.B;
                if (EStopPressed)
                {
                    var errorReport = "Emergency Stop Pressed; All axes halted";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.EStopPressed, ModelNames.ToolHead0, errorReport));
                                                                    // Use toolhead model name here or we will get one error message for each axis
                }
                else
                {
                    Thread.Sleep(2000);                             // Wait for power relay to trip
                    var Args = new HseEventArgs(ErrorSeverity.ResolveError, (uint)ErrorCodes.EStopPressed, ModelNames.ToolHead0, "");
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, Args,
                                                   new TaskEvent<BaseArgs>(this, AppEvents.RecoverAxes, null,
                                                   new TaskEvent<BaseArgs>(this, AppEvents.RecoverAxesComplete, null))));
                }
            }
        }

        private void StopCNCHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            Messenger101.SetRegister(E0.CncMotionMode.ToString(), (int)ExtruderMotionModeType.DISABLE);
        }

        private double[] LevelHeight1 = new double[3];
        private void SetLevelButton1Handler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            var SaveZ = Toolhead0.Z.Position;
            CalibrationMinZ = SaveZ - 20;                           // Permit larger movement when requested by hand
            if (MeasureOneHeight())
            {
                LevelHeight1[0] = Toolhead0.X.Position;
                LevelHeight1[1] = Toolhead0.Y.Position;
                LevelHeight1[2] = PartHeight;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight1, new DoubleArgs(PartHeight)));
                Toolhead0.Z.MoveAbsolute(SaveZ, ToolheadSettings.NormalZSpeed);
                if (MotionResult(eMotionAxis.Z))
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ErrorMovingBack, ModelNames.AxisZ, "Error Moving back to measurement starting height"));
            }
        }

        private double[] LevelHeight2 = new double[3];
        private void SetLevelButton2Handler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            var SaveZ = Toolhead0.Z.Position;
            CalibrationMinZ = SaveZ - 20;                           // Permit larger movement when requested by hand
            if (MeasureOneHeight())
            {
                LevelHeight2[0] = Toolhead0.X.Position;
                LevelHeight2[1] = Toolhead0.Y.Position;
                LevelHeight2[2] = PartHeight;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight2, new DoubleArgs(PartHeight)));
                Toolhead0.Z.MoveAbsolute(SaveZ, ToolheadSettings.NormalZSpeed);
                if (MotionResult(eMotionAxis.Z))
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ErrorMovingBack, ModelNames.AxisZ, "Error Moving back to measurement starting height"));
            }
        }

        private double[] LevelHeight3 = new double[3];
        private void SetLevelButton3Handler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            var SaveZ = Toolhead0.Z.Position;
            CalibrationMinZ = SaveZ - 20;                           // Permit larger movement when requested by hand
            if (MeasureOneHeight())
            {
                LevelHeight3[0] = Toolhead0.X.Position;
                LevelHeight3[1] = Toolhead0.Y.Position;
                LevelHeight3[2] = PartHeight;
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight3, new DoubleArgs(PartHeight)));
                Toolhead0.Z.MoveAbsolute(SaveZ, ToolheadSettings.NormalZSpeed);
                if (MotionResult(eMotionAxis.Z))
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ErrorMovingBack, ModelNames.AxisZ, "Error Moving back to measurement starting height"));
            }
        }

        private double z2Offset;
        private double z3Offset;
        private void ApplyLevelOffsetsHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (LevelHeight1[2] <= 1 || LevelHeight2[2] <= 1 || LevelHeight3[2] <= 1)
            {
                var msg = $"Please measure at all three bed leveling points before applying them";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.LevelPointsBad, ModelNames.ToolHead0, msg));
            }
            else if (LevelHeight1[1] - LevelHeight2[1] < 200)
            {
                var msg = $"Please select points 1 and 2 further apart";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.LevelPointsBad, ModelNames.ToolHead0, msg));
            }
            else if (LevelHeight3[0] - LevelHeight2[0] < 200)
            {
                var msg = $"Please select points 2 and 3 further apart";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.LevelPointsBad, ModelNames.ToolHead0, msg));
            }
            else
            {
                z2Offset += (LevelHeight2[2] - LevelHeight1[2]) * (ToolheadSettings.FrontToBackWormDistance) / (LevelHeight1[1] - LevelHeight2[1]);
                z3Offset += (LevelHeight2[2] - LevelHeight3[2]) * (ToolheadSettings.FrontWormDistance) / (LevelHeight3[0] - LevelHeight2[0]);

                var PlaneNormal = CrossProduct(Difference(LevelHeight1, LevelHeight2), Difference(LevelHeight3, LevelHeight2));
                var magnitude = Magnitude(PlaneNormal);
                z2Offset = PlaneNormal[1] * ToolheadSettings.FrontToBackWormDistance / magnitude;
                z3Offset = PlaneNormal[0] * ToolheadSettings.FrontWormDistance / magnitude;

                DoLevelAdjustment();
            }
        }

        public double[] CrossProduct(double[] left, double[] right)
        {
            if ((left.Length != 3 || right.Length != 3))
            {
                string message = "Vectors must have a length of 3.";
                throw new Exception(message);
            }
            var result = new double[3];
            result[0] = left[1] * right[2] - left[2] * right[1];
            result[1] = -left[0] * right[2] + left[2] * right[0];
            result[2] = left[0] * right[1] - left[1] * right[0];

            return result;
        }

        public double[] Difference(double[] left, double[] right) 
        {
            if ((left.Length != 3 || right.Length != 3))
            {
                string message = "Vectors must have a length of 3.";
                throw new Exception(message);
            }
            var result = new double[3];
            result[0] = left[0] - right[0];
            result[1] = left[1] - right[1];
            result[2] = left[2] - right[2];

            return result;
        }

        public double DotProduct(double[] left, double[] right) 
        {
            if ((left.Length != 3 || right.Length != 3))
            {
                string message = "Vectors must have a length of 3.";
                throw new Exception(message);
            }
            double result = left[0] * right[0] + left[1] * right[1] + left[2] * right[2];

            return result;
        }

        public double Magnitude(double[] vector)
        {
            if (vector.Length != 3)
            {
                string message = "Vectors must have a length of 3.";
                throw new Exception(message);
            }
            return Math.Sqrt(Sqr(vector[0]) + Sqr(vector[1]) + Sqr(vector[2]));
        }

        private double Sqr(double x)
        {
            return x * x;
        }

        private bool DoLevelAdjustment()
        {
            Logger.WriteDebug($"DoLevelAdjustment, z2Offset: {z2Offset}, z3Offset: {z3Offset}");

            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.Z2OffsetFromHome, new DoubleArgs(z2Offset),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.Z3OffsetFromHome, new DoubleArgs(z3Offset))));

            if (!IsSynchronized)
            {
                var message = $"DoLevelAdjustment: Z axis not synchronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ZAxisNotSynchronized, ModelNames.BlTouch, message));
            }
            else if (Toolhead0.IsInMotion)
            {
                var message = $"DoLevelAdjustment: Axis already in motion when Level Bed requested";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.AxisAlreadyInMotion, ModelNames.BlTouch, message));
            }
            else if (Math.Abs(z2Offset) > 5)
            {
                var msg = $"Z2 offset too large.  Move Z2 home sensor closer to Z sensor or re-do height measurement";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.LevelPointsBad, ModelNames.ToolHead0, msg));
            }
            else if (Math.Abs(z3Offset) > 5)
            {
                var msg = $"Z3 offset too large.  Move Z3 home sensor closer to Z sensor or re-do height measurement";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.LevelPointsBad, ModelNames.ToolHead0, msg));
            }
            else
            {
                try
                {
                    SyncAxes_SetOffsets(z2Offset, z3Offset);
                    Thread.Sleep(3000);                             // Allow Z axes to readjust

                    if (GetAxesFault() || IsAborted)
                        throw new Exception("Error leveling bed");

                    return true;
                }
                catch (Exception ex)
                {
                    string message = $"Error leveling bed: {ex.Message}";
                    Logger.WriteError(message);
                    IsAborted = true;
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.ToolHead0, message));
                }
                finally
                {
                    CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
                }
            }
            return false;
        }

        private void SaveLevelOffsetsHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (DoLevelAdjustment())
            {
                ToolheadSettings.Z2OffsetFromHome = z2Offset;
                ToolheadSettings.Z3OffsetFromHome = z3Offset;
                ToolheadSettings.Save();
            }
        }

        private void LevelBedHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (!IsSynchronized)
            {
                var message = $"LevelBed: Z axis not synchronized.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ZAxisNotSynchronized, ModelNames.BlTouch, message));
            }
            else if (Toolhead0.IsInMotion)
            {
                var message = $"LevelBed: Axis already in motion when Level Bed requested";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.AxisAlreadyInMotion, ModelNames.BlTouch, message));
            }
            else if ((ToolheadSettings.LeftRearBedLevelPoint[1] - ToolheadSettings.LeftFrontBedLevelPoint[1] < 100) || (ToolheadSettings.RightFrontBedLevelPoint[0] - ToolheadSettings.LeftFrontBedLevelPoint[0] < 100))
            {
                var message = $"LevelBed: Error in points specified for bed leveling";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.BedLevelingPointsError, ModelNames.BlTouch, message));
            }
            else
            {
                try
                {
                    TaskEventBase Task = null;
                    {
                        CalibrationMinZ = Toolhead0.Z.Position - 20;// Allow 20mm movement to find bed

                        MeasureOneHeight(ToolheadSettings.LeftFrontBedLevelPoint, LevelHeight2);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight2, new DoubleArgs(LevelHeight2[2])));

                        MeasureOneHeight(ToolheadSettings.RightFrontBedLevelPoint, LevelHeight3);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight3, new DoubleArgs(LevelHeight3[2])));

                        MeasureOneHeight(ToolheadSettings.LeftRearBedLevelPoint, false);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight1, new DoubleArgs(LevelHeight1[2])));

                        z2Offset += (LevelHeight2[2] - LevelHeight1[2]) * (ToolheadSettings.FrontToBackWormDistance) / (LevelHeight1[1] - LevelHeight2[1]);
                        z3Offset += (LevelHeight2[2] - LevelHeight3[2]) * (ToolheadSettings.FrontWormDistance) / (LevelHeight3[0] - LevelHeight2[0]);

                        DoLevelAdjustment();

                        MeasureOneHeight(ToolheadSettings.LeftFrontBedLevelPoint, LevelHeight2);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight2, new DoubleArgs(LevelHeight2[2])));

                        MeasureOneHeight(ToolheadSettings.RightFrontBedLevelPoint, LevelHeight3);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight3, new DoubleArgs(LevelHeight3[2])));

                        MeasureOneHeight(ToolheadSettings.LeftRearBedLevelPoint, LevelHeight1);
                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LevelHeight1, new DoubleArgs(LevelHeight1[2])));
                    }

                    if (GetAxesFault() || IsAborted)
                        throw new Exception("Error leveling bed");
                }
                catch (Exception ex)
                {
                    string s = $"Error leveling bed: {ex.Message}";
                    Logger.WriteError(s);
                    var message = $"Touch Routine T{Toolhead0.ID} {s}";
                    IsAborted = true;
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
                }
                finally
                {
                    CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
                }
            }
        }


        private void TerminateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            IsAborted = true;
        }

        protected override void Dispose(bool Disposing)
        {
        }
    }
}

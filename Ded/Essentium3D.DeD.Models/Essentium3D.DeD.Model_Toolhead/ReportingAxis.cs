using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using DeD.Model_Toolhead;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models.Agito;

namespace Essentium3D.DeD.Model_Toolhead
{
    public class ReportingAxis : AgitoMainAxis, IDescribe
    {
        private const string StatusMon = "Status";
        public readonly string PortIDStr;
        private ModelNames ModelName;
        int GuiID;

        private MonitorItem<double> Position;
        private MonitorItem<double> Velocity;
        private MonitorItem<ON_OFF> MotorOn;
        private MonitorItem<double> Current;
        private MonitorItem<HomingStatType> HomingStat;
        private MonitorItem<MotionStatType> MotionStatus;
        private MonitorItem<MotionReasonType> MotionReason;
        private MonitorItem<ConFlt> ConFlt;
        private MonitorItem<HWProtectBits> HWProtectBits;
        private MonitorItem<StatReg> StatReg;
        private MonitorItem<CiStatus_1> CiStatus_1;

        public AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFlt.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        public ReportingAxis(ModelNames modelName, AxisConfiguration configuration, string ControllerName, Messenger axisMessenger) : base(configuration, axisMessenger)
        {
            PortIDStr = PortId.ToString();
            ModelName = modelName;
            GuiID = (int)AxisIdToAxisID(ID);

            Position = new MonitorItem<double>(ControllerName, StatusMon, PortIDStr, "Pos", x => this.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Position, new IntDoubleArgs() { I = GuiID, D = x }, null, false, false));
            Velocity = new MonitorItem<double>(ControllerName, StatusMon, PortIDStr, "Vel[3]", x => this.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Velocity, new IntDoubleArgs() { I = GuiID, D = x }, null, false, false));
            MotorOn = new MonitorItem<ON_OFF>(ControllerName, StatusMon, PortIDStr, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotorOn, new Int2String2Args(x) { I = GuiID, I2 = (int)x }, null, false, false));
            Current = new MonitorItem<double>(ControllerName, StatusMon, PortIDStr, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Current, new IntDoubleArgs() { I = GuiID, D = x }, null, false, false));
            HomingStat = new MonitorItem<HomingStatType>(ControllerName, StatusMon, PortIDStr, "HomingStat", x => (HomingStatType)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.HomingStat, new Int2String2Args(x) { I = GuiID, I2 = (int)x }, null, false, false));
            MotionStatus = new MonitorItem<MotionStatType>(ControllerName, StatusMon, PortIDStr, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotionStatus, new Int2String2Args(x) { I = GuiID, I2 = (int)x }, null, false, false));
            MotionReason = new MonitorItem<MotionReasonType>(ControllerName, StatusMon, PortIDStr, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotionReason, new Int2String2Args(x) { I = GuiID, I2 = (int)x }, null, false, false));
            ConFlt = new MonitorItem<ConFlt>(ControllerName, StatusMon, PortIDStr, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = GuiID, I2 = (int)x }, null, false, false));
            HWProtectBits = new MonitorItem<HWProtectBits>(ControllerName, StatusMon, PortIDStr, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = GuiID, I2 = (int)x }, null, false, false));
            StatReg = new MonitorItem<StatReg>(ControllerName, StatusMon, PortIDStr, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = GuiID, I2 = (int)x }, null, false, false));
            CiStatus_1 = new MonitorItem<CiStatus_1>(ControllerName, StatusMon, PortIDStr, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = GuiID, I2 = (int)x }, null, false, false));

            List<MonitorBase> list = new List<MonitorBase>()
            {
                Position,
                Velocity,
                MotorOn,
                Current,
                HomingStat,
                MotionStatus,
                MotionReason,
                ConFlt,
                HWProtectBits,
                StatReg,
                CiStatus_1
            };

            var ErrorCheckItem = new MonitorMethod(ControllerName, StatusMon, "ErrorCheck", ErrorCheck);
            TaskEventBase Task = new TaskEvent<MonitorArgs>(this, CommonEvents.MonitorMethod, new MonitorArgs(ErrorCheckItem));
                                                                    // Add routine to tell us when we are done
            foreach (var item in list)
            {
                Task = new TaskEvent<MonitorArgs>(this, CommonEvents.MonitorItem, new MonitorArgs(item), Task);
            }

            CommonEvents.Processor.DoTask(Task);

            GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
            GatedEventBase.Subscribe(AppEvents.RecoverAxesComplete, RecoverAxesCompleteHandler);
            GatedEventBase.Subscribe(CommonEvents.IOInitComplete, IOInitCompleteHandler);
        }

        private void IOInitCompleteHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            DownloadParameters(InitialConfiguration);               // Set drive parameters
            Logger.WriteDebug($"Axis {Describe()} IOInitCompleteDone");
        }

        private bool EStopPressed = false;
        private bool RecoveryInProgress = false;
        private void EStopPressedHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            if (EStopPressed != args.B)
            {
                EStopPressed = args.B;
                if (EStopPressed)
                    RecoveryInProgress = true;                      // Don't display errors until recovery complete
            }
        }

        private void RecoverAxesCompleteHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            RecoveryInProgress = false;
        }

        public void SetPositionLimitsAndHome(bool HomeIsZero)
        {
            SetPosition(HomeIsZero ? 0 : InitialConfiguration.HomePosition);
            SetPositionLimits(InitialConfiguration.MinPositionLimit, InitialConfiguration.MaxPositionLimit);
        }

        public void SetPositionLimits()
        {
            SetPositionLimits(InitialConfiguration.MinPositionLimit, InitialConfiguration.MaxPositionLimit);
        }

        private void ErrorCheck()
        {
            bool FoundError = false;
            if (Errors != AxisErrorCodes.NO_ERROR)
            {
                Logger.WriteDebug($"{PortIdChar} ErrorCheck, Errors: {Errors}, Fault: {ConFlt.Value}, Status: {StatReg.Value}, CI: {CiStatus_1.Value}");
                if (!RecoveryInProgress)
                {
                    string errorReport = null;

                    AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);
                    if (error != AxisErrorCodes.NO_ERROR)
                        errorReport += $"{error} \n";

                    if (ConFlt.Value != Essentium3D.Agito.Domain.ConFlt.NO_FAULT)
                    {
                        error |= AgitoErrorMapper.ConFltToHSEAxisErrors(ConFlt.Value);
                        errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFlt.Value) + "\n";
                    }

                    if (error != AxisErrorCodes.NO_ERROR)
                    {
                        errorReport = $"Axis {ID} Error Report:\n{errorReport}";
                        var args = new HseEventArgs((error & AxisErrorCodes.CRITICAL_ERROR) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical,
                                                    (uint)ErrorCodes.AxisError, ModelNames.Extruder, errorReport);
                        CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, args));
                    }
                }
            }
        }

        private AxisID AxisIdToAxisID(AxisId id)
        {
            switch(id)
            {
                case AxisId.X0:
                    return AxisID.X;
                case AxisId.Y0:
                    return AxisID.Y;
                case AxisId.Z1:
                    return AxisID.Z;
                case AxisId.E0:
                    return AxisID.E;
                case AxisId.Z2:
                    return AxisID.Z2;
                case AxisId.Z3:
                    return AxisID.Z3;
                default:
                    throw new Exception($"Reporting Axis: unrecognized axis {id}");
            }
        }

        public string Describe()					// Describes this model for use in a log file
        {
            return $"Axis: {ID}";
        }

    }
}

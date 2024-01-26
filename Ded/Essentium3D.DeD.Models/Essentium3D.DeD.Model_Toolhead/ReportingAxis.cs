using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium.Agito.Hse.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models.Agito;
using DeD.Model_Toolhead;

namespace Essentium3D.DeD.Model_Toolhead
{
    public class ReportingAxis : AgitoMainAxis, IDescribe
    {
        private const string StatusMon = "Status";
        public readonly string PortIDStr;

        private MonitorItem<double> PositionX;
        private MonitorItem<double> VelX;
        private MonitorItem<ON_OFF> MotorOnX;
        private MonitorItem<double> XCurrent;
        private MonitorItem<HomingStatType> HomingStatX;
        private MonitorItem<MotionStatType> MotionStatusX;
        private MonitorItem<MotionReasonType> MotionReasonX;
        private MonitorItem<ConFlt> ConFlt;
        private MonitorItem<HWProtectBits> HWProtectBits;
        private MonitorItem<StatReg> StatReg;
        private MonitorItem<CiStatus_1> CiStatus_1;

        public AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFlt.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        public ReportingAxis(AxisConfiguration configuration, string ControllerName, Messenger axisMessenger) : base(configuration, axisMessenger)
        {
            PortIDStr = PortId.ToString();

            PositionX = new MonitorItem<double>(ControllerName, StatusMon, "Pos", x => this.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Position, new IntDoubleArgs() { I = (int)ID, D = x }));
            VelX = new MonitorItem<double>(ControllerName, StatusMon, "Vel[3]", x => this.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Velocity, new IntDoubleArgs() { I = (int)ID, D = x }));
            MotorOnX = new MonitorItem<ON_OFF>(ControllerName, StatusMon, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)ID, I2 = (int)x }));
            XCurrent = new MonitorItem<double>(ControllerName, StatusMon, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(this, CommonEvents.Current, new IntDoubleArgs() { I = (int)ID, D = x }));
            HomingStatX = new MonitorItem<HomingStatType>(ControllerName, StatusMon, "HomingStat", x => (HomingStatType)x, x => new TaskEvent<IntArgs>(this, CommonEvents.HomingStatX, new IntArgs() { I = (int)x }));
            MotionStatusX = new MonitorItem<MotionStatType>(ControllerName, StatusMon, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotionStatus, new Int2String2Args(x) { I = (int)ID, I2 = (int)x }));
            MotionReasonX = new MonitorItem<MotionReasonType>(ControllerName, StatusMon, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.MotionReason, new Int2String2Args(x) { I = (int)ID, I2 = (int)x }));
            ConFlt = new MonitorItem<ConFlt>(ControllerName, StatusMon, PortIDStr, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)ID, I2 = (int)x }));
            HWProtectBits = new MonitorItem<HWProtectBits>(ControllerName, StatusMon, PortIDStr, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)ID, I2 = (int)x }));
            StatReg = new MonitorItem<StatReg>(ControllerName, StatusMon, PortIDStr, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)ID, I2 = (int)x }));
            CiStatus_1 = new MonitorItem<CiStatus_1>(ControllerName, StatusMon, PortIDStr, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)ID, I2 = (int)x }));

            List<MonitorBase> list = new List<MonitorBase>()
            {
                PositionX,
                VelX,
                MotorOnX,
                XCurrent,
                HomingStatX,
                MotionStatusX,
                MotionReasonX,
                ConFlt,
                HWProtectBits,
                StatReg,
                CiStatus_1
            };

            var ErrorCheckItem = new MonitorMethod(ControllerName, StatusMon, "ErrorCheck", ErrorCheck);
            TaskEventBase Task = new TaskEvent<MonitorArgs>(this, CommonEvents.MonitorMethod, new MonitorArgs(ErrorCheckItem),
                                 new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(SetupCompleteHandler)));
                                                                    // Add routine to tell us when we are done
            foreach (var item in list)
            {
                Task = new TaskEvent<MonitorArgs>(this, CommonEvents.MonitorItem, new MonitorArgs(item), Task);
            }

            CommonEvents.Processor.AddTask(Task);

            CommonEvents.SoftInit.RegisterEventGate(this, SoftInitGateHandler);
        }

        private void ErrorCheck()
        {
            bool FoundError = false;
            if (Errors != AxisErrorCodes.NO_ERROR)
            {
                string errorReport = null;

                if (ConFlt.Value != Essentium3D.Agito.Domain.ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFlt.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                if (errorReport != null)
                {
                    errorReport = $"Axis {ID} Error Report:\n{errorReport}";
                    ModelNames ThisModelName;
                    switch (ID)
                    {
                        case AxisId.X0:
                            ThisModelName = ModelNames.AxisX;
                            break;
                        case AxisId.Y0:
                            ThisModelName = ModelNames.AxisY;
                            break;
                        case AxisId.Z1:
                            ThisModelName = ModelNames.AxisZ;
                            break;
                        default:
                            Logger.WriteError($"Unrecognized model ID: {ID}");
                            return;
                    }
                    var args = new HseEventArgs((error & AxisErrorCodes.CRITICAL_ERROR) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical,
                                                (uint)ErrorCodes.AxisError, ThisModelName, errorReport);
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, args));
                }
            }
        }

        private bool SoftInitGateRequested = false;
        private void SoftInitGateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            SoftInitGateRequested = true;
            if (SetupComplete)
                CommonEvents.SoftInit.ReleaseEvent(this);
        }

        private bool SetupComplete = false;
        private void SetupCompleteHandler(object obj)
        {
            SetupComplete = true;
            if (SoftInitGateRequested)
                CommonEvents.SoftInit.ReleaseEvent(this);
        }

        public string Describe(string Preface = "")					// Describes this model for use in a log file
        {
            return $"{Preface}Axis: {ID}";
        }

    }
}

using Common.Events;
using Common.GatedEvents;
using CommonNet6.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models.Agito;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models.Monitors
{
    public class AgitoToolheadAlarms : IHSEToolAlarms
    {
        public int ID => _toolHead.ID;
        public ModelNames ModelName { get { return ModelNameFromToolhead(ID); } }

        protected AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR;
        protected AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;
        public AxisErrorCodes X_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltX.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegX.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_X.Value);
        public AxisErrorCodes Y_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltY.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegY.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Y.Value);
        public AxisErrorCodes Z_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z.Value);
        public AxisErrorCodes E_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltE.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
        public AxisErrorCodes H_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltH.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H.Value); //
        public List<AxisErrorCodes> AxisList => GetAxisList();
        public bool EnableZMonitor { get; }

        // Flags
        public bool isAxisCriticalError => AxisList.Any(a => (a & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR);
        public bool isAxisNonCriticalError => AxisList.Any(a => (a & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR);

        public IStatusItem<bool> HozzleSafety { get; private set; }

        internal AgitoStatusItem<ConFlt> ConFltX { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltY { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltZ { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltE { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltH { get; private set; }


        public AgitoStatusItem<HWProtectBits> HWProtectBitsX { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsY { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsZ { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsE { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsH { get; private set; }


        public IStatusItem<StatReg> StatRegX { get; private set; }
        public IStatusItem<StatReg> StatRegY { get; private set; }
        public IStatusItem<StatReg> StatRegZ { get; private set; }
        public IStatusItem<StatReg> StatRegE { get; private set; }
        public IStatusItem<StatReg> StatRegH { get; private set; }



        public IStatusItem<CiStatus_1> CiStatus_1_X { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_Y { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_Z { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_E { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_H { get; private set; }

        public IStatusItem<int> JammingCounter { get; private set; }

        public bool _jamCounterActivated = false;

        public bool IsJammed { get => _jamCounterActivated || E_Errors.HasFlag(AxisErrorCodes.POSITION_ERROR); }

        private readonly HseToolheadBase _toolHead;

        public AgitoToolheadAlarms(HseToolheadBase toolhead, bool enableZMonitor = true)
        {
            _toolHead = toolhead;
            EnableZMonitor = enableZMonitor;

            _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR | AxisErrorCodes.MOTOR_OVERCURRENT | AxisErrorCodes.OVER_CURRENT | AxisErrorCodes.PHASE_OVER_CURRENT | AxisErrorCodes.VELOCITY_ERROR;
            InitializeItems();
        }

        private void InitializeItems()
        {
            ConFltX = new AgitoStatusItem<ConFlt>(_toolHead.X as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            ConFltY = new AgitoStatusItem<ConFlt>(_toolHead.Y as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            ConFltZ = new AgitoStatusItem<ConFlt>(_toolHead.Z as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            ConFltE = new AgitoStatusItem<ConFlt>(_toolHead.Extruder as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));
            ConFltH = new AgitoStatusItem<ConFlt>(_toolHead.Heater as Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.H0, I2 = (int)x }));

            HWProtectBitsX = new AgitoStatusItem<HWProtectBits>(_toolHead.X as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
            HWProtectBitsY = new AgitoStatusItem<HWProtectBits>(_toolHead.Y as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x }));
            HWProtectBitsZ = new AgitoStatusItem<HWProtectBits>(_toolHead.Z as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x }));
            HWProtectBitsE = new AgitoStatusItem<HWProtectBits>(_toolHead.Extruder as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x }));
            HWProtectBitsH = new AgitoStatusItem<HWProtectBits>(_toolHead.Heater as Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.H0, I2 = (int)x }));

            AgitoDigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as AgitoDigitalInput;

            HozzleSafety = new AgitoStatusItem<bool>(hozzleSafety.IOSource, "DInPort", x => (x & 1 << hozzleSafety.InputNum - 1) != 0, x => new TaskEvent<IntBoolArgs>(_toolHead, CommonEvents.ToolHeadRelayOn, new IntBoolArgs() { I = 0, B = x }));

            StatRegX = new AgitoStatusItem<StatReg>(_toolHead.X as AgitoMainAxis, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
            StatRegY = new AgitoStatusItem<StatReg>(_toolHead.Y as AgitoMainAxis, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x }));
            StatRegZ = new AgitoStatusItem<StatReg>(_toolHead.Z as AgitoMainAxis, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x }));
            StatRegE = new AgitoStatusItem<StatReg>(_toolHead.Extruder as AgitoExtruder, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x }));
            StatRegH = new AgitoStatusItem<StatReg>(_toolHead.Heater as AgitoHeater, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.H0, I2 = (int)x }));

            CiStatus_1_X = new AgitoStatusItem<CiStatus_1>(_toolHead.X as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
            CiStatus_1_Y = new AgitoStatusItem<CiStatus_1>(_toolHead.Y as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x }));
            CiStatus_1_Z = new AgitoStatusItem<CiStatus_1>(_toolHead.Z as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x }));
            CiStatus_1_E = new AgitoStatusItem<CiStatus_1>(_toolHead.Extruder as AgitoExtruder, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x }));
            CiStatus_1_H = new AgitoStatusItem<CiStatus_1>(_toolHead.Heater as AgitoHeater, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.H0, I2 = (int)x }));

            JammingCounter = new AgitoStatusItem<int>(_toolHead.Extruder as AgitoExtruder, (_toolHead.Extruder as AgitoExtruder).JamDetectionCounter.Mnemonic, x => x, x => new TaskEvent<IntArgs>(_toolHead, CommonEvents.JammingCounter, new IntArgs() { I = x }));
        }

        public List<IStatusItem> CreateStatusList()
        {


            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                ConFltX,
                ConFltY,
                ConFltE,
                ConFltH,
                HozzleSafety,
                HWProtectBitsX,
                HWProtectBitsY,
                HWProtectBitsE,
                HWProtectBitsH,
                StatRegX,
                StatRegY,
                StatRegE,
                StatRegH,
                CiStatus_1_X,
                CiStatus_1_Y,
                CiStatus_1_E,
                CiStatus_1_H,
                JammingCounter
            };
            if (EnableZMonitor)
            {
                statusItems.Add(ConFltZ);
                statusItems.Add(HWProtectBitsZ);
                statusItems.Add(StatRegZ);
                statusItems.Add(CiStatus_1_Z);
            }

            return statusItems;
        }

        protected List<AxisErrorCodes> GetAxisList()
        {
            List<AxisErrorCodes> axisList = new List<AxisErrorCodes>() { X_Errors, Y_Errors, E_Errors, H_Errors };
            if (EnableZMonitor)
                axisList.Add(Z_Errors);
            return axisList;
        }

        public ModelNames ModelNameFromToolhead(int toolhead)
        {
            switch (toolhead)
            {
                case 0:
                    return ModelNames.ToolHead0;
                case 1:
                    return ModelNames.ToolHead1;
                default:
                    throw new NotImplementedException("Toolhead number does not exist");
            }
        }

        public string ReportVendorError()
        {
            string errorReport = $"ToolHead {_toolHead.ID} Error Report:\n";
            bool noError = true;
            if (X_Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport += "X: ";
                if (ConFltX.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltX.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegX.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_X.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (Y_Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Y: ";
                if (ConFltY.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltY.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegY.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Y.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (EnableZMonitor && Z_Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Z: ";
                if (ConFltZ.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (E_Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Extruder 0/1: ";
                if (ConFltE.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltE.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (H_Errors != AxisErrorCodes.NO_ERROR)
            {
                var error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H.Value);

                errorReport += $"Heater H{_toolHead.ID}: ";

                if (ConFltH.Value != ConFlt.NO_FAULT)
                {
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltH.Value) + "\n";
                }
                if (error != AxisErrorCodes.NO_ERROR)
                {
                    errorReport += $"{error} \n";
                }

                noError = false;
            }

            if (noError)
            {
                errorReport += "No Error";
            }

            return errorReport;
        }
    }
}

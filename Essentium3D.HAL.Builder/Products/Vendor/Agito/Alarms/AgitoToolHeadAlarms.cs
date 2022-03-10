using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoToolHeadAlarms : IToolHeadAlarms
    {
        public HSE_ToolHeadID ID => _toolHead.ID;
        public HSE_AxisErrorCodes X_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltX.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegX.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_X.Value);
        public HSE_AxisErrorCodes Y_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltY.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegY.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Y.Value);
        public HSE_AxisErrorCodes Z_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z.Value);
        public HSE_AxisErrorCodes E_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltE.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
        public HSE_AxisErrorCodes H_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltH.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H.Value);
        public List<HSE_AxisErrorCodes> AxisList => GetAxisList();
        public bool EnableZMonitor { get; }

        // Flags
        public bool isAxisError => AxisList.Any(a => a != HSE_AxisErrorCodes.NO_ERROR);

        public bool isAxisCriticalError => AxisList.Any(a => (a & HSE_AxisErrorCodes.CRITICAL_ERROR) != HSE_AxisErrorCodes.NO_ERROR );
        public bool isAxisNonCriticalError => AxisList.Any(a => (a & HSE_AxisErrorCodes.NON_CRITICAL_ERROR) != HSE_AxisErrorCodes.NO_ERROR);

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

        internal bool _jamCounterActivated = false;

        public bool isJammed { get => _jamCounterActivated || E_Errors.HasFlag(HSE_AxisErrorCodes.POSITION_ERROR); }

        private readonly AgitoToolhead _toolHead;

        public AgitoToolHeadAlarms(AgitoToolhead toolhead, bool enableZMonitor = true)
        {
            _toolHead = toolhead;
            EnableZMonitor = enableZMonitor;
            InitializeItems();


        }

        internal void InitializeItems()
        {
            ConFltX = new AgitoStatusItem<ConFlt>(_toolHead.X as Axis, "ConFlt", x => (ConFlt)x);
            ConFltY = new AgitoStatusItem<ConFlt>(_toolHead.Y as Axis, "ConFlt", x => (ConFlt)x);
            ConFltZ = new AgitoStatusItem<ConFlt>(_toolHead.Z as Axis, "ConFlt", x => (ConFlt)x);
            ConFltE = new AgitoStatusItem<ConFlt>(_toolHead.Extruder as Axis, "ConFlt", x => (ConFlt)x);
            ConFltH = new AgitoStatusItem<ConFlt>(_toolHead.Heater as Axis, "ConFlt", x => (ConFlt)x);


            HWProtectBitsX = new AgitoStatusItem<HWProtectBits>(_toolHead.X as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsY = new AgitoStatusItem<HWProtectBits>(_toolHead.Y as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsZ = new AgitoStatusItem<HWProtectBits>(_toolHead.Z as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsE = new AgitoStatusItem<HWProtectBits>(_toolHead.Extruder as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsH = new AgitoStatusItem<HWProtectBits>(_toolHead.Heater as Axis, "HWProtectBits", x => (HWProtectBits)x);

            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            HozzleSafety = new AgitoStatusItem<bool>(hozzleSafety.Axis, "DInPort", x => (x & (1 << hozzleSafety.InputNum - 1)) != 0);

            StatRegX = new AgitoStatusItem<StatReg>(_toolHead._x, "StatReg", x => (StatReg)x);
            StatRegY = new AgitoStatusItem<StatReg>(_toolHead._y, "StatReg", x => (StatReg)x);
            StatRegZ = new AgitoStatusItem<StatReg>(_toolHead._z, "StatReg", x => (StatReg)x);
            StatRegE = new AgitoStatusItem<StatReg>(_toolHead._extruder, "StatReg", x => (StatReg)x);
            StatRegH = new AgitoStatusItem<StatReg>(_toolHead._heater, "StatReg", x => (StatReg)x);

            CiStatus_1_X = new AgitoStatusItem<CiStatus_1>(_toolHead._x, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_Y = new AgitoStatusItem<CiStatus_1>(_toolHead._y, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_Z = new AgitoStatusItem<CiStatus_1>(_toolHead._z, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_E = new AgitoStatusItem<CiStatus_1>(_toolHead._extruder, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_H = new AgitoStatusItem<CiStatus_1>(_toolHead._heater, "CIStatus[1]", x => (CiStatus_1)x);

            JammingCounter = new AgitoStatusItem<int>(_toolHead._extruder, _toolHead._extruder.JamDetectionCounter.Mnemonic, x => (int)x);
        }

        public List<IStatusItemBase> CreateStatusList()
        {


            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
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

        private List<HSE_AxisErrorCodes> GetAxisList()
        {
            List<HSE_AxisErrorCodes> axisList = new List<HSE_AxisErrorCodes>() { X_Errors, Y_Errors, E_Errors, H_Errors };
            if (EnableZMonitor)
                axisList.Add(Z_Errors);
            return axisList;
        }

        public string ReportVendorError()
        {
            string errorReport = $"ToolHead {_toolHead.ID} Error Report:\n";
            bool noError = true;
            if (X_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "X: ";
                if (ConFltX.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltX.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegX.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_X.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (Y_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Y: ";
                if (ConFltY.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltY.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegY.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Y.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (EnableZMonitor && Z_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "Z: ";
                if (ConFltZ.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (E_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "E: ";
                if (ConFltE.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltE.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (H_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "H: ";
                if (ConFltH.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltH.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (noError)
                errorReport += "No Error";
            return errorReport;
        }
    }
}

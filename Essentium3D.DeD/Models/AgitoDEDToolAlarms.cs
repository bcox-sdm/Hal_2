using CommonApp;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models
{
    public class AgitoDEDToolAlarms : IToolAlarm
    {
        AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR;
        AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;
        public ToolHeadId ID => _toolHead.ID;
        public ModelNames ModelName { get { return ModelNameFromToolhead(ID); } }

        public AxisErrorCodes X_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltX.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegX.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_X.Value);
        public AxisErrorCodes Y_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltY.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegY.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Y.Value);
        public AxisErrorCodes Z_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z.Value);
        public AxisErrorCodes E_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltE.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
        public List<AxisErrorCodes> AxisList => GetAxisList();

        // Flags
        public bool isAxisError => AxisList.Any(a => a != AxisErrorCodes.NO_ERROR);

        public bool isAxisCriticalError => AxisList.Any(a => (a & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR);
        public bool isAxisNonCriticalError => AxisList.Any(a => (a & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR);

        public IStatusItem<bool> HozzleSafety { get; private set; }

        internal AgitoStatusItem<ConFlt> ConFltX { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltY { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltZ { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltE { get; private set; }


        public AgitoStatusItem<HWProtectBits> HWProtectBitsX { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsY { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsZ { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsE { get; private set; }


        public IStatusItem<StatReg> StatRegX { get; private set; }
        public IStatusItem<StatReg> StatRegY { get; private set; }
        public IStatusItem<StatReg> StatRegZ { get; private set; }
        public IStatusItem<StatReg> StatRegE { get; private set; }



        public IStatusItem<CiStatus_1> CiStatus_1_X { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_Y { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_Z { get; private set; }
        public IStatusItem<CiStatus_1> CiStatus_1_E { get; private set; }


        private readonly AgitoToolheadBase _toolHead;

        public AgitoDEDToolAlarms(AgitoToolheadBase toolhead)
        {
            _toolHead = toolhead;
            _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR; 
            InitializeItems();


        }

        internal void InitializeItems()
        {
            ConFltX = new AgitoStatusItem<ConFlt>(_toolHead.X as Axis, "ConFlt", x => (ConFlt)x);
            ConFltY = new AgitoStatusItem<ConFlt>(_toolHead.Y as Axis, "ConFlt", x => (ConFlt)x);
            ConFltZ = new AgitoStatusItem<ConFlt>(_toolHead.Z as Axis, "ConFlt", x => (ConFlt)x);
            ConFltE = new AgitoStatusItem<ConFlt>(_toolHead.Extruder as Axis, "ConFlt", x => (ConFlt)x);

            HWProtectBitsX = new AgitoStatusItem<HWProtectBits>(_toolHead.X as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsY = new AgitoStatusItem<HWProtectBits>(_toolHead.Y as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsZ = new AgitoStatusItem<HWProtectBits>(_toolHead.Z as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsE = new AgitoStatusItem<HWProtectBits>(_toolHead.Extruder as Axis, "HWProtectBits", x => (HWProtectBits)x);

            StatRegX = new AgitoStatusItem<StatReg>(_toolHead.X as AgitoMainAxis, "StatReg", x => (StatReg)x);
            StatRegY = new AgitoStatusItem<StatReg>(_toolHead.Y as AgitoMainAxis, "StatReg", x => (StatReg)x);
            StatRegZ = new AgitoStatusItem<StatReg>(_toolHead.Z as AgitoMainAxis, "StatReg", x => (StatReg)x);
            StatRegE = new AgitoStatusItem<StatReg>(_toolHead.Extruder as AgitoExtruder, "StatReg", x => (StatReg)x);

            CiStatus_1_X = new AgitoStatusItem<CiStatus_1>(_toolHead.X as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_Y = new AgitoStatusItem<CiStatus_1>(_toolHead.Y as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_Z = new AgitoStatusItem<CiStatus_1>(_toolHead.Z as AgitoMainAxis, "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_E = new AgitoStatusItem<CiStatus_1>(_toolHead.Extruder as AgitoExtruder, "CIStatus[1]", x => (CiStatus_1)x);

        }

        public List<IStatusItem> CreateStatusList()
        {


            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                ConFltX,
                ConFltY,
                ConFltE,
                HWProtectBitsX,
                HWProtectBitsY,
                HWProtectBitsE,
                StatRegX,
                StatRegY,
                StatRegE,
                CiStatus_1_X,
                CiStatus_1_Y,
                CiStatus_1_E,
                ConFltZ,
                HWProtectBitsZ,
                StatRegZ,
                CiStatus_1_Z,

             };

            return statusItems;
        }

        private List<AxisErrorCodes> GetAxisList()
        {
            List<AxisErrorCodes> axisList = new List<AxisErrorCodes>() { X_Errors, Y_Errors, Z_Errors, E_Errors };
            return axisList;
        }

        public ModelNames ModelNameFromToolhead(ToolHeadId toolhead)
        {
            switch (toolhead)
            {
                case ToolHeadId.T0:
                    return ModelNames.ToolHead0;
                case ToolHeadId.T1:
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

            if (Z_Errors != AxisErrorCodes.NO_ERROR)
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
                errorReport += "E: ";
                if (ConFltE.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltE.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegE.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_E.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (noError)
                errorReport += "No Error";
            return errorReport;
        }
    }
}

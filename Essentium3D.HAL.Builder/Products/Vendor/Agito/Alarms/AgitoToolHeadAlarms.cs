using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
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
        public HSE_AxisErrorCodes X_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltX.Value);
        public HSE_AxisErrorCodes Y_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltY.Value);
        public HSE_AxisErrorCodes Z_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ.Value);
        public HSE_AxisErrorCodes E_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltE.Value);
        public HSE_AxisErrorCodes H_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltH.Value);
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
                HWProtectBitsZ,
                HWProtectBitsE,
                HWProtectBitsH,
            };
            if (EnableZMonitor)
                statusItems.Add(ConFltZ);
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
            if (ConFltX.Value != ConFlt.NO_FAULT)
            {
                errorReport += "X: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltX.Value) + "\n";
                noError = false;
            }

            if (ConFltY.Value != ConFlt.NO_FAULT)
            {
                errorReport += "Y: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltY.Value) + "\n";
                noError = false;
            }

            if (EnableZMonitor && ConFltZ.Value != ConFlt.NO_FAULT)
            {
                errorReport += "Z: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ.Value) + "\n";
                noError = false;
            }

            if (ConFltE.Value != ConFlt.NO_FAULT)
            {
                errorReport += "E: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltE.Value) + "\n";
                noError = false;
            }

            if (ConFltH.Value != ConFlt.NO_FAULT)
            {
                errorReport += "H: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltH.Value) + "\n";
                noError = false;
            }

            if (noError)
                errorReport += "No Error";
            return errorReport;
        }
    }
}

using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse280.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse280.Models
{
    public class AgitoSyncAxesAlarms280 : ISyncAxesAlarmsHse280
    {


        public IStatusItemHse<bool> IsSynchronized { get; private set; }
        public HSE_AxisErrorCodes Z2_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ2.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ2.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z2.Value);
        public HSE_AxisErrorCodes Z3_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ3.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ3.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z3.Value);

        internal AgitoStatusItem<ConFlt> ConFltZ2 { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltZ3 { get; private set; }
        public IStatusItemHse<StatReg> StatRegZ2 { get; private set; }
        public IStatusItemHse<StatReg> StatRegZ3 { get; private set; }
        public IStatusItemHse<CiStatus_1> CiStatus_1_Z2 { get; private set; }
        public IStatusItemHse<CiStatus_1> CiStatus_1_Z3 { get; private set; }


        public List<HSE_AxisErrorCodes> AxisList => GetAxisList();

        // Flags
        public bool isAxisError => AxisList.Any(a => a != HSE_AxisErrorCodes.NO_ERROR);
        public bool isAxisCriticalError => AxisList.Any(a => (a & HSE_AxisErrorCodes.CRITICAL_ERROR) != HSE_AxisErrorCodes.NO_ERROR);
        public bool isAxisNonCriticalError => AxisList.Any(a => (a & HSE_AxisErrorCodes.NON_CRITICAL_ERROR) != HSE_AxisErrorCodes.NO_ERROR);


        public AgitoStatusItem<HWProtectBits> HWProtectBitsZ2 { get; private set; }
        public AgitoStatusItem<HWProtectBits> HWProtectBitsZ3 { get; private set; }

        private readonly List<Axis> _syncAxes;
        private readonly Messenger _messenger;


        public AgitoSyncAxesAlarms280(List<Axis> syncAxes)
        {
            _syncAxes = syncAxes;
            _messenger = _syncAxes[0].Messenger;
            InitializeItems();
        }

        internal void InitializeItems()
        {
            ConFltZ2 = new AgitoStatusItem<ConFlt>(_syncAxes[0], "ConFlt", x => (ConFlt)x);
            ConFltZ3 = new AgitoStatusItem<ConFlt>(_syncAxes[1], "ConFlt", x => (ConFlt)x);

            IsSynchronized = new AgitoStatusItem<bool>(_messenger, Controller103_Registers280_DEPRICATED.AXES_SYNCHRONIZE_Z, x => x == 1);

            HWProtectBitsZ2 = new AgitoStatusItem<HWProtectBits>(_syncAxes[0] as Axis, "HWProtectBits", x => (HWProtectBits)x);
            HWProtectBitsZ3 = new AgitoStatusItem<HWProtectBits>(_syncAxes[1] as Axis, "HWProtectBits", x => (HWProtectBits)x);

            StatRegZ2 = new AgitoStatusItem<StatReg>(_syncAxes[0], "StatReg", x => (StatReg)x);
            StatRegZ3 = new AgitoStatusItem<StatReg>(_syncAxes[1], "StatReg", x => (StatReg)x);
            CiStatus_1_Z2 = new AgitoStatusItem<CiStatus_1>(_syncAxes[0], "CIStatus[1]", x => (CiStatus_1)x);
            CiStatus_1_Z3 = new AgitoStatusItem<CiStatus_1>(_syncAxes[1], "CIStatus[1]", x => (CiStatus_1)x);

        }

        public List<IStatusItemBaseHse> CreateStatusList()
        {
            List<IStatusItemBaseHse> statusItems = new List<IStatusItemBaseHse>
            {
                ConFltZ2,
                ConFltZ3,
                IsSynchronized,
                HWProtectBitsZ2,
                HWProtectBitsZ3,
                StatRegZ2,
                StatRegZ3,
                CiStatus_1_Z2,
                CiStatus_1_Z3,
            };

            return statusItems;
        }



        private List<HSE_AxisErrorCodes> GetAxisList()
        {
            List<HSE_AxisErrorCodes> axisList = new List<HSE_AxisErrorCodes>() { Z2_Errors, Z3_Errors };
            return axisList;
        }

        public string ReportVendorError()
        {
            string errorReport = "Sync Axes Error Report:\n";
            bool noError = true;

            if (Z2_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "E: ";
                if (ConFltZ2.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ2.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ2.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z2.Value);
                if (error != HSE_AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
                noError = false;
            }

            if (Z3_Errors != HSE_AxisErrorCodes.NO_ERROR)
            {
                errorReport += "H: ";
                if (ConFltZ3.Value != ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ3.Value) + "\n";
                HSE_AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegZ3.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_Z3.Value);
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

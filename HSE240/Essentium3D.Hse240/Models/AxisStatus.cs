using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class AxisStatus : IDescribe
    {
        private AgitoMainAxis Axis;

        protected AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR;
        protected AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;

        protected AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFlt.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        // Flags
        public bool isAxisCriticalError => (Errors & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR;
        public bool isAxisNonCriticalError => (Errors & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR;

        internal AgitoStatusItem<ConFlt> ConFlt { get; private set; }

        internal AgitoStatusItem<HWProtectBits> HWProtectBits { get; private set; }

        internal AgitoStatusItem<StatReg> StatReg { get; private set; }

        internal AgitoStatusItem<CiStatus_1> CiStatus_1 { get; private set; }

        public AxisStatus(AgitoMainAxis axis)
        {
            Axis = axis;

            _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR | AxisErrorCodes.MOTOR_OVERCURRENT | AxisErrorCodes.OVER_CURRENT | AxisErrorCodes.PHASE_OVER_CURRENT | AxisErrorCodes.VELOCITY_ERROR;
            InitializeItems();
        }

        private void InitializeItems()
        {
            ConFlt = new AgitoStatusItem<ConFlt>(Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent(this, AppEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));

            HWProtectBits = new AgitoStatusItem<HWProtectBits>(Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent(this, AppEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));

            StatReg = new AgitoStatusItem<StatReg>(Axis, "StatReg", x => (StatReg)x, x => new TaskEvent(this, AppEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));

            CiStatus_1 = new AgitoStatusItem<CiStatus_1>(Axis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent(this, AppEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
        }

        public List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                ConFlt,
                HWProtectBits,
                StatReg,
                CiStatus_1
            };

            return statusItems;
        }

        public string ReportVendorError()
        {
            string errorReport = "";
            if (Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport = $"{Axis.ID}: ";
                if (ConFlt.Value != Agito.Domain.ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFlt.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
            }
            return errorReport;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return $"Axis {Axis.ID}"; }

        #endregion

    }
}
}

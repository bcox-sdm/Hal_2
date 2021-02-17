using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoSyncAxesAlarms : ISyncAxesAlarms
    {


        public IStatusItem<bool> IsSynchronized { get; private set; }
        public HSE_AxisErrorCodes Z2_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ2.Value);
        public HSE_AxisErrorCodes Z3_Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFltZ3.Value);

        internal AgitoStatusItem<ConFlt> ConFltZ2 { get; private set; }
        internal AgitoStatusItem<ConFlt> ConFltZ3 { get; private set; }

        private readonly List<Axis> _syncAxes;
        private readonly Messenger _messenger;


        public AgitoSyncAxesAlarms(List<Axis> syncAxes)
        {
            _syncAxes = syncAxes;
            _messenger = _syncAxes[0].Messenger;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            ConFltZ2 = new AgitoStatusItem<ConFlt>(_syncAxes[0], "ConFlt", x => (ConFlt)x);
            ConFltZ3 = new AgitoStatusItem<ConFlt>(_syncAxes[1], "ConFlt", x => (ConFlt)x);
            IsSynchronized = new AgitoStatusItem<bool>(_messenger, Controller102_Registers.AXES_SYNCHRONIZE_Z, x => (x == 1));

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                ConFltZ2,
                ConFltZ3,
                IsSynchronized
            };

            return statusItems;
        }


        public string ReportVendorError()
        {
            string errorReport = "Sync Axes Error Report:\n";
            bool noError = true;

            if (ConFltZ2.Value != ConFlt.NO_FAULT)
            {
                errorReport += "Z2: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ2.Value) + "\n";
                noError = false;
            }

            if (ConFltZ3.Value != ConFlt.NO_FAULT)
            {
                errorReport += "Z3: " + AgitoErrorMapper.GetAgitoErrorDescription((int)ConFltZ3.Value) + "\n";
                noError = false;
            }
            if (noError)
                errorReport += "No Error";
            return errorReport;
        }

    }
}

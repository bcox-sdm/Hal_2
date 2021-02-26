using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoPeripheralsAlarms : IPeripheralsAlarms
    {

        public IStatusItem<bool> PressureSensor { get; private set; }

        public IStatusItem<bool> VacuumBed { get; private set; }

        private readonly IProduct _product;

        public AgitoPeripheralsAlarms( IProduct product)
        {
            _product = product;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            DigitalInput pressureSensor = _product.PressureAlarm as DigitalInput;
            PressureSensor = new AgitoStatusItem<bool>(pressureSensor.Axis, "DInPort", x => (x & (1 << pressureSensor.InputNum - 1)) != 0);

            DigitalOutput vacuumBed = _product.VacuumBed as DigitalOutput;
            VacuumBed = new AgitoStatusItem<bool>(vacuumBed.Axis, "DOutPort", x => (x & (1 << vacuumBed.OutputNum - 1)) != 0);


            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                PressureSensor,
                VacuumBed
            };
            return statusItems;
        }

        public string ReportVendorError()
        {
            string errorReport = "Peripheral Error Report:\n";
            // Insert future vendor error messages for peripherals
            bool noError = true;
            if (noError)
                errorReport += "No Error";
            return errorReport;
        }
    }
}

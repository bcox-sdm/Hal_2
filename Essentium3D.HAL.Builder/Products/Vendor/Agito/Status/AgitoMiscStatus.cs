using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Data;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoMiscStatus : IMiscStatus
    {
        public IStatusItem<bool> CalibrationSensor { get; private set; }    
        public IStatusItem<bool> BuildVolumeLights1 { get; private set; }   
        public IStatusItem<bool> BuildVolumeLights2 { get; private set; }   
        public IStatusItem<bool> MCodeBedRequest { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<int> MCodeBedSetPoint { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<bool> MCodeIR1Request { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<int> MCodeIR1SetPoint { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<bool> MCodeIR2Request { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<int> MCodeIR2SetPoint { get; private set; }      // Alexi -- Move to own interface
        public IStatusItem<bool> MCodeFFRequest { get; private set; }       // Alexi -- Move to own interface
        public IStatusItem<int> MCodeFFSetPoint { get; private set; }       // Alexi -- Move to own interface
        public IStatusItem<int> MCodeFFPotSetPoint { get; private set; }    // Alexi -- Move to own interface

        public IStatusItem<LoggerState> LoggerState { get; private set; }

        private List<Messenger> _messengers;
        private readonly IProduct _product;

        public AgitoMiscStatus(List<Messenger> messengers)
        {
            _product = DataManager.Instance.Product;
            _messengers = messengers;
        }

        public List<IStatusItemBase> CreateStatusList()
        {
            DigitalInput calibrationSensor = _product.CalibrationSensor as DigitalInput;
            CalibrationSensor = new AgitoStatusItem<bool>(calibrationSensor.Axis, "DInPort", x => (x & (1 << calibrationSensor.InputNum - 1)) != 0);


            DigitalOutput buildVolumeLights1 = _product.BuildVolumeLights1 as DigitalOutput;
            BuildVolumeLights1 = new AgitoStatusItem<bool>(buildVolumeLights1.Axis, "DOutPort", x => (x & (1 << buildVolumeLights1.OutputNum - 1)) != 0);


            DigitalOutput buildVolumeLights2 = _product.BuildVolumeLights2 as DigitalOutput;
            BuildVolumeLights2 = new AgitoStatusItem<bool>(buildVolumeLights2.Axis, "DOutPort", x => (x & (1 << buildVolumeLights2.OutputNum - 1)) != 0);

            MCodeBedRequest = new AgitoStatusItem<bool>(_messengers[0], Controller101_Registers.MCODE_REQUEST_BED, x => x != 0);
            MCodeBedSetPoint = new AgitoStatusItem<int>(_messengers[0], Controller101_Registers.MCODE_SETPOINT_BED, x => x);
            MCodeIR1Request = new AgitoStatusItem<bool>(_messengers[0], Controller101_Registers.MCODE_REQUEST_IR1, x => x != 0);
            MCodeIR1SetPoint = new AgitoStatusItem<int>(_messengers[0], Controller101_Registers.MCODE_SETPOINT_IR1, x => x);
            MCodeIR2Request = new AgitoStatusItem<bool>(_messengers[0], Controller101_Registers.MCODE_REQUEST_IR2, x => x != 0);
            MCodeIR2SetPoint = new AgitoStatusItem<int>(_messengers[0], Controller101_Registers.MCODE_SETPOINT_IR2, x => x);
            MCodeFFRequest = new AgitoStatusItem<bool>(_messengers[0], Controller101_Registers.MCODE_REQUEST_FF, x => x != 0);
            MCodeFFSetPoint = new AgitoStatusItem<int>(_messengers[0], Controller101_Registers.MCODE_SETPOINT_FF, x => x);
            MCodeFFPotSetPoint = new AgitoStatusItem<int>(_messengers[0], Controller101_Registers.MCODE_SETPOINT_POT_FF, x => x);


            LoggerState = new AgitoStatusItem<LoggerState>(_messengers[0], "ALoggerStatus[3]", x => (LoggerState)x);

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                CalibrationSensor,
                BuildVolumeLights1,
                BuildVolumeLights2,
                MCodeBedRequest,
                MCodeBedSetPoint,
                MCodeIR1Request,
                MCodeIR1SetPoint,
                MCodeIR2Request,
                MCodeIR2SetPoint,
                MCodeFFRequest,
                MCodeFFSetPoint,
                LoggerState
            };

            return statusItems;
        }
    }
}
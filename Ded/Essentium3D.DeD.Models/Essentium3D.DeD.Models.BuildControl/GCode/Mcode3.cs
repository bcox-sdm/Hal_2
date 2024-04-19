using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Gcode;

namespace Essentium3D.DeD.Models
{
    public class Mcode3 : McodeBase
    {
        public Mcode3()
        {
            GatedEventBase.Subscribe(AppEvents.PowerCalSlope, PowerCalSlopeHandler);
            GatedEventBase.Subscribe(AppEvents.PowerCalYIntercept, PowerCalYInterceptHandler);
        }

        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var cs = conversionState as Essentium3D.DeD.Models.DedConversionState;

            List<CNCSegment> result = new List<CNCSegment>();

            //If mode is different from Direct Mode, ignore this Mcode
            if (cs.LaserMode != Enumerations.LaserMode.DIRECT_MODE || DryRunMode)
                return result;

            // Check for S parameters, default to 0 for safety
            int voltage = 0;
            if (node.Arguments.ContainsKey('S'))
            {
                voltage = (int) Math.Round(node.Arguments['S'].Value * 1000);
                                                                    // Convert to millivolts
            }

            double power = 0;
            if (node.Arguments.ContainsKey('W'))
            {
                power = node.Arguments['W'].Value;
                voltage = PowerToMilliVolts(power);
            }
            
            Register lp = new Register(Registers.Controller101.LASER_POWER);

            T9WriteToArray setLaserPower = new T9WriteToArray(lp.ArrayType, lp.Index, voltage, lp.PortId);
            result.Add(setLaserPower.GetSegment());
            var delay = CNCSegmentTypes.Get_T4_DelaySegment(1);
            result.Add(delay);

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }

        private int PowerToMilliVolts(double power)
        {
            var voltage = (power <= 0 ? 0 : (power - PowerCalYIntercept) / PowerCalSlope);
            if (voltage < 0) voltage = 0;
            if (voltage > MaxLaserVoltage) voltage = MaxLaserVoltage;

            return (int)(Math.Round(voltage * 1000));               // Convert to millivolts
        }

        private double PowerCalSlope = 1;                           // Default to linear with voltage
        private void PowerCalSlopeHandler(IDescribe Sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            PowerCalSlope = args.D;
        }

        private double PowerCalYIntercept = 0;
        private void PowerCalYInterceptHandler(IDescribe Sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            PowerCalYIntercept = args.D;
        }

        private int MaxLaserVoltage;
        private void MaxLaserVoltageHandler(IDescribe Sender, GatedEventBase thisEvent, IntArgs args)
        {
            MaxLaserVoltage = args.I;
        }
    }
}

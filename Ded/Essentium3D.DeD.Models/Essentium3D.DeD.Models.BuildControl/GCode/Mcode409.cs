using CommonApp;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Gcode;

namespace Essentium3D.DeD.Models
{
    /// <summary>
    /// Set Wire contact checking off
    /// </summary>
    public class Mcode409 : McodeBase
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var cs = conversionState as Essentium3D.DeD.Models.DedConversionState;

            List<CNCSegment> result = new List<CNCSegment>();

            //If mode is different from Direct Mode, ignore this Mcode
            if (DryRunMode)
                return result;

            Register lp = new Register(Registers.Controller101.CHECK_WIRE_CONTACT);

            T9WriteToArray CheckingOn = new T9WriteToArray(lp.ArrayType, lp.Index, 0, lp.PortId);
            result.Add(CheckingOn.GetSegment());
            var delay = CNCSegmentTypes.Get_T4_DelaySegment(1);
            result.Add(delay);

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

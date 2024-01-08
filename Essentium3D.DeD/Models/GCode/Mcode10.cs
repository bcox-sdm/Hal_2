using CommonApp;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Data;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    /// <summary>
    /// Open Argon Valve
    /// </summary>
    public class Mcode10 : McodeBase
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var toolHeads = conversionState.ToolHeads;
            var cs = conversionState as Essentium3D.DeD.Models.DedConversionState;

            //If mode is different from Direct Mode, ignore this Mcode
            if (cs.LaserMode == Enumerations.LaserMode.DISABLED)
                return new List<CNCSegment>();


            
            List<CNCSegment> result = new List<CNCSegment>();

            Register reg = new Register(Registers.Controller101.LASER_ARGON);

            T9WriteToArray argonOn = new T9WriteToArray(reg.ArrayType, reg.Index, 1, reg.PortId);
            result.Add(argonOn.GetSegment());

            var delay = CNCSegmentTypes.Get_T4_DelaySegment(1);
            result.Add(delay);

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

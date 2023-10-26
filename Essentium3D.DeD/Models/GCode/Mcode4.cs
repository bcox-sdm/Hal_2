using CommonApp;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Data;
using Essentium3D.DeD.Enumerations;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Extensions;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    public class Mcode4 : Mcode
    {
        public Registers Registers { get; } = new Registers();
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as Essentium3D.DeD.Models.ConversionState;

            //If mode is different from Direct Mode, ignore this Mcode
            //if (cs.LaserMode != Enumerations.LaserMode.DIRECT_MODE)
            //    return new List<CNCSegment>();

            // Check for S parameters, default to Disabled
            LaserMode laserMode = LaserMode.DISABLED;
            if (node.Arguments.ContainsKey('S'))
                laserMode = (LaserMode)node.Arguments['S'].Value;

            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {

                /*
                AgitoExtruder extruder = (AgitoExtruder)toolHead.Extruder;
                */
                PortId portId = cs.LaserSettings.Port.ParseEnum<PortId>();

                Register lmReg = new Register(Registers.Controller101.LASER_MODE);

                CNCSegment lmSegment = CNCSegmentTypes.Get_T9_WriteToUserArray(lmReg.ArrayType, lmReg.Index, (int)laserMode, lmReg.PortId);
                result.Add(lmSegment);
                var delay = CNCSegmentTypes.Get_T4_DelaySegment(1);
                result.Add(delay);
            }


            cs.LaserMode = laserMode;

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

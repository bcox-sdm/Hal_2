using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Data;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    /// <summary>
    /// Sets the scale and offset for Sync Mode
    /// </summary>
    public class Mcode2 : Mcode
    {
        public Registers RegistersDeD { get; } = new Registers();
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as Essentium3D.DeD.Models.ConversionState;

            //If mode is different from Sync Mode, ignore this Mcode
            if (cs.LaserMode != Enumerations.LaserMode.SYNC_MODE)
                return new List<CNCSegment>();

            // Check for S parameters, default to 0 for safety
            double scale = 0;
            int offset = 0;


            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {

                /*
                AgitoExtruder extruder = (AgitoExtruder)toolHead.Extruder;
                */

                if (node.Arguments.ContainsKey('S'))
                {
                    scale = node.Arguments['S'].Value;
                    Register reg = new Register(RegistersDeD.Controller101.LASER_SCALE);
                    T9WriteToArray command = new T9WriteToArray(reg.ArrayType, reg.Index, (int)(scale * DEDAuxiliaryConstants.LASER_SCALE_MULTIPLIER), reg.PortId);
                    result.Add(command.GetSegment());
                }
                if (node.Arguments.ContainsKey('O'))
                {
                    offset = (int)Math.Round(node.Arguments['O'].Value, 0);
                    Register reg = new Register(RegistersDeD.Controller101.LASER_OFFSET);
                    T9WriteToArray command = new T9WriteToArray(reg.ArrayType, reg.Index, offset, reg.PortId);
                    result.Add(command.GetSegment());
                }


            }

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

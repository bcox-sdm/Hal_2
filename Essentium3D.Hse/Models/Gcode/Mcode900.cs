using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Kfactor
    /// </summary>
    public class Mcode900 : Mcode
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            
            List<CNCSegment> result = new List<CNCSegment>();
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                AgitoExtruder extruder = (AgitoExtruder)toolHead.Extruder;
                Register kValue = extruder.CncKValue;

                T9WriteToArray setKFactor = new T9WriteToArray(kValue.ArrayType, kValue.Index, (int)(node.Machine.KValue * AuxiliaryConstants.K_VALUE_MULTIPLIER), kValue.PortId);
                result.Add(setKFactor.GetSegment());
            }

            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

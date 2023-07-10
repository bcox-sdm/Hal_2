using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Storage.Model.MaterialManagment;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models.GCode
{
    /// <summary>
    /// Sets Kfactor
    /// </summary>
    public class Mcode900 : Mcode
    {

        public Registers Registers240 { get; } = new Registers();

        override protected bool HeadSpecificMcode { get; set; } = false; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            // Validate minimum parameters
            if (!node.Arguments.ContainsKey('K'))
                return result;

            AgitoExtruder extruder = (AgitoExtruder)toolHeads[0].Extruder;
            var selectedToolhead = node.Arguments.ContainsKey('T') ? node.Arguments['T'] : node.Machine.ActiveTool;
            Register kValue;
            switch (selectedToolhead)
            {
                case 0:
                    kValue = new Register(Registers240.Controller101.EXTRUDER_KVALUE_E0);
                    break;

                case 1:
                    kValue = new Register(Registers240.Controller101.EXTRUDER_KVALUE_E0_1);
                    break;

                default:
                    return result;
            };

            T9WriteToArray setKFactor = new T9WriteToArray(kValue.ArrayType, kValue.Index, (int)(node.Arguments['K'] * AuxiliaryConstants.K_VALUE_MULTIPLIER), kValue.PortId);
            result.Add(setKFactor.GetSegment());
            
            
            // Do NOT call base._convert() here because there is no way to only call the setpoint without defining a request register too.
            // So we must fully override the _convert() method. 
            return result;
        }
    }
}

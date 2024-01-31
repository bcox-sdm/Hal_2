using CommonNet6.Settings;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Models.GCode
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public Registers Registers240 { get; } = new Registers();

        public GcodeSegmentStreamer(string gcodeFileName, List<IToolhead> toolheads, CncSettingsCommon cncParameters, Dictionary<string, ICode> codes, bool attachToPrint = false) 
                             : base(gcodeFileName, toolheads, cncParameters, attachToPrint)
        {
            _converter = new Hse240AgitoConverter(toolheads, cncParameters, codes);

            CreateInitialPrintSegments();

        }

        public override void CreateInitialPrintSegments()
        {
            base.CreateInitialPrintSegments();
            Register kValueT1 = new Register(Registers240.Controller101.EXTRUDER_KVALUE_E0_1);
            _segmentBuffer.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                           kValueT1.ArrayType,
                           kValueT1.Index,
                           0,
                           kValueT1.PortId));
            _segmentBuffer.Last().GcodeSource = "Initialize T1 K value = 0";
            _segmentToGcodeLine.Add(0);  // add tracking index for new added Kvalue
        }





    }
}

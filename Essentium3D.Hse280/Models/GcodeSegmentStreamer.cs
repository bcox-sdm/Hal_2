using CommonNet6.Settings;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse280.Models
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public GcodeSegmentStreamer(string gcodeFileName, List<IToolhead> toolheads, CncSettingsCommon cncParameters, Dictionary<string, ICode> codes, bool attachToPrint = false) 
                             : base(gcodeFileName, cncParameters, attachToPrint, toolheads)
        {
            _converter = new Hse280AgitoConverter(toolheads, cncParameters, codes);
            
            CreateInitialPrintSegments();
        }
    }
}

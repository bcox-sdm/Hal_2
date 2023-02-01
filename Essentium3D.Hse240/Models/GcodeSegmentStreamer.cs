using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Models
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public GcodeSegmentStreamer(string gcodeFileName, List<AgitoToolheadBase> toolheads, CncSettingsCommon cncParameters, IBedSettings bedParameters, Dictionary<string, ICode> codes, bool attachToPrint = false) : base(gcodeFileName, toolheads, cncParameters, bedParameters, codes, attachToPrint)
        {
            _converter = new AgitoConverter(toolheads, cncParameters, bedParameters, codes);
            
            CreateInitialPrintSegments();
        }
    }
}

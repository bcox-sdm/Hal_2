using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse280.Models
{
    public class GcodeSegmentStreamer_280 : GcodeSegmentStreamerBase
    {
        public GcodeSegmentStreamer_280(string gcodeFileName, List<AgitoToolheadBase> toolheads, CncSettingsCommon cncParameters, IBedSettingsHse bedParameters, Dictionary<string, ICodeHse> codes, bool attachToPrint = false) : base(gcodeFileName, toolheads, cncParameters, bedParameters, codes, attachToPrint)
        {
            _converter = new AgitoConverter_280(toolheads, cncParameters, bedParameters, codes);
        }
    }
}

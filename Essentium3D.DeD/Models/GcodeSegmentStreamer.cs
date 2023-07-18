using Essentium3D.Agito.Core.Segments;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.DeD.Models
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public GcodeSegmentStreamer(string gcodeFileName, List<AgitoToolheadBase> toolheads, CncSettingsCommon cncParameters, 
                                    IBedSettings bedParameters, LaserSettings laserSettings, Dictionary<string, ICode> codes, bool attachToPrint = false, AdjustZOffsetDelegate adjustZOffset = null) 
                                        : base(gcodeFileName, toolheads, cncParameters, bedParameters, codes, attachToPrint, adjustZOffset)
        {
            _converter = new AgitoConverter(toolheads, cncParameters, bedParameters, laserSettings, codes);

            CreateInitialPrintSegments();
        }
    }
}

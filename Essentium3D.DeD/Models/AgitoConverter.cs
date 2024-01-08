using CommonNet6.Settings;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models.Agito;
using 
    Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.DeD.Models
{
    public class AgitoConverter : AgitoConverterBase
    {
        public AgitoConverter(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, LaserSettings laserSettings, Dictionary<string, ICode> codes) : base(toolHeads, cncParameters, codes)
        {
            _conversionState = new ConversionState()
            {
                LaserSettings = laserSettings,
                LaserMode = Enumerations.LaserMode.DISABLED
            };
            _conversionState.InitializeParameters(cncParameters);
        }
    }
}

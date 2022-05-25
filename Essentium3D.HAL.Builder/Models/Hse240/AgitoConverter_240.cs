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
    public class AgitoConverter_240 : AgitoConverterBase
    {
        public AgitoConverter_240(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, IBedSettingsHse bedParameters, Dictionary<string, ICodeHse> codes) : base(toolHeads, cncParameters, bedParameters, codes)
        {
            _conversionState = new ConversionState240();
        }
    }
}

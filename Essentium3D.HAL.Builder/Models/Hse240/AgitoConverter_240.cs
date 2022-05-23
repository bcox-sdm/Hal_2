using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class AgitoConverter_240 : AgitoConverterBase
    {
        public AgitoConverter_240(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, IBedSettingsHse bedParameters, Dictionary<string, ICodeHse> codes) : base(toolHeads, cncParameters, bedParameters, codes)
        {
            _conversionState = new ConversionState240();
        }
    }
}

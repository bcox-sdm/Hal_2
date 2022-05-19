using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class AgitoConverter_280 : AgitoConverterBase
    {
        public AgitoConverter_280(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, IBedSettings bedParameters, Dictionary<string, ICode> codes) : base(toolHeads, cncParameters, bedParameters, codes)
        {
            _conversionState = new ConversionState280();
        }
    }
}

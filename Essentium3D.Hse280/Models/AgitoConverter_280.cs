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
    public class AgitoConverter_280 : AgitoConverterBase
    {
        public AgitoConverter_280(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, IBedSettingsHse bedParameters, Dictionary<string, ICodeHse> codes) : base(toolHeads, cncParameters, bedParameters, codes)
        {
            _conversionState = new ConversionState280();
        }
    }
}

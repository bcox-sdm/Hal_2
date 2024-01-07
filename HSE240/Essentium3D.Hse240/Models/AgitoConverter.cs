using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Models
{
    public class AgitoConverter : AgitoConverterBase
    {
        public AgitoConverter(List<AgitoToolheadBase> toolHeads, CncSettingsCommon cncParameters, IBedSettings bedParameters, Dictionary<string, ICode> codes) : base(toolHeads, cncParameters, bedParameters, codes)
        {
            _conversionState = new ConversionState();
            _conversionState.InitializeParameters(cncParameters, bedParameters);
        }
    }
}

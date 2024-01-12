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

namespace Essentium3D.Hse240.Models
{
    public class Hse240AgitoConverter : AgitoConverterBase
    {
        public Hse240AgitoConverter(List<IToolhead> toolHeads, CncSettingsCommon cncParameters, Dictionary<string, ICode> codes) : base(toolHeads, cncParameters, codes)
        {
            _conversionState = new Hse240ConversionState(cncParameters, toolHeads);
        }
    }
}

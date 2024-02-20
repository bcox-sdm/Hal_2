using CommonNet6.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Gcode;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public sealed class Hse240ConversionState : ConversionStateBase
    {
        public Hse240ConversionState(CncSettingsCommon cncParameters, List<IToolhead> toolHeads) : base(cncParameters, toolHeads)
        {
        }
    }
}

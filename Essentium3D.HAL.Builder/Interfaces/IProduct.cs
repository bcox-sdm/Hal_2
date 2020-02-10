using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        Axis GetAxis(string CNCName, int ToolHead);

        Register GetRegister(string name, int ToolHead);

        List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes);

        List<Controller> Controllers { get; set; }
    }
}

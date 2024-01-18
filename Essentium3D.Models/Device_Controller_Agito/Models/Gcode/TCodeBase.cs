using CommonNet6;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class TCodeBase : ICode
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, IConversionState conversionState)
        {
            return _convert(node, conversionState);
        }

    }
}

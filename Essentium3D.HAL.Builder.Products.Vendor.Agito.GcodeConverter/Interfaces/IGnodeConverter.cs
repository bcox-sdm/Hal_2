using Essentium3D.Agito.Core.Segments;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces
{
    public interface IGnodeConverter
    {
        List<CNCSegment> Parse();
    }
}

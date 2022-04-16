using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public interface IBedMapResults
    {
        List<double[]> BedMapResultsT0 { get; set; }
        List<double[]> BedMapResultsT1 { get; set; }
    }
}
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface IBedMapResultSettings
    {
        List<double[]> BedMapResultsT0 { get; set; }
        List<double[]> BedMapResultsT1 { get; set; }
    }
}
using System.Collections.Generic;
using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces
{
    public interface IToolHeadConvertable
    {
        IAxisConvertable getX();
        IAxisConvertable getY();
        IAxisConvertable getZ();
        IExtruderConvertable getExtruder();
        IHeaterConvertable getHeater();
        int getId();
        double[] Offsets { get; set; }
        double[] WipePosition { get; set; }
        double WipeFeedrate { get; set; }
        List<double[]> WipeMoves { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }

        double G27_P0_1_Z { get; set; }

        IPWM_Convertable getPartFan();
    }
}

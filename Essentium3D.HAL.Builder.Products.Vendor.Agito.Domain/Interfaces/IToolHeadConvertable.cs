using System.Collections.Generic;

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
        Dictionary<string, double[]> ParkParameters { get; set; }

        double G27_P0_1_Z { get; set; }
        double ParkZSpeed { get; set; }
        double ParkSpeed { get; set; }

        IPWM_Convertable getPartFan();
    }
}

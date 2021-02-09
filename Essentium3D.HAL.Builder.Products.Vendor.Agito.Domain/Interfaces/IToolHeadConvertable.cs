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
        double ParkEDistance { get; set; }
        double ParkXPosition { get; set; }
        double ParkYPosition { get; set; }
        double ParkZDistance { get; set; }

        IPWM_Convertable getPartFan();
    }
}

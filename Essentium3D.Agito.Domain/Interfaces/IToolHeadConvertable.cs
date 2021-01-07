using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Interfaces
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
        double[] WipeStation { get; set; }

        IPWM_Convertable getPartFan();
    }
}

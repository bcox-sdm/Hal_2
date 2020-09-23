using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPulseWidthModulation
    {
        bool Enable { get; set;}
        int DutyCycle { get; set; }
    }
}

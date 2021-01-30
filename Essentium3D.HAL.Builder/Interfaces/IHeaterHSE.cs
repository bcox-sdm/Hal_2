using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHeaterHSE
    {
        HSE_HeaterID HeaterID { get; }
        void Enable();
        void Disable();
        void SetTemp(double temp);
        double GetTemp();
        double GetSetPoint();
    }
}

using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IVacuumBedPWM
    {
        void VacuumBedSetDutyCycle(double dutyCycle);
        double VacuumBedGetDutyCycle();
        void VacuumBedSetEnable(bool enable);
        bool VacuumBedGetEnable();
    }
}

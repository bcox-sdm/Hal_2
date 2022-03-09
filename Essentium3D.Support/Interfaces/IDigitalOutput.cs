using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Interfaces
{
    public interface IDigitalOutput : IDigitalIo
    {
        void Set(bool state);
        void Toggle();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Interfaces
{
    public interface IDigitalOutput : IDigitalIo
    {
        void SetState(bool state);

        // JJF -- I would say toggle is a derived function, not fundamental to capture in the interface. 
        // Similar to adding a Strobe(period) function. This is something that a base class could implement instead. 
        // This also forces all inheriting classes to keep state which may be combersome or impossible through
        // power cycles or connection interruptions. 
        // void Toggle();
    }
}

using Essentium3D.Support.Enumerations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Interfaces
{
    public interface IDigitalOutput : IHardware
    {
        // JJF -- Changed from bool to enum for better logical handling of unknown states. 
        // When using bool it is possible for an unintended value to be used (for example
        // the default value of a bool is false). So the result is that we will always
        // need to write code to protect from invoking this method with an unintended
        // value. The alternative is that we can be more explicit about the IO state
        // and allow the digital input itself to handle default values properly.
        void SetState(DigitalState state);

        // JJF -- I would argue that toggle is a derived function, not fundamental to capture in the interface. 
        // Similar to adding a Strobe(period) function. This is something that a base class could implement instead. 
        // This also forces all inheriting classes to keep/read state which may be combersome or impossible through
        // power cycles or connection interruptions. 
        // void Toggle();
    }
}

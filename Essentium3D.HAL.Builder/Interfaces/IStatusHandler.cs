using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <summary>
    /// Represents the real time state of the machine. <seealso cref="IMonitor"/>
    /// </summary>
    public interface IStatusHandler : IMonitor, IMachineStatus
    {

    }
}


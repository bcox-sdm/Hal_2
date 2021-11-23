using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <summary>
    /// Represents the real time state of the machine. <seealso cref="IMonitor"/>
    /// </summary>
    public interface IHSE280_StatusHandler : IMonitor, IMachineStatus
    {
        ISyncBedStatus SyncBedStatus { get; } //TODO: ISyncBedStatus is product specific
        IMiscStatus MiscStatus { get; }  //TODO: IMiscStatus is product specific
    }
}


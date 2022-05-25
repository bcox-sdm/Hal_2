using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// Represents the state schema of the machine. <seealso cref="IHSE280_StatusMonitor"/>.
    /// </summary>
    /// <remarks>JJF -- Remove product-specific peripherals.</remarks>
    public interface IMachineStatusHse
    {
        List<IToolHeadStatusHse> ToolHeadStatusList { get; }
        ICNCStatusHse CNCStatus { get; }
    }
}


using CommonNet6.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IStatus
    {
        List<IStatusItem> CreateStatusList();
    }
}

using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface IStatus
    {
        List<IStatusItem> CreateStatusList();
    }
}

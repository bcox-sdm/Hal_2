using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IStatus
    {
        List<IStatusItemBase> CreateStatusList();
    }
}

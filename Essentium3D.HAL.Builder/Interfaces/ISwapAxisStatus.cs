using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISwapAxisStatus : IStatus
    {
        List<IStatusItem<bool>> TouchSensors { get; }
    }
}

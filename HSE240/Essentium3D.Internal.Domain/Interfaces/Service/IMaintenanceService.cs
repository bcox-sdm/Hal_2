using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaintenanceService
    {
        Task Enter(MaintenanceModes mode);
        Task Exit();
        Task CloseDoor();
        Task OpenDoor();

        Task Cancel();
        int GetCurrentStatus();
    }
}

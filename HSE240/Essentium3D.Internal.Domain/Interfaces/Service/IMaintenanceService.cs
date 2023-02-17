using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaintenanceService
    {
        void Enter(MaintenanceModes mode);
        void Exit();
        void CloseDoor();
        void OpenDoor();
        int GetCurrentStatus();
    }
}

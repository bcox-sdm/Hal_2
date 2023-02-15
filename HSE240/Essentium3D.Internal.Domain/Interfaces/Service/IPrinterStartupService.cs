using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IPrinterStartupService
    {
        void Connect();
        int GetCurrentStatus();
    }
}

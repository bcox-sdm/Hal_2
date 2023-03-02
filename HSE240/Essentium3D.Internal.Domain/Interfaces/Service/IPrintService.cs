using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IPrintService
    {
        Task PreHeat(double? TargetTemperature, CancellationToken cancellationToken);
    }
}

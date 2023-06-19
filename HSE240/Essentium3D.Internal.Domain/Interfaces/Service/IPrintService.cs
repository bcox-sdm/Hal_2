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
        void IsMaterialOk(bool value);
        void IsNozzlesOk(bool value);
        void IsBedOk(bool value);
        Task StartPrinting(string SelectedFile);
        Task Abort();
        Task Pause();
        Task Cancel();
        Task ResumePrinting();
    }
}

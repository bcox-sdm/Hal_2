// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
using Common.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Interfaces
{
    /// <summary>
    /// Machine parameters specific to the 240. 
    /// </summary>
    public interface IHse240 : IHse, IWorkflowFlags, IHse240Peripherals, IToolheadCalibration//, IProductCnc, IToolheadCalibration, IAgitoProduct, IProductDepricated
    {
        ModelNames ModelName { get; }
        HardwareCollection HardwareDevices { get; }
        bool CommutateMainAxes(ComtMode comtMode);
        bool FillBuffer(int initialLoadCount = 0);
        void StartCNC();

        void StopCNC();
        void AbortCNC();
        void PushPrintState();
        void RestartCNC();
        void SaveOffsets((double, double, double) offsets);
        Task HomeAxis(List<AxisId> axisList);
        Task JogDistance(AxisId id, Directions direction,double distance);
    }
}

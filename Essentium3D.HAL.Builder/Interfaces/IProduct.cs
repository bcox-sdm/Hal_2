using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        Axis GetToolHeadAxis(string CNCName, int ToolHeadId);

        Register GetRegister(string name, int ToolHeadId);

        List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes);

        List<CNCSegment> ParseGnodeToSegment(Gnode node);

        List<Controller> Controllers { get; set; }
        List<Axis> MainAxes { get; set; }
        List<Axis> SynchronizedAxes { get; set; }
        List<CNCAxis> Heaters { get; set; }
        List<CNCAxis> Extruders { get; set; }

        void InitialPosition();
        void SetCNCStepMode(bool stepMode);
        List<CNCSegment> InitialConfigurationSegments();
        InitialCncValuesConfiguration InitialCncConfiguration { get; set; }
        void StartCNC();
        void SyncAxes(bool syncEnable);
        void ResetAxes();
    }
}

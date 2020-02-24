using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        Axis GetAxis(string CNCName, int ToolHeadId);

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
        InitialValuesConfiguration InitialConfiguration { get; set; }
        void Start();
    }
}

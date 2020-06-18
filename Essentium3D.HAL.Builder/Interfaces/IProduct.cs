using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        Axis GetToolHeadAxis(string CNCName, int ToolHeadId);
        ToolHead GetToolHeadById(int toolHeadId);

        List<Axis> MainAxes { get; set; }
        List<Axis> SynchronizedAxes { get; set; }
        List<Heater> Heaters { get; set; }
        List<Extruder> Extruders { get; set; }
        List<ToolHead> ToolHeads { get; set; }

        //TODO: These methods are too specific of Agito
        Register GetRegister(string name, int ToolHeadId);
        List<Controller> Controllers { get; set; }
        List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes);
        List<CNCSegment> ParseGnodeToSegment(Gnode node);
        void InitialPosition();
        void SetCNCStepMode(ON_OFF stepMode);
        List<CNCSegment> InitialConfigurationSegments();
        InitialCncValuesConfiguration InitialCncConfiguration { get; set; }
        void StartCNC();
        void SyncAxes_Enable();
        void SyncAxes_Disable();
        void ResetAxes();
        void SyncAxes_Home();
        void SyncAxes_Reset();
        void Connect();
        void Disconnect();
        void ClearCNC();
    }
}

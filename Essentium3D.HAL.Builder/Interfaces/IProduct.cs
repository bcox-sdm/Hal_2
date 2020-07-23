using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using System.Numerics;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        double XYDistance { get; set; }
        double ZDistance { get; set; }
        double EDistance { get; set; }

        double XYSpeed { get; set; }
        double ZSpeed { get; set; }
        double ESpeed { get; set; }

        Vector3 HomePositions { get; set; }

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
        List<CNCSegment> ParseGnodeToSegment(List<Gnode.Gnode> nodes);
        List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node);
        void SetCNCStepMode(ON_OFF stepMode);
        List<CNCSegment> InitialConfigurationSegments();
        InitialCncValuesConfiguration InitialCncConfiguration { get; set; }

        void StartCNC();
        void StartABL();
        void SyncAxes_Enable();
        void SyncAxes_Disable();
        void ResetAxes();
        void SyncAxes_Home();
        void SyncAxes_Reset();
        void Connect();
        void Disconnect();
        void ClearCNC();
        bool IsPrinting();
    }
}

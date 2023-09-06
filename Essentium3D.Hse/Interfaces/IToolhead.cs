using Essentium3D.Agito.Domain;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolhead
    {
        IToolheadSettings Settings { get; }
        ToolHeadId ID { get; }
        IAgitoHeater Heater { get; }
        IExtruder Extruder { get; }
        IMainAxis X { get; }
        IMainAxis Y { get; }
        IMainAxis Z { get; }
        IPulseWidthModulation PartFan { get; set; }
        double Speed { get; }
        double TriggerDistance { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        IDigitalInput TouchSensor { get; }
        IDigitalInput HozzleSafetyStatus { get; }
        IDigitalOutput HozzleSafetyRelayClose { get; set; }
        IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        double[] Offsets { get; set; }
        double ToolOffset { get; set; }
        bool IsInMotion { get; }
        bool IsHoming { get; }
        bool IsHomeSuccessful { get; }
        double MappingXStart { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
        //double[] BedXLimits { get; set; }
        //double[] BedYLimits { get; set; }
    }
}

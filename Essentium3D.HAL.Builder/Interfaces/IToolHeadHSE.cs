using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Support.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IToolHeadHSE
    {
        ToolHeadParametersType Configuration { get; }
        HSE_ToolHeadID ID { get; }
        IHeaterHSE Heater { get; }
        IExtruderHSE Extruder { get; }
        IMainAxisHSE X { get; }
        IMainAxisHSE Y { get; }
        IMainAxisHSE Z { get; }
        IPulseWidthModulation PartFan { get; }
        double Speed { get; }
        double TriggerDistance { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        IDigitalInput TouchSensor { get; }
        IDigitalInput HozzleSafetyStatus { get; }
        IDigitalOutput HozzleSafetyRelayClose { get; set; }
        IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        double[] Offsets { get; set; }
        bool IsInMotion { get; }
        bool IsHoming { get; }
        bool IsHomeSuccessful { get; }
        double MappingXStart { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
        double[] BedXLimits { get; set; }
        double[] BedYLimits { get; set; }
    }
}

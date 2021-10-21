using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class SyncBedParametersType : IConfigParameters
    {
        /// <summary>
        /// Phase for Z2 axis
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double PhaseZ2 { get; set; }

        /// <summary>
        /// Phase for Z3 axis
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double PhaseZ3 { get; set; }

        /// <summary>
        /// Error limit for convergency metric
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double BedLevelingErrorLimit { get; set; }

        /// <summary>
        /// Maximum number of allowed iterations, Error will be triggered if exceed
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MaxBedLevelingIterations { get; set; }

        /// <summary>
        /// Maximum total allowed phase limit, \\TODO: Merge develop to include total phase metric
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MaxPhaseLimit { get; set; }

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MinZ { get; set; }

        /// <summary>
        /// Coordinates of Z1 Screw with reference to Z1(0,0)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public float[] Z1ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of Z2 Screw with reference to Z1(0,0)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public float[] Z2ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of Z3 Screw with reference to Z1 (0,0)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public float[] Z3ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of T0 tooltip home position with reference to Z1(0,0)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public float[] T0inScrewCrdnts { get; set; }

        /// <summary>
        /// Z Start position for each ABL position.  
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double ZStartTouchPosition { get; set; }
        /// <summary>
        /// Safe distance before starting Sync Bed routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SafeDistance { get; set; }

        /// <summary>
        /// Default XY Speed for Sync Bed Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Sync Bed Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineZSpeed { get; set; }

        /// <summary>
        /// Enable Synchorinized Bed Homing
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool SkipSyncedHome { get; set; }

        /// <summary>
        /// Desired Home Speed for initial search
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SyncHomeSpeed { get; set; }

        /// <summary>
        /// Timeout for user program response to reset sync axes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int TimeOut_ResetAxis { get; set; }
        
        /// <summary>
        /// Timeout for user program response to reset desync axes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double TimeOut_Desync { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}
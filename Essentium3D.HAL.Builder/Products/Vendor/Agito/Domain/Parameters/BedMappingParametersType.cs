using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedMappingParametersType : IConfigParameters
    {
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartY { get; set; }

        /// <summary>
        /// Z Position for starting each touch routine on each point of the grid
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartZ { get; set; }

        /// <summary>
        /// Delta X distance to generate sampling grid [User units]
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double IncrementX { get; set; }

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double IncrementY { get; set; }

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int[] GridNxM { get; set; }

        /// <summary>
        /// Sets the Bed position where Topo is completly dissipated
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double ZTopoDisipationPosition { get; set; }

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MappingMinZ { get; set; }

        /// <summary>
        /// Sets the Index on the ErrorMap Agito array for selected Toolhead
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int[] ErrMapStartIndexes { get; set; }

        /// <summary>
        /// TODO: Move to external file: folder: BedMapResults\\, fileName: BedMapResultT0.json
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsH0 { get; set; }

        /// <summary>
        /// TODO: Move to external file: folder: BedMapResults\\, fileName: BedMapResultT1.json
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsH1 { get; set; }

        /// <summary>
        /// Safe distance before starting Mapping routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SafeDistance{ get; set; }

        /// <summary>
        /// Default XY Speed for Mapping Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Mapping Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineZSpeed{ get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}
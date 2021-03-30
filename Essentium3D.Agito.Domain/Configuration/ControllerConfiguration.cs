using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class ControllerConfiguration : IConfigParameters
    {
        public int AllStatRefreshPeriod { get; set; }
        public int UploadRefreshPeriod { get; set; }
        public int DataLoggerGap { get; set; }
        public LoggerMode DataLoggerMode { get; set; }
        public bool? UseSingleAxesAllStat { get; set; }
        public bool[] UserProgramsEnabled { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}
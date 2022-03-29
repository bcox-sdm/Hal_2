using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Support.Models;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class ControllerConfiguration : AgitoSerializableSettings<ControllerConfiguration>,  IConfigParameters
    {
        public virtual int AllStatRefreshPeriod { get; set; }
        public virtual int UploadRefreshPeriod { get; set; }
        public virtual int DataLoggerGap { get; set; }
        public virtual LoggerMode DataLoggerMode { get; set; }
        public virtual bool? UseSingleAxesAllStat { get; set; }
        public virtual bool[] UserProgramsEnabled { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}
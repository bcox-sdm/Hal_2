using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IConfigParameters
    {
        // // copyable version of example if you want a template
        // [JsonIgnore]
        // public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> upgradeConverter { get; } = new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
        // {
        // { "Park_Z", oldConfig => ("G27_P0_1_Z", oldConfig["Park_Z"])}
        // };

        /// <summary>
        /// A dictionary of functions to provide conversion methods for configs.
        /// Example:
        /// [JsonIgnore]
        /// public IDictionary&lt;string, Func&lt;IDictionary&lt;string, object&gt;, (string, object)&gt;&gt; upgradeConverter { get; } = new Dictionary&lt;string, Func&lt;IDictionary&lt;string, object&gt;, (string, object)&gt;&gt;()
        /// {
        /// { "Park_Z", oldConfig =&gt; ("G27_P0_1_Z", oldConfig["Park_Z"])}
        /// };
        ///
        /// We assigned the key of the old config option to be converted a function which takes the old config
        /// and can manipulate the value to a new correct configuration value, and returns a (string, object)
        /// tuple with the new config key and new value. If you want to replace multiple configs with one, just
        /// map one of the configs and reference multiple (e.g. if you want to consolidate multiple configs into
        /// one list or dict config)
        /// </summary>
        IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; }
    }
}
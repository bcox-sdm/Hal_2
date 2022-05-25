using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;
using System;

namespace Essentium3D.Hse.Settings
{
    public abstract class BuildVolumeLightSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new() // HseSerializableSettings<BuildVolumeLightSettingsBase>
    {
        public abstract char BuildVolumeLights1Port { get; set; }
        public abstract int BuildVolumeLights1Output { get; set; }
        public abstract char BuildVolumeLights2Port { get; set; }
        public abstract int BuildVolumeLights2Output { get; set; }
    }
}
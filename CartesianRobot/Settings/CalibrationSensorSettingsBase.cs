using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;
using System;

namespace Essentium3D.Hse.Settings
{
    public abstract class CalibrationSensorSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        public abstract char CalibrationSensorPort { get; set; }
        public abstract int CalibrationSensorInput { get; set; }
    }
}
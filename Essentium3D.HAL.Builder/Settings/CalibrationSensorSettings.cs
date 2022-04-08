using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Interfaces;
using System;

namespace Essentium3D.HAL.Builder.Settings
{
    public abstract class CalibrationSensorSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        public abstract char CalibrationSensorPort {get; set;}
        public abstract int CalibrationSensorInput {get; set;}
    }
}
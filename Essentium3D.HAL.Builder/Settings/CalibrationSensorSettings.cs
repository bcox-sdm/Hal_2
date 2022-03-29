using Essentium3D.HAL.Builder.Models;
using System;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSensorSettings1 : HseSerializableSettings<CalibrationSensorSettings1>
    {
        public virtual char CalibrationSensorPort { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        public virtual int CalibrationSensorInput { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    }
}
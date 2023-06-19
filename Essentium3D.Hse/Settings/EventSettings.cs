using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventSettingsCommon : HseSerializableSettings<EventSettingsCommon>
    {
        public virtual int EventRefreshPeriod { get; set; } = 100;
        public virtual bool EnableVersionCheck { get; set; } = true;
        public virtual double TimeOut_ResetPrograms { get; set; } = 8000;
        public virtual double TimeOut_TouchSensor { get; set; } = 5000;
        public virtual int BoardTempAlert { get; set; } = 70;
        public virtual double TimeOut_AxisCalibration { get; set; } = 15000;

    }
}

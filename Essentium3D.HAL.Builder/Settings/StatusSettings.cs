using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{

    public class StatusSettings1 : HseSerializableSettings<StatusSettings1>
    {
        public virtual int StatusRefreshPeriod { get; set; } = 500;
    }
}

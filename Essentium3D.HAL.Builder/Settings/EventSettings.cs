using Essentium3D.HAL.Builder.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventSettings : HseSerializableSettings
    {
        public virtual int EventRefreshPeriod { get; set; }

        public virtual bool EnableVersionCheck { get; set; }

        public virtual double TimeOut_ResetPrograms { get; set; }
    }
}

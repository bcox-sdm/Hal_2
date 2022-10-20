using Essentium3D.DeD.Enumerations;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Models;

namespace Essentium3D.DeD.Models
{
    public sealed class ConversionState : ConversionStateBase
    {
        public LaserMode LaserMode { get; set; } = LaserMode.DISABLED;
        public LaserSettings LaserSettings { get; set; }
    }
}

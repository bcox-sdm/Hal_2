using Common.Config;

namespace Essentium3D.WeldView
{
    public class CameraSettings : HseSerializableSettings<CameraSettings>
    {
        public bool LeftCamera { get; set; } = false;               // true if left camera exists
        public bool RightCamera { get; set; } = false;              // true if right camera exists
    }
}

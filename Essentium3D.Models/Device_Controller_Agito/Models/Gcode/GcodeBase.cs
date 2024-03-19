using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces.Cnc;

namespace Essentium3D.Hse.Models.Gcode
{
    public abstract class GcodeBase : ICode
    {
        public static bool DryRunMode = false;                      // If set, will not extrude wire or turn on main laser, but will turn on aiming laser

        protected abstract List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, IConversionState conversionState)
        {
            return _convert(node, conversionState);
        }
    }
}

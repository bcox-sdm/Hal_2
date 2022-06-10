using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface IBuildVolumeLights
    {
        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput[] BuildVolumeLights { get; set; }

        IStatusItem<bool>[] BuildVolumeLightsStatus { get; }
    }
}

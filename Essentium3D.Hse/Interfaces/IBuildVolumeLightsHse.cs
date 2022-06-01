using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface IBuildVolumeLightsHse
    {
        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput[] BuildVolumeLights { get; set; }

        IStatusItemHse<bool>[] BuildVolumeLightsStatus { get; }
    }
}

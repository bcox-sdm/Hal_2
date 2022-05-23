using Essentium3D.Support.Interfaces;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBuildVolumeLightsHse
    {
        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput[] BuildVolumeLights { get; set; }

        IStatusItem<bool>[] BuildVolumeLightsStatus { get; }
    }
}

namespace Essentium3D.Support.Interfaces
{
    /// <summary>
    /// Alias for <see cref="IPulseWidthModulation"/>.
    /// </summary>
    public interface IPwmDevice : IPulseWidthModulation, IHardware
    {
        //int Frequency { get; set; }
    }
}

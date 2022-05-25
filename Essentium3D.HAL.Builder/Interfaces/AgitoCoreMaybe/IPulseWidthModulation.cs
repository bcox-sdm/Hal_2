namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPulseWidthModulation
    {
        bool Enable { get; set; }
        int DutyCycle { get; set; }
    }
}

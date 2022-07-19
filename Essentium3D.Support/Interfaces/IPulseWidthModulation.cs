namespace Essentium3D.Support.Interfaces
{
    public interface IPulseWidthModulation
    {
        bool Enable { get; set; }

        int DutyCycle { get; set; }
    }
}

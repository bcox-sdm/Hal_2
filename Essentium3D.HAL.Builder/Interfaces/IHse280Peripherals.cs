namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHse280Peripherals : IPeripheralsBase
    {
        //TODO: To be broken in individual Status: VacuumBed, Lights, Mcodes
        IMiscStatus MiscStatus { get; }
        
        IPeripheralsAlarms PeripheralsAlarms { get; }
    }
}
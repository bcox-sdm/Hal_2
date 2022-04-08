namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IAxisConfiguration
    {
        string CNCName { get; set; }
        int EmergencyDeceleration { get; set; }
        string ErrorMapType { get; set; }
        double HomePosition { get; set; }
        int HomeSensorInput { get; set; }
        double JumpVelocity { get; set; }
        int MaxAcceleration { get; set; }
        int MaxDeceleration { get; set; }
        int MaxJerk { get; set; }
        double MaxPositionLimit { get; set; }
        double MinPositionLimit { get; set; }
        string Port { get; set; }
        double UserUnitsDenominator { get; set; }
        double UserUnitsNumerator { get; set; }
    }
}

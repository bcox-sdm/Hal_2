using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IAxisConvertable
    {
        string CNCName { get; set; }
        double EmergencyDeceleration { get; set; }
        AxisConfiguration InitialConfiguration { get; set; }
        double MaxAcceleration { get; set; }
        double MaxJerk { get; set; }
        double MaxJumpVelocity { get; set; }
        PortId PortId { get; }
        char PortIdChar { get; }
        UserUnits UserUnits { get; }

        int ConvertToCounts(double userUnits);
        double ConvertToUserUnits(int counts);
    }
}
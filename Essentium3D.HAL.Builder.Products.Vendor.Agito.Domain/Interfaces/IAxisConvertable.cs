using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces
{
    public interface IAxisConvertable
    {
        double JumpVelocity { get; set; }
        PortId PortId { get; }
        char PortIdChar { get; }
        UserUnits UserUnits { get; }
        double HomePosition { get; set; }

        int ConvertToCounts(double userUnits);
        double ConvertToUserUnits(int counts);
    }
}
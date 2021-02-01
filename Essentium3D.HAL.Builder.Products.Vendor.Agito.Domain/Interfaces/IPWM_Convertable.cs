using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces
{
    public interface IPWM_Convertable
    {
        Register getRegEnable();
        Register getRegDutyCycle();
    }
}
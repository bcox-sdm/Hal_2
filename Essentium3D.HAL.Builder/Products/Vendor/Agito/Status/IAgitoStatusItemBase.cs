using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public interface IAgitoStatusItemBase
    {
        Messenger Messenger { get; }
        string Message { get; }
    }
}
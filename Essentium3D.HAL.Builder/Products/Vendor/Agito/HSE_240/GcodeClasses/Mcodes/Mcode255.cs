using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Mcodes
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class Mcode255 : McodeRequestSet
    {
        // Meant for flash fuse, which does not yet exist on the 240 (may some day).
        public Mcode255()
        {
            throw new System.NotImplementedException();
        }
    }
}

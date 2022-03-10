using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class Hse280iProduct : HSE280iBase, IHse280
    {
        public Hse280iProduct()
        {
        }

        [System.Obsolete("This method is depricated", true)]
        public bool IsJogging(HSE_AxisID axisId)
        {
            throw new System.NotImplementedException();
        }

        [System.Obsolete("This method is depricated", true)]
        public void SetHeaterTemp(double temp)
        {
            throw new System.NotImplementedException();
        }
    }
}

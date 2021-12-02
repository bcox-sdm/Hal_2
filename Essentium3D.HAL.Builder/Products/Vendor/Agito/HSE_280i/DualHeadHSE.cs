using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class Hse280i : HSE280iBase, IHse280
    {
        public Hse280i()
        {
            //Build();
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

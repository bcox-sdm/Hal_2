using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public abstract class ProductExtendedBase : ProductBase
    {
        public string FileDirectory { get; set; }

        public string FileName { get; set; }

        protected BedMappingParametersType BedMappingParameters { get; set; }

        protected BedMapResultsType BedMapResults { get; set; }
    }
}

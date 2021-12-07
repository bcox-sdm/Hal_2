using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// Need to ask scott for a more indepth description. 
    /// </summary>
    public class Mcode255 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            int reqIndex = 611;
            int setIndex = 612;
            int setPotIndex = 612;

            T9WriteToArray setPotFF = new T9WriteToArray(ArrayType.GenData, setPotIndex, (int)(node.Arguments['P'] ?? 0.0));
            T9WriteToArray setFF = new T9WriteToArray(ArrayType.GenData, setIndex, (int)(node.Arguments['S'] ?? 0.0));
            T9WriteToArray FFRequest = new T9WriteToArray(ArrayType.GenData, reqIndex, 1);
            result.Add(setPotFF.GetSegment());
            result.Add(setFF.GetSegment());
            result.Add(FFRequest.GetSegment());
            return result;
        }
    }
}

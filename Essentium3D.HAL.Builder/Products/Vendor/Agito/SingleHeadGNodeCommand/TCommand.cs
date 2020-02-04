using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand
{
    public class TCommand : IGnodeConverter
    {
        private Gnode _Node;
        private IProduct _Product;
        public TCommand(Gnode node, IProduct product)
        {
            _Node = node;
            _Product = product;
        }

        public List<CNCSegment> Parse()
        {
            throw new NotImplementedException();
        }
    }
}

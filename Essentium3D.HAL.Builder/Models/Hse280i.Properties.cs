using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public partial class Hse280iProduct
    {
        public AgitoMainAxis X1, Y1; // gantry and head 
        public AgitoExtruder E1;
        public AgitoHeater H1;
        public AgitoToolhead T1;
    }
}

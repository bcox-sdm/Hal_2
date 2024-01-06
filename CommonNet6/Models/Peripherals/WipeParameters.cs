using Essentium3D.Agito.Core.Segments;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models
{
    public class WipeParameters
    {
        public double[] wipePosition;
        public double wipeFeedrate;
        public List<double[]> wipeMoves;

    }
}

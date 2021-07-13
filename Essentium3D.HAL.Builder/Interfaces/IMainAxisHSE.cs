using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IMainAxisHSE :IAxisHSE
    {
        double HomePosition {get; set;}
	    double MaxPositionLimit{get;}
	    double MinPositionLimit{get;}
        bool IsCommutated { get; }
        /// <summary>
        /// Takes in a relative value in axis units and adds it to the current value.
        /// Thicker is a negative value, thinner positive.
        /// It ramps changes based on a minumum step value.
        /// </summary>
        double MapErrOffset { get; set; }
    }
}                                                                                                                                                                                                                                                                                                                                                                                             
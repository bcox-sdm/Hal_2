using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;

using System;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct : HSE280iBase, IHse280
    {
        #region Properties

        // JJF -- Suggest implementing a singleton "DataManager.Insance" to serve as a store for hardware instantiation. 
        public override HardwareCollection HaradwareDevices => throw new NotImplementedException();

        #endregion Properties    

        #region Constructor

        public Hse280iProduct()
        {

        }

        #endregion Constructor

        #region Methods

        [Obsolete("This method is depricated", true)]
        public bool IsJogging(AxisId axisId)
        {
            throw new NotImplementedException();
        }

        [Obsolete("This method is depricated", true)]
        public void SetHeaterTemp(double temp)
        {
            throw new NotImplementedException();
        }

        #endregion Methods
    }
}

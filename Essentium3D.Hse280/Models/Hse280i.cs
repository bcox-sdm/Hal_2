using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Support.Models;

using System;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct : HSE280iBase, IHse280
    {
        #region Properties

        #endregion Properties    

        #region Constructor

        public Hse280iProduct()
        {

        }

        #endregion Constructor

        #region Methods

        [Obsolete("This method is depricated", true)]
        public bool IsJogging(HSE_AxisID axisId)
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

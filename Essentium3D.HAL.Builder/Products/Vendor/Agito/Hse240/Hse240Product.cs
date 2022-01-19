using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
//using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.CNCAxes;
using System;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public class Hse240Product : Hse240, IAgitoProduct
    {
        #region Methods

        #region Public

        public void CommutateMainAxes(ComtMode comtMode)
        {
            throw new NotImplementedException();
        }

        public void ConnectAxes()
        {
            throw new NotImplementedException();
        }

        public void ResetControllerPrograms()
        {
            throw new NotImplementedException();
        }

        public void StartRefreshData(int refreshRate = 0)
        {
            throw new NotImplementedException();
        }

        public void StopRefreshData()
        {
            throw new NotImplementedException();
        }

        #endregion Public

        #endregion Methods
    }
}
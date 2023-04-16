using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
     interface ISwapToolhead
    {


        #region Properties

         IDigitalInput TouchSensor { get; set; }

         int PrintAngle { get; set; }
         int PreloadAngle { get; set; }

         bool IsMoving { get; }

        #endregion Properties


        #region Methods

         void SetPrintMode();
         void SetTouchMode();
         void JamRecover();
         void Dither();
         void Home();


        #endregion Methods

    }
}

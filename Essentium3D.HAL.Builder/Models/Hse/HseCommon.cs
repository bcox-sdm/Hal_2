using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;

using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Use for methods that are common to multiple machines but not necessary for representing a generic FDM machine
    /// We can treat this as a "helper" class. 
    /// </summary>
    public abstract class HseCommon : HseBase
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members



        #endregion Members

        #region Properties

        public override TopoStateHse TopoEnable { get => GetTopoState(); set => SetTopoState(value); }

        #endregion Properties

        #region Constructor

        public HseCommon()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        public abstract TopoStateHse GetTopoState();

        public abstract void SetTopoState(TopoStateHse state);

        #endregion Public

        #region Private

        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }
}

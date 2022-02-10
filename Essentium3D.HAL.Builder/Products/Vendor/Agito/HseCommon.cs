using Essentium3D.Agito;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Domain.Utilities;
using System.IO;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Net;
using System.Diagnostics;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.Framework.ModelLibrary.Printer.Client;


namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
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

        public override TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }

        #endregion Properties

        #region Constructor

        public HseCommon()
        {

        }

        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        public abstract TopoState GetTopoState();
        public abstract void SetTopoState(TopoState state);

        #endregion Public

        #region Protected



        #endregion Protected

        #region Private


        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

    #region Types
    
    #endregion Types
}

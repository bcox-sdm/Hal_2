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
        /// <summary>
        /// Creates the full data set for bed mapping including row of padded zeros on both ends of the table in the X direction. 
        /// As well as a second layer of zeros for decay, if chosen.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="bedMapData"></param>
        /// <param name="decayThirdDim"></param>
        /// <returns></returns>
        protected List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true)
        {
            // Insert zeros on X axis edges so that during an err map swap there are no discontinuities. 
            List<double> errMapList = bedMapData.ToList();
            List<double> errMapZeroEdge = new List<double>();
            for (int i = 0; i < ErrMapEncoder2.NumberOfRows; i++)
            {
                errMapZeroEdge.Add(0);
                errMapZeroEdge.AddRange(errMapList.GetRange(0, ErrMapEncoder1.NumberOfRows));
                errMapZeroEdge.Add(0);
                errMapList.RemoveRange(0, ErrMapEncoder1.NumberOfRows);
            }

            if (decayThirdDim)
            {
                // Currently, this assumes there is only two layers of the 3D map.
                //  - First layer is the main 2D map.
                //  - Second layer is all zeros.
                //  - Any layer more than that will also be initialized t zeros.
                errMapZeroEdge.AddRange(Enumerable.Repeat(0.0, errMapZeroEdge.Count));
            }

            return errMapZeroEdge;
        }

        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

    #region Types
    
    #endregion Types
}

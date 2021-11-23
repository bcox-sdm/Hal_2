using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class SingleHeadHseBase : HseBase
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
        protected ManualResetEvent _mreCalibration = new ManualResetEvent(true);
        protected Stopwatch _trendStopWatch = new Stopwatch();
        protected GcodeSegmentStreamer _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;

        #endregion Members

        #region Properties


        #endregion Properties

        #region Constructor

        public SingleHeadHseBase()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        #endregion Private

        #endregion Methods
    }
}

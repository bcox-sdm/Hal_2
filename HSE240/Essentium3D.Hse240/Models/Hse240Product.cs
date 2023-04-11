using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System.Collections.Generic;
using System.Threading;

namespace Essentium3D.Hse240.Models
{
    public class Hse240Product : Hse240, IAgitoProduct
    {
        #region Description

        /*
         * Developer:
         * 
         *  Hse240Product   - Represents the highest level object. Represents the entire functionality and behavior of the product. (Arguably rename to Hse240)
         *                    For example, we could have a product line with slight variations of the Hse240, but most functionality is the same. (Ex Hse240A, Hse240B, etc)
         *                  
         *  Hse240          - Represents intermediate level object. Implements most of the behavior, but leaves some top level functionality for derrived class (Arguably rename to Hse240Product). 
         *                    For example, we could have a product line with slight variations of the Hse240, but most functionality is the same. (Ex Hse240A, Hse240B, etc)
         *  
         *  Hse240Base      - Represents the most basic functionality and behavior of the prodcut. 
         *  HseCommon       - Represents common FDM behavior
         *  HseBase         - Represents the most basic FDM behaviors
         *  HseProduct      - Represents a basic FDM robot
         *  ProductBase     - Represents the most basic FDM robot. 
         */

        #endregion Description

        #region Properties

        #endregion Properties

        #region Constructor

        public Hse240Product() : base()
        {
            // JJF -- Remove after using 240 to test. 
            // DryerFan = CreateDryerFan().Start();
        }

        #endregion Constructor

        #region Methods

        #region Public

        public override bool ResetControllerPrograms()
        {
            // The bool return is used in the 280 override of this method. 
            bool succeseful = base.ResetControllerPrograms();

            return succeseful;
        }

        public void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            axes.AddRange(Controller101Axes);

            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }

        #endregion Public

        #endregion Methods
    }
}
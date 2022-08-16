using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Essentium3D.Hardware.Models;

namespace Essentium3D.DeD.Data
{
    public class DataManager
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

        private static HardwareCollection _hardware;

        #endregion Members

        #region Properties

        public static DataManager Instance { get; } = new DataManager();

        /// <summary>
        /// IoBoardDevice instance.
        /// </summary>
        public IoBoardV1 IoBoard => IoBoardV1.Instance;

        /// <summary>
        /// A list of hardware peripherals implementing <see cref="IHardware"/>.
        /// </summary>
        public HardwareCollection Peripherals => GetPeripherals();

        #endregion Properties

        #region Constructor

        private DataManager()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public



        #endregion Public

        #region Private

        private static HardwareCollection GetPeripherals()
        {
            if (_hardware == null)
            {
                _hardware = new HardwareCollection(new List<IHardware>()
                {
                    //new BuildVolumeDoor(),
                    //new InnerBedHeater(),
                    //new OuterBedHeater(),
                    //new InfraredHeater1(),
                    //new InfraredHeater2(),
                });
            }

            return _hardware;
        }

        #endregion Private

        #endregion Methods
    }
}

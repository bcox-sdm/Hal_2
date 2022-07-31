using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Essentium3D.Hardware.Models;

namespace Essentium3D.Hse240.Data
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
                    new BuildVolumeDoor(),
                    new InnerBedHeater(),
                    new OuterBedHeater(),
                    new InfraredHeater1(),
                    new InfraredHeater2(),
                    new RedBuildVolumeLight(),
                    new GreenBuildVolumeLight(),
                    new YellowBuildVolumeLight(),
                    new Alarm1Light(),
                    new Alarm2Light(),
                    new SpareLight(),
                    new Canister1(),
                    new Canister2(),
                    new Canister3(),
                    new Canister4(),
                    new Canister5(),
                    new Canister6(),
                    new Button1(),
                    new Button2(),
                    new Button3(),
                    new Button4(),
                    new Button5(),
                    new Button6(),
                    new Dryer1(),
                    new Dryer2(),
                    new PwmBlower1(8000),
                    new PwmBlower2(8000),
                    new PwmLight1(10000),
                    new PwmLight2(10000),
                    new PwmFan1(4000),
                    new PwmFan2(4000),
                    new PwmFan3(4000),
                    new PwmFan4(4000),
                    new PwmFan5(4000),
                    new PwmFan6(4000),
                });
            }

            return _hardware;
        }

        #endregion Private

        #endregion Methods
    }
}
